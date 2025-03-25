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
    }
}
