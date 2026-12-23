namespace RDService.Implement
{
    public static class AnnualLeaveMonthlyAccrualCalculator
    {
        private const int MonthlyAccrualDay = 15;
        private const int MonthlyAccrualHour = 7;

        public static IEnumerable<DateTime> GetEligibleMonthEnds(int year, DateTime currentDate)
        {
            if (year < 1 || year > currentDate.Year)
            {
                yield break;
            }

            var lastEligibleMonth = 12;
            if (year == currentDate.Year)
            {
                lastEligibleMonth = currentDate.Month;
                if (currentDate.Day < MonthlyAccrualDay)
                {
                    lastEligibleMonth--;
                }
            }

            for (var month = 1; month <= lastEligibleMonth; month++)
            {
                yield return GetMonthEnd(year, month);
            }
        }

        internal static DateTime GetMonthEnd(int year, int month)
        {
            return new DateTime(year, month, DateTime.DaysInMonth(year, month));
        }

        internal static DateTime GetRecordedDate(int year, int month)
        {
            return new DateTime(year, month, MonthlyAccrualDay, MonthlyAccrualHour, 0, 0);
        }
    }
}
