namespace WorkingDays.Core;

public static class WorkingDayCalculator
{
    /// <summary>Counts working days from <paramref name="start"/> to <paramref name="end"/>, both included.</summary>
    /// <param name="start">First day of the period.</param>
    /// <param name="end">Last day of the period.</param>
    /// <param name="excludeBridges">
    /// Also excludes bridge days: a Monday before a holiday, or a Friday after a holiday.
    /// </param>
    /// <param name="territory">Territory whose holidays apply; metropolitan France when <c>null</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="end"/> is before <paramref name="start"/>.</exception>
    public static int Count(
        DateOnly start, DateOnly end, bool excludeBridges = false, Territory? territory = null)
    {
        if (end < start)
        {
            throw new ArgumentException("The end date must not be before the start date.", nameof(end));
        }

        var count = 0;
        for (var year = start.Year; year <= end.Year; year++)
        {
            var holidays = FrenchHolidays.ForYear(year, territory);
            var first = year == start.Year ? start : new DateOnly(year, 1, 1);
            var last = year == end.Year ? end : new DateOnly(year, 12, 31);

            for (var dayNumber = first.DayNumber; dayNumber <= last.DayNumber; dayNumber++)
            {
                if (IsWorkingDay(DateOnly.FromDayNumber(dayNumber), holidays, excludeBridges))
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>
    /// Returns the <paramref name="workingDays"/>-th working day after <paramref name="start"/>.
    /// The start date itself is never counted.
    /// </summary>
    /// <param name="start">Day the period is counted from.</param>
    /// <param name="workingDays">Number of working days, at least 1.</param>
    /// <param name="excludeBridges">
    /// Also excludes bridge days: a Monday before a holiday, or a Friday after a holiday.
    /// </param>
    /// <param name="territory">Territory whose holidays apply; metropolitan France when <c>null</c>.</param>
    /// <returns>The due date, or <c>null</c> if it is after <see cref="DateOnly.MaxValue"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="workingDays"/> is less than 1.</exception>
    public static DateOnly? DueDate(
        DateOnly start, int workingDays, bool excludeBridges = false, Territory? territory = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(workingDays, 1);

        var remaining = workingDays;
        var year = 0;
        IReadOnlySet<DateOnly> holidays = new HashSet<DateOnly>();

        // Day numbers are walked so that no date after DateOnly.MaxValue is ever created.
        for (var dayNumber = start.DayNumber + 1; dayNumber <= DateOnly.MaxValue.DayNumber; dayNumber++)
        {
            var day = DateOnly.FromDayNumber(dayNumber);
            if (day.Year != year)
            {
                year = day.Year;
                holidays = FrenchHolidays.ForYear(year, territory);
            }

            if (IsWorkingDay(day, holidays, excludeBridges) && --remaining == 0)
            {
                return day;
            }
        }

        return null;
    }

    // The holidays must be those of the year of the day.
    private static bool IsWorkingDay(DateOnly day, IReadOnlySet<DateOnly> holidays, bool excludeBridges) =>
        day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)
        && !holidays.Contains(day)
        && !(excludeBridges && IsBridge(day, holidays));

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
