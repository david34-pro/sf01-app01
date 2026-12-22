namespace WorkingDays.Core;

/// <summary>A French territory and the legal holidays it adds to the common ones.</summary>
public sealed class Territory
{
    private readonly Func<int, DateOnly>[] _localHolidays;

    private Territory(string name, params Func<int, DateOnly>[] localHolidays)
    {
        Name = name;
        _localHolidays = localHolidays;
    }

    public static Territory MetropolitanFrance { get; } = new("metropole");

    public static Territory AlsaceMoselle { get; } = new("alsace-moselle", StStephensDay);

    /// <summary>For the municipalities of Alsace-Moselle where Good Friday is a holiday too.</summary>
    public static Territory AlsaceMoselleGoodFriday { get; } =
        new("alsace-moselle-vendredi-saint", GoodFriday, StStephensDay);

    // The local holidays of the overseas territories below commemorate the abolition of slavery.
    public static Territory Guadeloupe { get; } = new("guadeloupe", year => new(year, 5, 27));

    public static Territory Martinique { get; } = new("martinique", year => new(year, 5, 22));

    public static Territory FrenchGuiana { get; } = new("guyane", year => new(year, 6, 10));

    public static Territory Reunion { get; } = new("la-reunion", year => new(year, 12, 20));

    public static Territory Mayotte { get; } = new("mayotte", year => new(year, 4, 27));

    /// <summary>Every known territory.</summary>
    // Declared after the territories: static initializers run in textual order.
    public static IReadOnlyList<Territory> All { get; } =
    [
        MetropolitanFrance, AlsaceMoselle, AlsaceMoselleGoodFriday,
        Guadeloupe, Martinique, FrenchGuiana, Reunion, Mayotte,
    ];

    /// <summary>Name that identifies the territory, as typed by users.</summary>
    public string Name { get; }

    internal IEnumerable<DateOnly> LocalHolidays(int year) => _localHolidays.Select(holiday => holiday(year));

    private static DateOnly GoodFriday(int year) => FrenchHolidays.EasterSunday(year).AddDays(-2);

    private static DateOnly StStephensDay(int year) => new(year, 12, 26);
}
