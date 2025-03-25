namespace KanziSozluk.Application.Common.Helpers
{
    public static class DateExtensions
    {
        public static string ToPrivateDateString(this DateTime date, bool special = false)
        {
            if (date == null)
                return string.Empty;
            else
            {
                return date.ToString(special ? "dd.MM.yyyy HH:mm:ss" : "dd.MM.yyyy");
            }
            
        }

        public static string ToPrivateNullableDateString(this DateTime? date, bool special = false)
        {
            if (date == null)
                return string.Empty;
            else
            {
                return date.Value.ToString(special ? "dd.MM.yyyy HH:mm:ss" : "dd.MM.yyyy");
            }
        }

        public static int ToYearDifferenceInt(this DateTime date, bool calculateDayDifference = false)
        {
            if (calculateDayDifference)
            {
                int yearDifference = (DateTime.Now.Year - date.Year);

                if (DateTime.Now < date.AddYears(yearDifference))
                {
                    yearDifference -= 1;
                }

                return yearDifference;
            }
            else
                return (DateTime.Now.Year - date.Year);
        }
    }
}
