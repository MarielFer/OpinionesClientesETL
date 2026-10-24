namespace OpinionesClientesETL.Data.Models.Csv
{
    /// <summary>
    /// Una fila de social_comments.csv. IdCliente puede venir vacío (usuario no identificado).
    /// La columna "Fuente" de este archivo es la plataforma: Instagram, Facebook o Twitter.
    /// </summary>
    public class SocialCommentCsv
    {
        public string IdComment { get; set; } = string.Empty;
        public string IdCliente { get; set; } = string.Empty;
        public string IdProducto { get; set; } = string.Empty;
        public string Fuente { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Comentario { get; set; } = string.Empty;
    }
}
