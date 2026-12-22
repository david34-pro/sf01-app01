using WorkingDays.Cli;
using WorkingDays.Core;

namespace WorkingDays.Tests;

public class CommandLineTests
{
    [Fact]
    public void Holidays_lists_the_holidays_of_2026_in_order()
    {
        var (exitCode, output, error) = Run("--holidays", "2026");

        string[] expected =
        [
            "2026-01-01", "2026-04-06", "2026-05-01", "2026-05-08",
            "2026-05-14", "2026-05-25", "2026-07-14", "2026-08-15",
            "2026-11-01", "2026-11-11", "2026-12-25",
        ];
        Assert.Equal(0, exitCode);
        Assert.Equal(expected, Lines(output));
        Assert.Empty(error);
    }

    [Fact]
    public void Holidays_lists_a_shared_date_once()
    {
        var (exitCode, output, _) = Run("--holidays", "2008");

        var lines = Lines(output);
        Assert.Equal(0, exitCode);
        Assert.Equal(10, lines.Length);
        Assert.Single(lines, "2008-05-01");
    }

    [Theory]
    [InlineData("1", "0001-01-01")]
    [InlineData("26", "0026-01-01")]
    [InlineData("9999", "9999-01-01")]
    public void Holidays_accepts_any_year_of_DateOnly(string year, string firstLine)
    {
        var (exitCode, output, error) = Run("--holidays", year);

        Assert.Equal(0, exitCode);
        Assert.Equal(firstLine, Lines(output)[0]);
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("--holidays")]
    [InlineData("--holidays", "abc")]
    [InlineData("--holidays", "")]
    [InlineData("--holidays", "-2026")]
    [InlineData("--holidays", "2026.5")]
    [InlineData("--holidays", "0")]
    [InlineData("--holidays", "10000")]
    [InlineData("--holidays", "99999999999")]
    [InlineData("--holidays", "2026", "2027")]
    [InlineData]
    [InlineData("2026-01-01", "not-a-date")]
    public void Invalid_arguments_print_the_usage(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Usage:", error);
    }

    [Fact]
    public void Usage_shows_both_forms()
    {
        var (_, _, error) = Run();

        Assert.Contains("WorkingDays.Cli <start> <end>", error);
        Assert.Contains("WorkingDays.Cli --holidays <year>", error);
    }

    [Fact]
    public void Two_dates_print_the_number_of_working_days()
    {
        var (exitCode, output, error) = Run("2026-01-01", "2026-12-31");

        Assert.Equal(0, exitCode);
        Assert.Equal(["252"], Lines(output));
        Assert.Empty(error);
    }

    [Fact]
    public void An_end_before_the_start_is_rejected()
    {
        var (exitCode, output, error) = Run("2026-03-03", "2026-03-02");

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.Equal(["The end date must not be before the start date."], Lines(error));
    }

    [Theory]
    [InlineData("--bridges", "2026-01-01", "2026-12-31")]
    [InlineData("2026-01-01", "--bridges", "2026-12-31")]
    [InlineData("2026-01-01", "2026-12-31", "--bridges")]
    public void Bridges_option_excludes_bridges_wherever_it_is(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(0, exitCode);
        Assert.Equal(["249"], Lines(output));
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("--bridges")]
    [InlineData("--bridges", "2026-01-01")]
    [InlineData("--bridges", "2026-01-01", "2026-12-31", "--bridges")]
    [InlineData("--bridges", "--bridges", "2026-01-01")]
    [InlineData("--bridges", "--holidays", "2026")]
    [InlineData("--holidays", "2026", "--bridges")]
    public void Invalid_use_of_the_bridges_option_prints_the_usage(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Usage:", error);
    }

    [Fact]
    public void An_end_before_the_start_is_rejected_with_the_bridges_option()
    {
        var (exitCode, output, error) = Run("2026-03-03", "2026-03-02", "--bridges");

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.Equal(["The end date must not be before the start date."], Lines(error));
    }

    [Fact]
    public void Usage_mentions_the_bridges_option()
    {
        var (_, _, error) = Run();

        Assert.Contains("[--bridges]", error);
    }

    [Theory]
    [InlineData("--holidays", "2026", "--weekday")]
    [InlineData("--holidays", "--weekday", "2026")]
    [InlineData("--weekday", "--holidays", "2026")]
    public void Weekday_option_adds_the_french_day_name_wherever_it_is(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        string[] expected =
        [
            "2026-01-01 jeudi", "2026-04-06 lundi", "2026-05-01 vendredi", "2026-05-08 vendredi",
            "2026-05-14 jeudi", "2026-05-25 lundi", "2026-07-14 mardi", "2026-08-15 samedi",
            "2026-11-01 dimanche", "2026-11-11 mercredi", "2026-12-25 vendredi",
        ];
        Assert.Equal(0, exitCode);
        Assert.Equal(expected, Lines(output));
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("2026-01-01", "2026-12-31", "--weekday")]
    [InlineData("--holidays", "2026", "--weekday", "--weekday")]
    [InlineData("--holidays", "2026", "--weekday", "--bridges")]
    public void Invalid_use_of_the_weekday_option_prints_the_usage(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Usage:", error);
    }

