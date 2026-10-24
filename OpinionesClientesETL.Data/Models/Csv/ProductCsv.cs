using CsvHelper.Configuration.Attributes;

namespace OpinionesClientesETL.Data.Models.Csv
{
    /// <summary>Una fila de products.csv. El encabezado real es "Categoría" (con tilde).</summary>
    public class ProductCsv
    {
        public string IdProducto { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;

        [Name("Categoría")]
        public string Categoria { get; set; } = string.Empty;
    }
}
