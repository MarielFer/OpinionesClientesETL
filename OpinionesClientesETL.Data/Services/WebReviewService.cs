using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using OpinionesClientesETL.Data.Interfaces;
using OpinionesClientesETL.Data.Models.Csv;
using OpinionesClientesETL.Data.Result;
using OpinionesClientesETL.Data.Validation;

namespace OpinionesClientesETL.Data.Services
{
    /// <summary>
    /// Carga web_reviews.csv en ResenasWeb.
    /// IdReview tiene formato W0001; IdCliente e IdProducto traen prefijo (C007, P016).
    /// </summary>
    public class WebReviewService : LoadServiceBase, IWebReviewService
    {
        public Task<LoadResult> LoadWebReviews()
        {
            string? idFuente = null;   // fuente de tipo 'Web'

            return CargarCsvAsync<WebReviewCsv>("web_reviews.csv", async (conn, r) =>
            {
                if (!Regex.IsMatch(r.IdReview ?? "", @"^W\d{1,9}$"))
                    return (-2, $"IdReview inválido: '{r.IdReview}' (se espera formato W0001)");
                if (!Validador.TryQuitarPrefijo(r.IdCliente, 'C', out var idCliente))
                    return (-2, $"IdCliente con formato inválido o vacío: '{r.IdCliente}' (se espera C###)");
                if (!Validador.TryQuitarPrefijo(r.IdProducto, 'P', out var idProducto))
                    return (-2, $"IdProducto con formato inválido o vacío: '{r.IdProducto}' (se espera P###)");
                if (!Validador.TryFecha(r.Fecha, out var fecha))
                    return (-2, $"Fecha inválida: '{r.Fecha}' (se espera yyyy-MM-dd)");
                if (Validador.Vacio(r.Comentario))
                    return (-2, "Comentario obligatorio vacío");
                if (r.Comentario.Length > 300)
                    return (-2, "Comentario excede 300 caracteres");
                if (!Validador.TryEnteroPositivo(r.Rating, out var rating) || rating > 5)
                    return (-2, $"Rating inválido: '{r.Rating}' (debe ser 1 a 5)");

                idFuente ??= await FuenteLookup.ObtenerIdPorTipoAsync(conn, "Web");
                if (idFuente == null)
                    return (-1, "Integridad referencial: no existe ninguna fuente de tipo 'Web' en FuenteDatos");

                byte idClasificacion = Clasificador.ParaWeb(r.Comentario, rating);

                return await EjecutarInsertAsync(conn, "dbo.usp_InsertarResenaWeb",
                    new SqlParameter("@IdResena", r.IdReview),
                    new SqlParameter("@IdCliente", idCliente),
                    new SqlParameter("@IdProducto", idProducto),
                    new SqlParameter("@IdFuente", idFuente),
                    new SqlParameter("@Fecha", fecha),
                    new SqlParameter("@Comentario", r.Comentario),
                    new SqlParameter("@Rating", (byte)rating),
                    new SqlParameter("@IdClasificacion", idClasificacion));
            });
        }
    }
}
