namespace KanziSozluk.Application.Common.Helpers
{
    public static class BoolExtensions
    {
        /// <summary>
        /// Boolean değerini Türkçe metin olarak döndürür.
        /// </summary>
        /// <param name="value">Dönüştürülecek boolean değeri.</param>
        /// <returns>"Evet" veya "Hayır" olarak Türkçe string döndürür.</returns>
        public static string ToBoolTrString(this bool value)
        {
            return value ? "Evet" : "Hayır";
        }

        public static bool PNot(this bool value)
        {
            return !value;
        }

        /// <summary>
        /// String değerde en az 1 boşluk olmayan karakter arar.
        /// </summary>
        /// <param name="value">Dönüştürülecek string değeri.</param>
        /// <returns>true veya false olarak boolean değer döndürür.</returns>
        public static bool IsNullOrWhiteSpaceOrEmpty(this string? value)
        {
            if (String.IsNullOrWhiteSpace(value))
                return true;
            if (String.IsNullOrEmpty(value))
                return true;

            return false;
        }
    }
}
