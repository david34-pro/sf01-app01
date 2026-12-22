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
}
