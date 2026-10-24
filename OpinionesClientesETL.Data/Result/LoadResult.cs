namespace OpinionesClientesETL.Data.Result
{
    /// <summary>
    /// Resultado de cargar UN archivo CSV: extiende OperactionResult con los contadores
    /// que pide la práctica (procesados, insertados y rechazados).
    /// Regla: Procesados = Insertados + Rechazados.
    /// </summary>
    public class LoadResult : OperactionResult
    {
        public string Archivo { get; set; } = string.Empty;
        public int Procesados { get; set; }
        public int Insertados { get; set; }
        public int Rechazados { get; set; }   // incluye los duplicados
        public int Duplicados { get; set; }   // subconjunto de Rechazados
    }
}
