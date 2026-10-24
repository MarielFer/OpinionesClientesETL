using System.Globalization;
using System.Text.RegularExpressions;

namespace OpinionesClientesETL.Data.Validation
{
    /// <summary>
    /// Funciones de validación y limpieza reutilizadas por todos los servicios de carga.
    /// </summary>
    public static class Validador
    {
        private static readonly Regex EmailRegex =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        /// <summary>Convierte texto a entero positivo. Falla si está vacío o no es número.</summary>
        public static bool TryEnteroPositivo(string? texto, out int valor)
        {
            valor = 0;
            return int.TryParse(texto?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out valor)
                   && valor > 0;
        }

        /// <summary>Convierte una fecha con formato yyyy-MM-dd.</summary>
        public static bool TryFecha(string? texto, out DateTime fecha)
        {
            return DateTime.TryParseExact(texto?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out fecha);
        }

        public static bool EmailValido(string? email) =>
            !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email.Trim());

        /// <summary>
        /// Quita el prefijo de un identificador: "C019" con prefijo 'C' devuelve 19.
        /// Si no tiene el prefijo o lo que sigue no es un número, devuelve false.
        /// </summary>
        public static bool TryQuitarPrefijo(string? texto, char prefijo, out int valor)
        {
            valor = 0;
            var t = texto?.Trim();
            if (string.IsNullOrEmpty(t) || char.ToUpperInvariant(t[0]) != char.ToUpperInvariant(prefijo))
                return false;
            return TryEnteroPositivo(t.Substring(1), out valor);
        }

        public static bool Vacio(string? texto) => string.IsNullOrWhiteSpace(texto);
    }
}
