using Microsoft.Data.SqlClient;
using OpinionesClientesETL.Data.Interfaces;
using OpinionesClientesETL.Data.Models.Csv;
using OpinionesClientesETL.Data.Result;
using OpinionesClientesETL.Data.Validation;

namespace OpinionesClientesETL.Data.Services
{
    /// <summary>Carga surveys_part1.csv en la tabla Opiniones.</summary>
    public class SurveyService : LoadServiceBase, ISurveyService
    {
        public Task<LoadResult> LoadSurveys()
        {
            string? idFuente = null;   // se busca una sola vez (fuente de tipo CSV)

            return CargarCsvAsync<SurveyCsv>("surveys_part1.csv", async (conn, r) =>
            {
                if (!Validador.TryEnteroPositivo(r.IdOpinion, out var idOpinion))
                    return (-2, $"IdOpinion inválido o vacío: '{r.IdOpinion}'");
                if (!Validador.TryEnteroPositivo(r.IdCliente, out var idCliente))
                    return (-2, $"IdCliente inválido o vacío: '{r.IdCliente}'");
                if (!Validador.TryEnteroPositivo(r.IdProducto, out var idProducto))
                    return (-2, $"IdProducto inválido o vacío: '{r.IdProducto}'");
                if (!Validador.TryFecha(r.Fecha, out var fecha))
                    return (-2, $"Fecha inválida: '{r.Fecha}' (se espera yyyy-MM-dd)");
                if (Validador.Vacio(r.Comentario))
                    return (-2, "Comentario obligatorio vacío");
                if (r.Comentario.Length > 300)
                    return (-2, "Comentario excede 300 caracteres");
                if (!Clasificador.TryPorNombre(r.Clasificacion, out var idClasificacion))
                    return (-2, $"Clasificación inválida: '{r.Clasificacion}'");
                if (!Validador.TryEnteroPositivo(r.Puntaje, out var puntaje) || puntaje > 5)
                    return (-2, $"PuntajeSatisfacción inválido: '{r.Puntaje}' (debe ser 1 a 5)");

                idFuente ??= await FuenteLookup.ObtenerIdPorTipoAsync(conn, "CSV");
                if (idFuente == null)
                    return (-1, "Integridad referencial: no existe ninguna fuente de tipo 'CSV' en FuenteDatos");

                return await EjecutarInsertAsync(conn, "dbo.usp_InsertarOpinion",
                    new SqlParameter("@IdOpinion", idOpinion),
                    new SqlParameter("@IdCliente", idCliente),
                    new SqlParameter("@IdProducto", idProducto),
                    new SqlParameter("@IdFuente", idFuente),
                    new SqlParameter("@Fecha", fecha),
                    new SqlParameter("@Comentario", r.Comentario),
                    new SqlParameter("@IdClasificacion", idClasificacion),
                    new SqlParameter("@PuntajeSatisfaccion", (byte)puntaje));
            });
        }
    }
}
