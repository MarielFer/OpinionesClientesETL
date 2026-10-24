using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace OpinionesClientesETL.Data.Validation
{
    /// <summary>
    /// Calcula el IdClasificacion (1 = Positiva, 2 = Negativa, 3 = Neutra).
    /// Las encuestas ya traen la clasificación en el CSV; los comentarios sociales y las
    /// reseñas web no, así que se calcula con palabras clave del comentario.
    ///
    /// Regla: puntaje = (palabras positivas) - (palabras negativas)
    ///   puntaje > 0 -> Positiva      puntaje < 0 -> Negativa
    ///   puntaje = 0 (sin palabras clave o empate):
    ///       - reseña web -> se decide con el Rating (1-2 Negativa, 3 Neutra, 4-5 Positiva)
    ///       - comentario social -> Neutra
    /// El texto se compara en minúsculas y sin tildes, y por palabra completa
    /// (así "insatisfecho" no cuenta como "satisfecho").
    /// </summary>
    public static class Clasificador
    {
        public const byte Positiva = 1;
        public const byte Negativa = 2;
        public const byte Neutra = 3;

        private static readonly Regex Positivas = new(
            @"\b(excelente|encanta|recomendable|recomiendo|superior|contento|perfecto|satisfecho|gran relacion)\b",
            RegexOptions.Compiled);

        private static readonly Regex Negativas = new(
            @"\b(mala|pesima|danado|tardio|rompio|decepcionado|insatisfecho|no cumple|no funciona|no volveria)\b",
            RegexOptions.Compiled);

        /// <summary>Convierte "Positiva", "Negativa" o "Neutra" a su Id.</summary>
        public static bool TryPorNombre(string? nombre, out byte id)
        {
            id = 0;
            switch (nombre?.Trim().ToLowerInvariant())
            {
                case "positiva": id = Positiva; return true;
                case "negativa": id = Negativa; return true;
                case "neutra": id = Neutra; return true;
                default: return false;
            }
        }

        public static byte ParaSocial(string comentario)
        {
            int p = Puntuar(comentario);
            if (p > 0) return Positiva;
            if (p < 0) return Negativa;
            return Neutra;
        }

        public static byte ParaWeb(string comentario, int rating)
        {
            int p = Puntuar(comentario);
            if (p > 0) return Positiva;
            if (p < 0) return Negativa;
            if (rating <= 2) return Negativa;
            if (rating == 3) return Neutra;
            return Positiva;
        }

        private static int Puntuar(string comentario)
        {
            var t = Normalizar(comentario);
            return Positivas.Matches(t).Count - Negativas.Matches(t).Count;
        }

        /// <summary>Minúsculas y sin tildes ("Pésima" -> "pesima", "dañado" -> "danado").</summary>
        private static string Normalizar(string texto)
        {
            var descompuesto = texto.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in descompuesto)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            return sb.ToString();
        }
    }
}
