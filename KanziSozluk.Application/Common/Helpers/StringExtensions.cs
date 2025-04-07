using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanziSozluk.Application.Common.Helpers
{
    public static class StringExtensions
    {
        public static string SafeToString(this string? value)
        {
            return value ?? string.Empty;
        }

        public static string SafeTrim(this string? value)
        {
            return value?.Trim() ?? string.Empty;
        }

        public static string SafeSubstring(this string? value, int startIndex, int? length = null)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (startIndex < 0 || startIndex >= value.Length)
                return string.Empty;

            if (length.HasValue)
            {
                int safeLength = Math.Min(length.Value, value.Length - startIndex);
                return value.Substring(startIndex, safeLength);
            }

            return value.Substring(startIndex);
        }

        public static string SafeReplace(this string? value, string oldValue, string newValue)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value.Replace(oldValue, newValue);
        }

        public static string SafeToLower(this string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value.ToLower();
        }

        public static bool SafeContains(this string? value, string keyword, StringComparison comparison = StringComparison.Ordinal)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(keyword))
                return false;

            return value.Contains(keyword, comparison);
        }

        public static bool SafeEquals(this string? value, string? other, StringComparison comparison = StringComparison.Ordinal)
        {
            return string.Equals(value, other, comparison);
        }

        public static bool SafeStrToBool(this string? value)
        {
            if (String.IsNullOrWhiteSpace(value) || String.IsNullOrEmpty(value))
                return false;

            return value.SafeToLower().SafeContains("success") ||
                   value.SafeToLower().SafeContains("evet") ||
                   value.SafeToLower().SafeContains("dogru") ||
                   value.SafeToLower().SafeContains("doğru") ||
                   value.SafeToLower().SafeContains("true") ||
                   value.SafeToLower().SafeContains("basarili") ||
                   value.SafeToLower().SafeContains("başarılı");
        }

    }
}
