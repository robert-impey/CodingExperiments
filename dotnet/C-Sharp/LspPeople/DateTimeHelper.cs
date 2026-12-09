namespace LspPeople;

internal static class DateTimeHelper
{
    internal static int YearsSince(DateOnly startDate) => (int)((DateTime.Now - startDate.ToDateTime(TimeOnly.MinValue)).Days / 365.25);
}
