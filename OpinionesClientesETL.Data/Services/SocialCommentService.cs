using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using OpinionesClientesETL.Data.Interfaces;
using OpinionesClientesETL.Data.Models.Csv;
using OpinionesClientesETL.Data.Result;
using OpinionesClientesETL.Data.Validation;

namespace OpinionesClientesETL.Data.Services
{
    /// <summary>
    /// Carga social_comments.csv en ComentariosSociales.
    /// - IdComment tiene formato T0001.
    /// - IdCliente y IdProducto traen prefijo (C019, P003): se quita para obtener el número.
    /// - IdCliente vacío NO se rechaza: se guarda NULL (usuario no identificado).
    /// </summary>
    public class SocialCommentService : LoadServiceBase, ISocialCommentService
    {
        private static readonly string[] Plataformas = { "Instagram", "Facebook", "Twitter" };

        public Task<LoadResult> LoadSocialComments()
        {
            string? idFuente = null;   // fuente de tipo 'Red Social'

            return CargarCsvAsync<SocialCommentCsv>("social_comments.csv", async (conn, r) =>
            {
                if (!Regex.IsMatch(r.IdComment ?? "", @"^T\d{1,9}$"))
                    return (-2, $"IdComment inválido: '{r.IdComment}' (se espera formato T0001)");

                // Cliente opcional
                int? idCliente = null;
                if (!Validador.Vacio(r.IdCliente))
                {
                    if (!Validador.TryQuitarPrefijo(r.IdCliente, 'C', out var c))
                        return (-2, $"IdCliente con formato inválido: '{r.IdCliente}' (se espera C###)");
                    idCliente = c;
                }

                if (!Validador.TryQuitarPrefijo(r.IdProducto, 'P', out var idProducto))
                    return (-2, $"IdProducto con formato inválido o vacío: '{r.IdProducto}' (se espera P###)");

                var plataforma = Plataformas.FirstOrDefault(p => p.Equals(r.Fuente, StringComparison.OrdinalIgnoreCase));
                if (plataforma == null)
                    return (-2, $"Plataforma inválida: '{r.Fuente}' (permitidas: Instagram, Facebook, Twitter)");

                if (!Validador.TryFecha(r.Fecha, out var fecha))
                    return (-2, $"Fecha inválida: '{r.Fecha}' (se espera yyyy-MM-dd)");
                if (Validador.Vacio(r.Comentario))
                    return (-2, "Comentario obligatorio vacío");
                if (r.Comentario.Length > 300)
                    return (-2, "Comentario excede 300 caracteres");

                idFuente ??= await FuenteLookup.ObtenerIdPorTipoAsync(conn, "Red Social");
                if (idFuente == null)
                    return (-1, "Integridad referencial: no existe ninguna fuente de tipo 'Red Social' en FuenteDatos");

                byte idClasificacion = Clasificador.ParaSocial(r.Comentario);

                return await EjecutarInsertAsync(conn, "dbo.usp_InsertarComentarioSocial",
                    new SqlParameter("@IdComentario", r.IdComment),
                    new SqlParameter("@IdCliente", (object?)idCliente ?? DBNull.Value),
                    new SqlParameter("@IdProducto", idProducto),
                    new SqlParameter("@IdFuente", idFuente),
                    new SqlParameter("@Plataforma", plataforma),
                    new SqlParameter("@Fecha", fecha),
                    new SqlParameter("@Comentario", r.Comentario),
                    new SqlParameter("@IdClasificacion", idClasificacion));
            });
        }
    }
}
