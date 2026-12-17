using GutenStructure.Localisation;
using Meitou.Data;
using Meitou.Data.Characters;
using Meitou.Data.Fcs;
using Meitou.Modding;

namespace KenshiRaces;

/// <summary>
/// The colours of parts of a body (docs/kenshi-races.md "Colours", <see cref="RaceColour"/>), e.g. a bunny's ear fur: a colour row on the
/// character editor's HAIR tab for each of the shown character's body (engine docs/modding.md "Character editor rows"), its value kept on the look
/// record, laid over the part's disk of the body texture (engine "Look extras": a <see cref="LookTint"/>). Kenshi Races registers them for
/// every loaded subrace of its catalogue from its own <c>Initialize</c>, so the values sit under its id.
/// </summary>
internal static class RaceColours
{
    /// <summary>
    /// Registers the editor rows and the tints for those of <paramref name="subraces"/> whose bodies have colours and whose RACE is loaded;
    /// nothing when none has.
    /// </summary>
    public static void Add(ModContext c, IEnumerable<Subrace> subraces)
    {
        var table = subraces
            .Where(s => (s.Male?.Colours.Count ?? 0) + (s.Female?.Colours.Count ?? 0) > 0 && c.Data.Find(s.RaceId) is not null)
            .ToDictionary(s => s.RaceId, StringComparer.Ordinal);
        if (table.Count == 0) return;

        string mod = c.Id;
        c.AddEditorRows(context => Rows(ColoursOf(table, context.Race, context.Female)));
        c.AddLookExtras(context => Extras(ColoursOf(table, context.Race, context.Female), key => ModLooks.Rgb(context.Look, mod, key)));
    }

    /// <summary>
    /// The colours of a race's body of a sex, none for a race not in <paramref name="table"/>.
    /// </summary>
    static IReadOnlyList<RaceColour> ColoursOf(Dictionary<string, Subrace> table, GameRecord race, bool female) =>
        table.TryGetValue(race.StringId, out var subrace) ? subrace.Body(female).Colours : [];

    /// <summary>
    /// A colour row on the HAIR tab for each colour, below the hair colour, where the FACE tab's face sliders would push it out of view.
    /// </summary>
    internal static IEnumerable<LookRow> Rows(IReadOnlyList<RaceColour> colours) =>
        colours.Select(p => LookRow.Colour(EditorTab.Hair, p.Key, ModText.Get(p.Caption), p.Default.X, p.Default.Y, p.Default.Z));

    /// <summary>
    /// A tint over each part whose colour <paramref name="rgb"/> answers (red, green and blue 0..1; null: not set, left as modelled); null when
    /// none is set.
    /// </summary>
    internal static LookExtras? Extras(IReadOnlyList<RaceColour> colours, Func<string, System.Numerics.Vector3?> rgb)
    {
        var tints = colours
            .Select(p => rgb(p.Key) is { } colour ? new LookTint(LookArea.Body, p.Centre, p.Radius, colour) : null)
            .OfType<LookTint>()
            .ToList();
        return tints.Count == 0 ? null : new LookExtras { Tints = tints };
    }
}
