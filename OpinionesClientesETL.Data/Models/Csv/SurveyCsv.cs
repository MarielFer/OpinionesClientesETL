using CsvHelper.Configuration.Attributes;

namespace OpinionesClientesETL.Data.Models.Csv
{
    /// <summary>Una fila de surveys_part1.csv. Los encabezados reales llevan tilde.</summary>
    public class SurveyCsv
    {
        public string IdOpinion { get; set; } = string.Empty;
        public string IdCliente { get; set; } = string.Empty;
        public string IdProducto { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Comentario { get; set; } = string.Empty;

        [Name("Clasificación")]
        public string Clasificacion { get; set; } = string.Empty;

        [Name("PuntajeSatisfacción")]
        public string Puntaje { get; set; } = string.Empty;

        public string Fuente { get; set; } = string.Empty;
    }
}
