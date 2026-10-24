namespace OpinionesClientesETL.Data.Result
{
    /// <summary>
    /// Resultado básico de una operación (mismo patrón que el proyecto del profesor).
    /// </summary>
    public class OperactionResult
    {
        public OperactionResult()
        {
            Success = true;
        }

        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}
