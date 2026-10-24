using Microsoft.Data.SqlClient;
using OpinionesClientesETL.Data.Interfaces;
using OpinionesClientesETL.Data.Models.Csv;
using OpinionesClientesETL.Data.Result;
using OpinionesClientesETL.Data.Validation;

namespace OpinionesClientesETL.Data.Services
{
    /// <summary>Carga fuente_datos.csv en la tabla FuenteDatos.</summary>
    public class FuenteService : LoadServiceBase, IFuenteService
    {
        private static readonly string[] TiposValidos = { "Web", "Red Social", "CSV" };

        public Task<LoadResult> LoadFuentes() =>
            CargarCsvAsync<FuenteCsv>("fuente_datos.csv", async (conn, r) =>
            {
                if (Validador.Vacio(r.IdFuente))
                    return (-2, "IdFuente obligatorio vacío");
                if (r.IdFuente.Length > 10)
                    return (-2, $"IdFuente excede 10 caracteres: '{r.IdFuente}'");
                if (!TiposValidos.Contains(r.TipoFuente))
                    return (-2, $"TipoFuente inválido: '{r.TipoFuente}' (permitidos: Web, Red Social, CSV)");
                if (!Validador.TryFecha(r.FechaCarga, out var fecha))
                    return (-2, $"FechaCarga inválida: '{r.FechaCarga}' (se espera yyyy-MM-dd)");

                return await EjecutarInsertAsync(conn, "dbo.usp_InsertarFuente",
                    new SqlParameter("@IdFuente", r.IdFuente),
                    new SqlParameter("@TipoFuente", r.TipoFuente),
                    new SqlParameter("@FechaCarga", fecha));
            });
    }
}
