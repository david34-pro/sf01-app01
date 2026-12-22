namespace WorkingDays.Core;

public static class WorkingDayCalculator
{
    /// <summary>Counts working days from <paramref name="start"/> to <paramref name="end"/>, both included.</summary>
    /// <param name="start">First day of the period.</param>
    /// <param name="end">Last day of the period.</param>
    /// <param name="excludeBridges">
    /// Also excludes bridge days: a Monday before a holiday, or a Friday after a holiday.
    /// </param>
    /// <exception cref="ArgumentException"><paramref name="end"/> is before <paramref name="start"/>.</exception>
    public static int Count(DateOnly start, DateOnly end, bool excludeBridges = false)
    {
        if (end < start)
        {
            throw new ArgumentException("The end date must not be before the start date.", nameof(end));
        }

        var count = 0;
        for (var year = start.Year; year <= end.Year; year++)
        {
            var holidays = FrenchHolidays.ForYear(year);
            var first = year == start.Year ? start : new DateOnly(year, 1, 1);
            var last = year == end.Year ? end : new DateOnly(year, 12, 31);

            for (var dayNumber = first.DayNumber; dayNumber <= last.DayNumber; dayNumber++)
            {
                var day = DateOnly.FromDayNumber(dayNumber);
                if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !holidays.Contains(day)
                    && !(excludeBridges && IsBridge(day, holidays)))
                {
                    count++;
                }
            }
        }

        return count;
    }

    // The day of the week is checked first, so the neighbouring day always exists in DateOnly.
    // December 31 is special: the next day is January 1 of the following year, always a holiday,
    // which is not in the holidays of the current year.
    private static bool IsBridge(DateOnly day, IReadOnlySet<DateOnly> holidays) => day.DayOfWeek switch
    {
        DayOfWeek.Monday => day is { Month: 12, Day: 31 } || holidays.Contains(day.AddDays(1)),
        DayOfWeek.Friday => holidays.Contains(day.AddDays(-1)),
        _ => false,
    };
}
