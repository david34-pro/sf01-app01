using System.Globalization;
using WorkingDays.Core;

namespace WorkingDays.Cli;

public static class CommandLine
{
    private const string HolidaysOption = "--holidays";
    private const string BridgesOption = "--bridges";
    private const string WeekdayOption = "--weekday";
    private const string HelpOption = "--help";
    private const string DueOption = "--due";
    private const string TerritoryOption = "--territory";

    /// <summary>Runs the command line and returns the process exit code.</summary>
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        // Checked on the original arguments: help is only valid on its own.
        if (args is [HelpOption])
        {
            WriteUsage(output);
            return 0;
        }

        // Only one occurrence is removed: a repeated option stays and makes the arguments invalid.
        var arguments = args.ToList();

        // Extracted before the flags, so that a flag between the option and its name is not skipped over.
        Territory? territory = null;
        var territoryIndex = arguments.IndexOf(TerritoryOption);
        if (territoryIndex >= 0)
        {
            var name = arguments.ElementAtOrDefault(territoryIndex + 1);
            territory = Territory.All.FirstOrDefault(known => known.Name == name);
            if (territory is null)
            {
                return PrintUsage(error);
            }

            arguments.RemoveRange(territoryIndex, 2);
        }

        var excludeBridges = arguments.Remove(BridgesOption);
        var showWeekday = arguments.Remove(WeekdayOption);

        if (arguments.Count > 0 && arguments[0] == HolidaysOption)
        {
            return excludeBridges ? PrintUsage(error) : ListHolidays(arguments, showWeekday, territory, output, error);
        }

        if (arguments.Count > 0 && arguments[0] == DueOption)
        {
            return showWeekday ? PrintUsage(error) : PrintDueDate(arguments, excludeBridges, territory, output, error);
        }

        if (showWeekday
            || arguments.Count != 2
            || !TryParseDate(arguments[0], out var start)
            || !TryParseDate(arguments[1], out var end))
        {
            return PrintUsage(error);
        }

        if (end < start)
        {
            error.WriteLine("The end date must not be before the start date.");
            return 2;
        }

        output.WriteLine(WorkingDayCalculator.Count(start, end, excludeBridges, territory));
        return 0;
    }

    private static int ListHolidays(
        List<string> arguments, bool showWeekday, Territory? territory, TextWriter output, TextWriter error)
    {
        if (arguments.Count != 2 || !TryParseYear(arguments[1], out var year))
        {
            return PrintUsage(error);
        }

        foreach (var holiday in FrenchHolidays.ForYear(year, territory).Order())
        {
            var line = holiday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (showWeekday)
            {
                // Looked up only here, so that the other commands never depend on the fr-FR culture data.
                line += " " + holiday.ToString("dddd", CultureInfo.GetCultureInfo("fr-FR"));
            }

            output.WriteLine(line);
        }

        return 0;
    }

    private static int PrintDueDate(
        List<string> arguments, bool excludeBridges, Territory? territory, TextWriter output, TextWriter error)
    {
        if (arguments.Count != 3
            || !TryParseDate(arguments[1], out var start)
            || !TryParseWorkingDays(arguments[2], out var workingDays))
        {
            return PrintUsage(error);
        }

        if (WorkingDayCalculator.DueDate(start, workingDays, excludeBridges, territory) is not { } dueDate)
        {
            error.WriteLine("The due date is after 9999-12-31.");
            return 2;
        }

        output.WriteLine(dueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        return 0;
    }

    private static int PrintUsage(TextWriter error)
    {
        WriteUsage(error);
        return 2;
    }

    private static void WriteUsage(TextWriter writer)
    {
        writer.WriteLine($"Usage: WorkingDays.Cli <start> <end> [{BridgesOption}] [{TerritoryOption} <name>]   (dates as yyyy-MM-dd, both included)");
        writer.WriteLine($"       WorkingDays.Cli {HolidaysOption} <year> [{WeekdayOption}] [{TerritoryOption} <name>]   (year from 1 to 9999)");
        writer.WriteLine($"       WorkingDays.Cli {DueOption} <date> <days> [{BridgesOption}] [{TerritoryOption} <name>]   (date not counted, days from 1)");
        writer.WriteLine(
            $"Territory names: {string.Join(", ", Territory.All.Select(known => known.Name))}"
            + $"   (default: {Territory.MetropolitanFrance.Name})");
    }

    private static bool TryParseDate(string text, out DateOnly date) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    private static bool TryParseWorkingDays(string text, out int workingDays) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out workingDays)
        && workingDays >= 1;

    private static bool TryParseYear(string text, out int year) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out year)
        && year >= DateOnly.MinValue.Year
        && year <= DateOnly.MaxValue.Year;
}
