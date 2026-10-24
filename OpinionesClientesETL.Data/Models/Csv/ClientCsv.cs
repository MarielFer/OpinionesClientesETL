namespace OpinionesClientesETL.Data.Models.Csv
{
    /// <summary>
    /// Una fila de clients.csv. Todo se lee como texto; la conversión y validación
    /// de tipos se hace después, fila por fila, para poder rechazar solo la fila mala.
    /// </summary>
    public class ClientCsv
    {
        public string IdCliente { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
