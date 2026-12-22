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

    [Fact]
    public void Count_rejects_an_end_before_the_start() =>
        Assert.Throws<ArgumentException>(() =>
            WorkingDayCalculator.Count(new DateOnly(2026, 3, 3), new DateOnly(2026, 3, 2)));
}
