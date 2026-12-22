using WorkingDays.Core;

namespace WorkingDays.Tests;

public class WorkingDayCalculatorTests
{
    [Theory]
    [InlineData("2026-03-02", "2026-03-02", 1)]     // a plain Monday, both ends included
    [InlineData("2026-03-07", "2026-03-08", 0)]     // a weekend
    [InlineData("2026-03-02", "2026-03-08", 5)]     // a full week
    [InlineData("2026-07-13", "2026-07-17", 4)]     // Bastille Day on a Tuesday
    [InlineData("2026-12-24", "2027-01-04", 6)]     // across two years
    [InlineData("2026-01-01", "2026-12-31", 252)]   // a full year
    public void Count_excludes_weekends_and_holidays(string start, string end, int expected) =>
        Assert.Equal(expected, WorkingDayCalculator.Count(DateOnly.Parse(start), DateOnly.Parse(end)));

    [Theory]
    [InlineData("2026-01-01", "2026-12-31", 249)]   // a full year
    [InlineData("2026-07-13", "2026-07-13", 0)]     // Monday before a Tuesday holiday outside the period
    [InlineData("2026-05-15", "2026-05-15", 0)]     // Friday after a Thursday holiday outside the period
    [InlineData("2026-11-09", "2026-11-13", 4)]     // a Wednesday holiday makes no bridge
    [InlineData("2029-12-31", "2029-12-31", 0)]     // bridge to January 1 of the next year
    [InlineData("2043-05-04", "2043-05-08", 3)]     // a Friday holiday after Ascension Day, excluded once
    [InlineData("9999-12-31", "9999-12-31", 1)]     // the last possible date
    public void Count_can_exclude_bridges(string start, string end, int expected) =>
        Assert.Equal(
            expected,
            WorkingDayCalculator.Count(DateOnly.Parse(start), DateOnly.Parse(end), excludeBridges: true));

    [Fact]
    public void Count_keeps_bridges_by_default() =>
        Assert.Equal(1, WorkingDayCalculator.Count(new DateOnly(2029, 12, 31), new DateOnly(2029, 12, 31)));

    [Theory]
    [InlineData("2026-03-02", 10, false, "2026-03-16")]  // ten working days
    [InlineData("2026-03-02", 1, false, "2026-03-03")]   // one day
    [InlineData("2026-03-06", 1, false, "2026-03-09")]   // from a Friday
    [InlineData("2026-03-07", 10, false, "2026-03-20")]  // from a Saturday
    [InlineData("2026-03-08", 1, false, "2026-03-09")]   // from a Sunday
    [InlineData("2026-07-14", 1, false, "2026-07-15")]   // from a holiday
    [InlineData("2026-12-31", 1, false, "2027-01-04")]   // into the next year
    [InlineData("2026-07-10", 1, false, "2026-07-13")]   // bridge kept by default
    [InlineData("2026-07-10", 1, true, "2026-07-15")]    // bridge and holiday skipped
    [InlineData("2029-12-28", 1, true, "2030-01-02")]    // December 31 bridge
    [InlineData("9999-12-30", 1, false, "9999-12-31")]   // the last possible date
    public void DueDate_returns_the_nth_working_day_after_the_start(
        string start, int workingDays, bool excludeBridges, string expected) =>
        Assert.Equal(
            DateOnly.Parse(expected),
            WorkingDayCalculator.DueDate(DateOnly.Parse(start), workingDays, excludeBridges));

    [Theory]
    [InlineData("9999-12-31", 1)]
    [InlineData("2026-03-02", int.MaxValue)]
    public void DueDate_returns_null_after_the_last_possible_date(string start, int workingDays) =>
        Assert.Null(WorkingDayCalculator.DueDate(DateOnly.Parse(start), workingDays));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void DueDate_rejects_less_than_one_working_day(int workingDays) =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            WorkingDayCalculator.DueDate(new DateOnly(2026, 3, 2), workingDays));

    [Theory]
    [InlineData("metropole", 252, 254)]
    [InlineData("alsace-moselle", 252, 254)]                 // December 26 on a weekend both years
    [InlineData("alsace-moselle-vendredi-saint", 251, 253)]
    [InlineData("guadeloupe", 251, 253)]
    [InlineData("martinique", 251, 254)]
    [InlineData("guyane", 251, 253)]
    [InlineData("la-reunion", 252, 253)]                     // December 20, 2026 is a Sunday
    [InlineData("mayotte", 251, 253)]
    public void Count_uses_the_holidays_of_the_territory(string name, int expected2026, int expected2027)
    {
        var territory = Named(name);

        Assert.Equal(
            expected2026,
            WorkingDayCalculator.Count(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), territory: territory));
        Assert.Equal(
            expected2027,
            WorkingDayCalculator.Count(new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), territory: territory));
    }

    [Theory]
    [InlineData("guadeloupe", "2027-05-28")]      // Friday after a Thursday local holiday
    [InlineData("mayotte", "2027-04-26")]         // Monday before a Tuesday local holiday
    [InlineData("alsace-moselle", "2024-12-27")]  // Friday after a Thursday December 26
    public void Count_excludes_the_bridges_of_local_holidays(string name, string bridge)
    {
        var day = DateOnly.Parse(bridge);

        Assert.Equal(0, WorkingDayCalculator.Count(day, day, excludeBridges: true, Named(name)));
        Assert.Equal(1, WorkingDayCalculator.Count(day, day, territory: Named(name)));
        Assert.Equal(1, WorkingDayCalculator.Count(day, day, excludeBridges: true));
    }

    [Theory]
    [InlineData("metropole", "2026-05-21", 1, "2026-05-22")]
    [InlineData("martinique", "2026-05-21", 1, "2026-05-26")]
    [InlineData("metropole", "2026-12-31", 60, "2027-03-26")]
    [InlineData("alsace-moselle-vendredi-saint", "2026-12-31", 60, "2027-03-30")]  // the next year's Good Friday
    public void DueDate_uses_the_holidays_of_the_territory(
        string name, string start, int workingDays, string expected) =>
        Assert.Equal(
            DateOnly.Parse(expected),
            WorkingDayCalculator.DueDate(DateOnly.Parse(start), workingDays, territory: Named(name)));

    [Theory]
    [InlineData("metropole", 65)]
    [InlineData("alsace-moselle-vendredi-saint", 64)]
    public void Count_uses_the_territory_in_every_year(string name, int expected) =>
        Assert.Equal(
            expected,
            WorkingDayCalculator.Count(new DateOnly(2026, 12, 24), new DateOnly(2027, 3, 26), territory: Named(name)));

    private static Territory Named(string name) => Territory.All.Single(territory => territory.Name == name);

    [Fact]
    public void Count_rejects_an_end_before_the_start() =>
        Assert.Throws<ArgumentException>(() =>
            WorkingDayCalculator.Count(new DateOnly(2026, 3, 3), new DateOnly(2026, 3, 2)));
}
