namespace OpinionesClientesETL.Data.Models.Csv
{
    /// <summary>Una fila de fuente_datos.csv.</summary>
    public class FuenteCsv
    {
        public string IdFuente { get; set; } = string.Empty;
        public string TipoFuente { get; set; } = string.Empty;
        public string FechaCarga { get; set; } = string.Empty;
    }
}
