using WorkingDays.Core;

namespace WorkingDays.Tests;

public class FrenchHolidaysTests
{
    [Theory]
    [InlineData(2008, 3, 23)]
    [InlineData(2024, 3, 31)]
    [InlineData(2025, 4, 20)]
    [InlineData(2026, 4, 5)]
    [InlineData(2027, 3, 28)]
    [InlineData(2038, 4, 25)]
    public void EasterSunday_matches_the_calendar(int year, int month, int day) =>
        Assert.Equal(new DateOnly(year, month, day), FrenchHolidays.EasterSunday(year));

    [Fact]
    public void ForYear_returns_the_eleven_holidays_of_2026()
    {
        DateOnly[] expected =
        [
            new(2026, 1, 1), new(2026, 4, 6), new(2026, 5, 1), new(2026, 5, 8),
            new(2026, 5, 14), new(2026, 5, 25), new(2026, 7, 14), new(2026, 8, 15),
            new(2026, 11, 1), new(2026, 11, 11), new(2026, 12, 25),
        ];

        Assert.Equal(expected, FrenchHolidays.ForYear(2026).Order());
    }

    [Fact]
    public void ForYear_merges_holidays_that_fall_on_the_same_day() =>
        Assert.Equal(10, FrenchHolidays.ForYear(2008).Count); // Ascension Day and Labour Day: 1 May 2008

    [Theory]
    [InlineData("metropole")]
    [InlineData("alsace-moselle", "2026-12-26")]
    [InlineData("alsace-moselle-vendredi-saint", "2026-04-03", "2026-12-26")]
    [InlineData("guadeloupe", "2026-05-27")]
    [InlineData("martinique", "2026-05-22")]
    [InlineData("guyane", "2026-06-10")]
    [InlineData("la-reunion", "2026-12-20")]
    [InlineData("mayotte", "2026-04-27")]
    public void ForYear_adds_only_the_local_holidays_of_the_territory(string name, params string[] localHolidays)
    {
        var territory = Territory.All.Single(known => known.Name == name);
        var expected = FrenchHolidays.ForYear(2026).Concat(localHolidays.Select(DateOnly.Parse)).Order();

        Assert.Equal(expected, FrenchHolidays.ForYear(2026, territory).Order());
    }

    [Fact]
    public void ForYear_defaults_to_metropolitan_France() =>
        Assert.Equal(
            FrenchHolidays.ForYear(2026).Order(),
            FrenchHolidays.ForYear(2026, Territory.MetropolitanFrance).Order());

    [Theory]
    [InlineData(2026, 4, 3)]
    [InlineData(2027, 3, 26)]
    public void ForYear_moves_Good_Friday_with_Easter(int year, int month, int day) =>
        Assert.Contains(
            new DateOnly(year, month, day),
            FrenchHolidays.ForYear(year, Territory.AlsaceMoselleGoodFriday));

    [Fact]
    public void Territory_names_are_unique() =>
        Assert.Distinct(Territory.All.Select(territory => territory.Name));
}
