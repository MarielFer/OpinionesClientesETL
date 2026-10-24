using System.Data;
using Microsoft.Data.SqlClient;

namespace OpinionesClientesETL.Data.Services
{
    /// <summary>
    /// Busca en FuenteDatos el IdFuente que le corresponde a cada archivo, porque
    /// surveys, social_comments y web_reviews no traen esa columna.
    /// Usa el procedimiento usp_ObtenerFuentePorTipo (primera fuente del tipo pedido).
    /// </summary>
    public static class FuenteLookup
    {
        public static async Task<string?> ObtenerIdPorTipoAsync(SqlConnection conn, string tipoFuente)
        {
            using var cmd = new SqlCommand("dbo.usp_ObtenerFuentePorTipo", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@TipoFuente", tipoFuente);
            var pId = new SqlParameter("@IdFuente", SqlDbType.VarChar, 10) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(pId);

            await cmd.ExecuteNonQueryAsync();

            return pId.Value == DBNull.Value ? null : (string)pId.Value;
        }
    }
}
