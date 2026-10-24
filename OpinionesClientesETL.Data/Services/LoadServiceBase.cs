using System.Configuration;
using System.Data;
using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Data.SqlClient;
using OpinionesClientesETL.Data.Result;

namespace OpinionesClientesETL.Data.Services
{
    /// <summary>
    /// Clase base con todo lo que repiten los servicios de carga:
    /// leer configuración, abrir el CSV, validar encabezados, recorrer filas,
    /// contar procesados/insertados/rechazados y registrar los rechazos.
    /// Cada servicio hijo solo decide qué hacer con UNA fila.
    ///
    /// Códigos que devuelve el procesamiento de una fila:
    ///    1 = insertada
    ///    0 = duplicada
    ///   -1 = referencia inexistente (integridad referencial)
    ///   -2 = dato inválido (formato, tipo u obligatorio vacío)
    ///   -3 = error inesperado
    /// </summary>
    public abstract class LoadServiceBase
    {
        protected readonly string ConnectionString;
        protected readonly string CsvFolder;

        protected LoadServiceBase()
        {
            ConnectionString = ConfigurationManager.ConnectionStrings["OpinionesClientesDB"]?.ConnectionString
                ?? throw new InvalidOperationException("Falta la cadena de conexión 'OpinionesClientesDB' en App.config.");
            CsvFolder = ConfigurationManager.AppSettings["CsvFolder"]
                ?? throw new InvalidOperationException("Falta la clave 'CsvFolder' en App.config.");
        }

        /// <summary>
        /// Lee un CSV, valida su estructura y procesa cada fila con la función recibida.
        /// </summary>
        protected async Task<LoadResult> CargarCsvAsync<T>(
            string archivo,
            Func<SqlConnection, T, Task<(int Codigo, string? Motivo)>> procesarFila)
        {
            var result = new LoadResult { Archivo = archivo };
            var ruta = Path.Combine(CsvFolder, archivo);

            if (!File.Exists(ruta))
            {
                result.Success = false;
                result.Message = $"No se encontró el archivo CSV: {ruta}";
                return result;
            }

            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    TrimOptions = TrimOptions.Trim,
                    MissingFieldFound = null   // una fila corta no debe tumbar todo el archivo
                };

                using var reader = new StreamReader(ruta, Encoding.UTF8);
                using var csv = new CsvReader(reader, config);
                using var conn = new SqlConnection(ConnectionString);
                await conn.OpenAsync();

                // Validar estructura: si faltan columnas esperadas lanza una excepción
                await csv.ReadAsync();
                csv.ReadHeader();
                csv.ValidateHeader<T>();

                while (await csv.ReadAsync())
                {
                    result.Procesados++;
                    int fila = csv.Parser.Row;                 // número de fila en el archivo
                    string original = csv.Parser.RawRecord.Trim();

                    int codigo;
                    string? motivo;
                    try
                    {
                        var registro = csv.GetRecord<T>();
                        (codigo, motivo) = await procesarFila(conn, registro!);
                    }
                    catch (Exception ex) when (conn.State == ConnectionState.Open)
                    {
                        // Error de una sola fila: se rechaza y se sigue con las demás
                        codigo = -3;
                        motivo = "Error al procesar la fila: " + ex.Message;
                    }

                    if (codigo == 1)
                    {
                        result.Insertados++;
                    }
                    else
                    {
                        result.Rechazados++;
                        if (codigo == 0) result.Duplicados++;
                        await RegistrarRechazoAsync(conn, archivo, fila, motivo ?? "Registro rechazado", original);
                    }
                }
            }
            catch (Exception ex)
            {
                // Error que impide seguir con el archivo (estructura, conexión, etc.)
                result.Success = false;
                result.Message = $"Error al cargar {archivo}: {ex.Message}";
            }

            return result;
        }

        /// <summary>
        /// Llama a un procedimiento de inserción (usp_Insertar...) y devuelve
        /// el código y el motivo que éste entrega en sus parámetros OUTPUT.
        /// </summary>
        protected static async Task<(int Codigo, string? Motivo)> EjecutarInsertAsync(
            SqlConnection conn, string procedimiento, params SqlParameter[] parametros)
        {
            using var cmd = new SqlCommand(procedimiento, conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddRange(parametros);

            var pResultado = new SqlParameter("@Resultado", SqlDbType.Int) { Direction = ParameterDirection.Output };
            var pMotivo = new SqlParameter("@Motivo", SqlDbType.NVarChar, 300) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(pResultado);
            cmd.Parameters.Add(pMotivo);

            await cmd.ExecuteNonQueryAsync();

            int codigo = (int)pResultado.Value;
            string? motivo = pMotivo.Value == DBNull.Value ? null : (string)pMotivo.Value;
            return (codigo, motivo);
        }

        /// <summary>Guarda una fila rechazada en RegistrosRechazados mediante usp_RegistrarRechazo.</summary>
        private static async Task RegistrarRechazoAsync(
            SqlConnection conn, string archivo, int fila, string motivo, string? datoOriginal)
        {
            if (motivo.Length > 300) motivo = motivo.Substring(0, 300);

            using var cmd = new SqlCommand("dbo.usp_RegistrarRechazo", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@ArchivoOrigen", archivo);
            cmd.Parameters.AddWithValue("@NumeroFila", fila);
            cmd.Parameters.AddWithValue("@Motivo", motivo);
            cmd.Parameters.AddWithValue("@DatoOriginal", (object?)datoOriginal ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
