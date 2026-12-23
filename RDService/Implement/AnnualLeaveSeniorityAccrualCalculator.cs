namespace RDService.Implement
{
    internal static class AnnualLeaveSeniorityAccrualCalculator
    {
        private const int YearsPerAdditionalLeaveDay = 5;

        internal static bool IsValidEmploymentStartDate(DateTime? employmentStartDate, DateTime today)
        {
            return employmentStartDate.HasValue
                && employmentStartDate.Value.Date > DateTime.MinValue
                && employmentStartDate.Value.Date <= today.Date;
        }

        internal static (int Days, DateTime EffectiveDate) Calculate(
            DateTime? employmentStartDate, int year, DateTime today)
        {
            if (year < DateTime.MinValue.Year || year > today.Year
                || !IsValidEmploymentStartDate(employmentStartDate, today))
            {
                return default;
            }

            var startDate = employmentStartDate.GetValueOrDefault().Date;
            var completedYears = year - startDate.Year;
            if (completedYears < YearsPerAdditionalLeaveDay)
            {
                return default;
            }

            var anniversary = startDate.AddYears(completedYears);
            return anniversary <= today.Date
                ? (completedYears / YearsPerAdditionalLeaveDay, anniversary)
                : default;
        }
    }
}