    [Fact]
    public void Help_option_prints_the_usage_on_the_standard_output()
    {
        var (_, _, usage) = Run();

        var (exitCode, output, error) = Run("--help");

        Assert.Equal(0, exitCode);
        Assert.NotEmpty(output);
        Assert.Equal(usage, output);
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("--help", "--bridges")]
    [InlineData("--bridges", "--help")]
    [InlineData("--help", "--weekday")]
    [InlineData("--help", "--help")]
    [InlineData("--help", "2026-01-01", "2026-12-31")]
    [InlineData("2026-01-01", "2026-12-31", "--help")]
    [InlineData("--holidays", "--help")]
    [InlineData("--holidays", "2026", "--help")]
    public void Invalid_use_of_the_help_option_prints_the_usage(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Usage:", error);
    }

    [Fact]
    public void Due_prints_the_due_date()
    {
        var (exitCode, output, error) = Run("--due", "2026-03-02", "10");

        Assert.Equal(0, exitCode);
        Assert.Equal(["2026-03-16"], Lines(output));
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("--bridges", "--due", "2026-07-10", "1")]
    [InlineData("--due", "--bridges", "2026-07-10", "1")]
    [InlineData("--due", "2026-07-10", "1", "--bridges")]
    public void Due_accepts_the_bridges_option_anywhere(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(0, exitCode);
        Assert.Equal(["2026-07-15"], Lines(output));
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("--due")]
    [InlineData("--due", "2026-03-02")]
    [InlineData("--due", "10")]
    [InlineData("--due", "2026-02-30", "10")]
    [InlineData("--due", "2026-03-02", "0")]
    [InlineData("--due", "2026-03-02", "-1")]
    [InlineData("--due", "2026-03-02", "1.5")]
    [InlineData("--due", "2026-03-02", "abc")]
    [InlineData("--due", "2026-03-02", "99999999999")]
    [InlineData("--due", "2026-03-02", "10", "11")]
    [InlineData("--due", "2026-03-02", "10", "--bridges", "--bridges")]
    [InlineData("--due", "2026-03-02", "10", "--weekday")]
    [InlineData("--weekday", "--due", "2026-03-02", "10")]
    [InlineData("--due", "2026-03-02", "10", "--holidays")]
    [InlineData("--holidays", "2026", "--due")]
    [InlineData("--due", "2026-03-02", "10", "--help")]
    [InlineData("--help", "--due", "2026-03-02", "10")]
    public void Invalid_use_of_the_due_option_prints_the_usage(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Usage:", error);
    }

    [Fact]
    public void Due_reports_a_date_after_the_last_possible_one()
    {
        var (exitCode, output, error) = Run("--due", "9999-12-31", "1");

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.Equal(["The due date is after 9999-12-31."], Lines(error));
    }

    [Fact]
    public void Usage_mentions_the_due_option()
    {
        var (_, output, _) = Run("--help");

        Assert.Contains("--due <date> <days>", output);
    }

    [Theory]
    [InlineData("0", "--territory", "martinique", "2026-05-22", "2026-05-22")]
    [InlineData("0", "2026-05-22", "--territory", "martinique", "2026-05-22")]
    [InlineData("0", "2026-05-22", "2026-05-22", "--territory", "martinique")]
    [InlineData("0", "2027-05-28", "--bridges", "--territory", "guadeloupe", "2027-05-28")]
    [InlineData("1", "2027-05-28", "2027-05-28", "--bridges")]
    [InlineData("2026-05-26", "--due", "2026-05-21", "1", "--territory", "martinique")]
    [InlineData("2026-05-26", "--territory", "martinique", "--due", "2026-05-21", "1")]
    [InlineData("2026-05-26", "--due", "--territory", "martinique", "2026-05-21", "--bridges", "1")]
    public void Territory_option_applies_its_holidays_wherever_it_is(string expected, params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(0, exitCode);
        Assert.Equal([expected], Lines(output));
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("--holidays", "2026", "--territory", "alsace-moselle-vendredi-saint", "--weekday")]
    [InlineData("--territory", "alsace-moselle-vendredi-saint", "--weekday", "--holidays", "2026")]
    [InlineData("--holidays", "--territory", "alsace-moselle-vendredi-saint", "2026", "--weekday")]
    public void Territory_option_applies_to_the_holiday_list(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        var lines = Lines(output);
        Assert.Equal(0, exitCode);
        Assert.Equal(13, lines.Length);
        Assert.Contains("2026-04-03 vendredi", lines);
        Assert.Contains("2026-12-26 samedi", lines);
        Assert.Empty(error);
    }

    [Fact]
    public void Every_territory_is_accepted_and_named_in_the_help()
    {
        var (_, help, _) = Run("--help");

        Assert.All(Territory.All, territory =>
        {
            var (exitCode, _, error) = Run("--holidays", "2026", "--territory", territory.Name);

            Assert.Equal(0, exitCode);
            Assert.Empty(error);
            Assert.Contains(territory.Name, help);
        });
    }

    [Theory]
    [InlineData("2026-05-22", "2026-05-22", "--territory")]
    [InlineData("2026-05-22", "2026-05-22", "--territory", "corse")]
    [InlineData("2026-05-22", "2026-05-22", "--territory", "Martinique")]
    [InlineData("2026-05-22", "2026-05-22", "--territory", "martinique", "--territory", "martinique")]
    [InlineData("2026-05-22", "2026-05-22", "--territory", "--bridges", "martinique")]
    [InlineData("--help", "--territory", "martinique")]
    public void Invalid_use_of_the_territory_option_prints_the_usage(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(2, exitCode);
        Assert.Empty(output);
        Assert.StartsWith("Usage:", error);
    }

    private static (int ExitCode, string Output, string Error) Run(params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exitCode = CommandLine.Run(args, output, error);
        return (exitCode, output.ToString(), error.ToString());
    }

    private static string[] Lines(string text) =>
        text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
}
