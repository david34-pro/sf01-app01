namespace WorkingDays.Core;

/// <summary>French public holidays: the common ones, plus those of a <see cref="Territory"/>.</summary>
public static class FrenchHolidays
{
    /// <summary>Returns the holidays of a year in a territory.</summary>
    /// <param name="year">Calendar year.</param>
    /// <param name="territory">Territory; metropolitan France when <c>null</c>.</param>
    public static IReadOnlySet<DateOnly> ForYear(int year, Territory? territory = null)
    {
        var easter = EasterSunday(year);

        var holidays = new HashSet<DateOnly>
        {
            new(year, 1, 1),      // New Year's Day
            easter.AddDays(1),    // Easter Monday
            new(year, 5, 1),      // Labour Day
            new(year, 5, 8),      // Victory in Europe Day
            easter.AddDays(39),   // Ascension Day
            easter.AddDays(50),   // Whit Monday
            new(year, 7, 14),     // Bastille Day
            new(year, 8, 15),     // Assumption
            new(year, 11, 1),     // All Saints' Day
            new(year, 11, 11),    // Armistice Day
            new(year, 12, 25),    // Christmas Day
        };

        holidays.UnionWith((territory ?? Territory.MetropolitanFrance).LocalHolidays(year));
        return holidays;
    }

    /// <summary>Gregorian Easter Sunday (Meeus/Jones/Butcher algorithm).</summary>
    public static DateOnly EasterSunday(int year)
    {
        var a = year % 19;
        var b = year / 100;
        var c = year % 100;
        var d = b / 4;
        var e = b % 4;
        var f = (b + 8) / 25;
        var g = (b - f + 1) / 3;
        var h = (19 * a + b - d - g + 15) % 30;
        var i = c / 4;
        var k = c % 4;
        var l = (32 + 2 * e + 2 * i - h - k) % 7;
        var m = (a + 11 * h + 22 * l) / 451;
        var monthAndDay = h + l - 7 * m + 114;

        return new DateOnly(year, monthAndDay / 31, monthAndDay % 31 + 1);
    }
}
