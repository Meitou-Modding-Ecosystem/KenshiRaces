using GutenStructure.Localisation;

namespace KenshiRaces.LoadCheck;

/// <summary>
/// The warning texts of the load check (docs/kenshi-races.md "Load check"): which mod each missing record needs, and the characters it affects.
/// </summary>
static class WarningText
{
    /// <summary>
    /// The most character names one mod's line lists.
    /// </summary>
    public const int MostNames = 6;

    /// <summary>
    /// The warning's title.
    /// </summary>
    public static readonly string Title = ModText.Mark("Kenshi Races: characters are missing their race");

    /// <summary>
    /// The warning when Kenshi Races loads without any race pack.
    /// </summary>
    public static readonly string NoPacks = ModText.Mark(
        "Kenshi Races is enabled without any race pack. Enable the packs you use (KenshiRacesLeoma, KenshiRacesCrevan...) below Kenshi Races, "
        + "or saved characters of those races load as Exiles.");

    /// <summary>
    /// The opening line of a save's warning.
    /// </summary>
    public static readonly string Opening =
        ModText.Mark("This save has characters made from records that aren't loaded, so the game made them as Exiles or left them out:");

    /// <summary>
    /// The closing line of a save's warning when a race pack has some of the missing records.
    /// </summary>
    public static readonly string Closing =
        ModText.Mark("Don't save: a save now keeps them that way. Quit, enable these mods (Kenshi Races, then its packs) and load again.");

    /// <summary>
    /// The closing line of a save's warning when only other mods have the missing records, so no Kenshi Races pack is to blame.
    /// </summary>
    public static readonly string ClosingOtherMods =
        ModText.Mark("None of these come from Kenshi Races. Don't save: a save now keeps them that way. Quit, enable these mods and load again.");

    /// <summary>
    /// The warning's lines for a save's missing records: the opening line, one line per mod that has them, the closing line.
    /// </summary>
    public static IReadOnlyList<string> ForSave(IReadOnlyList<MissingRecord> missing)
    {
        var byMod = missing
            .GroupBy(m => ModOf(m.Id))
            .OrderBy(g => g.Key, StringComparer.Ordinal);
        var lines = new List<string> { ModText.Get(Opening) };
        foreach (var mod in byMod) lines.Add(ModLine(mod.Key, mod.SelectMany(m => m.Characters).Distinct().Order(StringComparer.Ordinal).ToList()));

        bool anyPack = missing.Any(m => PackOf(m.Id) is not null);
        lines.Add(ModText.Get(anyPack ? Closing : ClosingOtherMods));
        return lines;
    }

    /// <summary>
    /// The mod a record comes from: a Kenshi Races record its pack's folder, any other the data file its id names.
    /// </summary>
    public static string ModOf(string id)
    {
        if (PackOf(id) is { } folder) return folder;

        int dash = id.IndexOf('-', StringComparison.Ordinal);
        return dash >= 0 && dash < id.Length - 1 ? id[(dash + 1)..] : id;
    }

    /// <summary>
    /// The folder of the race pack whose subrace is the RACE or one of whose CHARACTERs is <paramref name="id"/>; null for any other record.
    /// </summary>
    static string? PackOf(string id)
    {
        var subrace = Races.All.FirstOrDefault(s => s.RaceId == id || s.Characters.Any(c => c.Id == id));
        return (subrace?.Male ?? subrace?.Female)?.Folder;
    }

    /// <summary>
    /// One mod's line: its name and the first <see cref="MostNames"/> characters, with how many more.
    /// </summary>
    static string ModLine(string mod, IReadOnlyList<string> names)
    {
        string shown = string.Join(", ", names.Take(MostNames));
        return names.Count > MostNames ? ModText.Format("- {1}: {2} and {3} more", mod, shown, names.Count - MostNames) : $"- {mod}: {shown}";
    }
}
