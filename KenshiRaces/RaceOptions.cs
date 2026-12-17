using GutenStructure.Localisation;
using Meitou.Data;
using Meitou.Data.Characters;
using Meitou.Data.Fcs;
using Meitou.Modding;

namespace KenshiRaces;

/// <summary>
/// The choices of parts on a body (docs/kenshi-races.md "Options", <see cref="RaceOption"/>), e.g. a tiefling's horns: a list on the character
/// editor's HAIR tab for each option of the shown character's body (engine docs/modding.md "Character editor rows"), its choice kept on the look
/// record, shown by the body's poses (engine "Look extras": every part not chosen folded away), and rolled for each generated character. A race
/// pack calls <see cref="Add"/> from its <c>Initialize</c>.
/// </summary>
public static class RaceOptions
{
    /// <summary>
    /// Registers the editor rows, the poses and the rolls for those of <paramref name="subraces"/> whose bodies have options and whose RACE is
    /// loaded; nothing when none has.
    /// </summary>
    public static void Add(ModContext c, IEnumerable<Subrace> subraces)
    {
        var table = subraces
            .Where(s => (s.Male?.Options.Count ?? 0) + (s.Female?.Options.Count ?? 0) > 0 && c.Data.Find(s.RaceId) is not null)
            .ToDictionary(s => s.RaceId, StringComparer.Ordinal);
        if (table.Count == 0) return;

        string mod = c.Id;
        c.AddEditorRows(context => Rows(table, context.Race, context.Female));
        c.AddLookExtras(context => Extras(table, mod, context.Look, context.Race, context.Female));
        c.AddLookRoll(Roll(table));
    }

    /// <summary>
    /// The options of a race's body of a sex, none for a race not in <paramref name="table"/>.
    /// </summary>
    static IReadOnlyList<RaceOption> OptionsOf(Dictionary<string, Subrace> table, GameRecord race, bool female) =>
        table.TryGetValue(race.StringId, out var subrace) ? subrace.Body(female).Options : [];

    /// <summary>
    /// A list on the HAIR tab for each option of the body: its five rows leave it in view, where the FACE tab's face sliders push it below the fold.
    /// </summary>
    internal static IEnumerable<LookRow> Rows(Dictionary<string, Subrace> table, GameRecord race, bool female) =>
        OptionsOf(table, race, female)
            .Select(o => LookRow.Choice(EditorTab.Hair, o.Key, ModText.Get(o.Caption), [.. o.Choices.Select(ModText.Get)], o.Default));

    /// <summary>
    /// The pose weights that show each option's choice on the look (its default without one); null for a body without options.
    /// </summary>
    internal static LookExtras? Extras(IReadOnlyList<RaceOption> options, Func<RaceOption, int> chosen)
    {
        if (options.Count == 0) return null;

        var weights = options
            .SelectMany(o => o.Weights(Math.Clamp(chosen(o), 0, o.Choices.Count - 1)))
            .ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
        return new LookExtras { PoseWeights = weights };
    }

    /// <summary>
    /// <see cref="Extras(IReadOnlyList{RaceOption}, Func{RaceOption, int})"/> for a look of a race of the table.
    /// </summary>
    static LookExtras? Extras(Dictionary<string, Subrace> table, string mod, FcsRecord look, GameRecord race, bool female) =>
        Extras(OptionsOf(table, race, female), o => ModLooks.Int(look, mod, o.Key, o.Default));

    /// <summary>
    /// The roll: a generated character (not a unique one's own body file) and the editor's RANDOMISE of the HAIR tab or of all take one of the
    /// parts at random for each option (never none).
    /// </summary>
    static LookRoll Roll(Dictionary<string, Subrace> table) => context =>
    {
        if (context.FromBodyFile) return;
        if (context.InEditor && context.Tab is { } tab && tab != EditorTab.Hair) return;

        foreach (var option in OptionsOf(table, context.Race, context.Female))
            context.Set(option.Key, context.Random.Int(1, option.Choices.Count - 1));
    };
}
