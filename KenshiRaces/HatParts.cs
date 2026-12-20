using Meitou.Data;
using Meitou.Data.Characters;
using Meitou.Data.Fcs;
using Meitou.Modding;

namespace KenshiRaces;

/// <summary>
/// Head parts under hats (docs/kenshi-races.md "Head parts under hats"): the ears and horns of the races' bodies are painted in the part map's
/// colour <see cref="Bit"/>, which no game item hides, and the data phase sets that bit in every hat's <c>hide parts</c>, so a worn hat hides
/// them. Records can't change after the data phase, so a race whose setting is off draws its body with the part map without them
/// (<see cref="RaceBody.BarePartMap"/>, a look extras <see cref="LookBody"/>), and a race whose setting is on may wear any head gear.
/// </summary>
internal static class HatParts
{
    /// <summary>
    /// The <c>hide parts</c> bit of the part map's teal (0x008080): read by the game but not among the editor's part-map colours, so no other
    /// race paints it. Yellow (0x10), used before, is an editor colour other races paint, which every hat then hid (issue 235).
    /// </summary>
    public const int Bit = 0x200;

    /// <summary>
    /// The FCS ARMOUR slot of head gear.
    /// </summary>
    const int HatSlot = 3;

    /// <summary>
    /// The data phase: sets <see cref="Bit"/> in the <c>hide parts</c> of every loaded hat that lacks it.
    /// </summary>
    public static void HideUnderHats(ModDataContext c)
    {
        foreach (var (id, hides) in HatEdits(c.Data)) c.Edit(id).Ints["hide parts"] = hides;
    }

    /// <summary>
    /// Each loaded hat lacking <see cref="Bit"/>, with its <c>hide parts</c> including it.
    /// </summary>
    internal static IEnumerable<(string Id, int HideParts)> HatEdits(GameDatabase data) =>
        data.OfType(FcsRecordType.Armour)
            .Where(r => IsHat(r) && (r.GetInt("hide parts") & Bit) == 0)
            .Select(r => (r.StringId, r.GetInt("hide parts") | Bit));

    /// <summary>
    /// Whether an ARMOUR is head gear.
    /// </summary>
    internal static bool IsHat(GameRecord armour) => armour.GetInt("slot", 5) == HatSlot;

    /// <summary>
    /// The races with head parts and the setting of each, by race group.
    /// </summary>
    internal static IEnumerable<(RaceGroup Group, Func<KenshiRacesSettings, bool> Hidden, Action<KenshiRacesSettings, bool> Loaded)> Switches()
    {
        yield return (Races.WolfkinRaces, s => s.HatsHideWolfkinEars, (s, on) => s.WolfkinLoaded = on);
        yield return (Races.BatfolkRaces, s => s.HatsHideBatfolkEars, (s, on) => s.BatfolkLoaded = on);
        yield return (Races.TieflingRaces, s => s.HatsHideTieflingHorns, (s, on) => s.TieflingLoaded = on);
        yield return (Races.BunnyRaces, s => s.HatsHideLagovieraEars, (s, on) => s.LagovieraLoaded = on);
    }

    /// <summary>
    /// Shows the setting of each loaded race (call before <c>AddSettings</c>).
    /// </summary>
    public static void ShowLoaded(ModContext c, KenshiRacesSettings settings)
    {
        foreach (var (group, _, loaded) in Switches()) loaded(settings, group.Subraces.Any(s => c.Data.Find(s.RaceId) is not null));
    }

    /// <summary>
    /// Registers the bare part map for races whose setting is off and lifts the head gear limit of races whose setting is on.
    /// </summary>
    public static void Register(ModContext c, KenshiRacesSettings settings)
    {
        var table = Table(settings, c.Data.Find);
        if (table.Count == 0) return;

        foreach (var (race, (_, hidden)) in table) RaceRules.LiftHatLimit([race], hidden);
        c.AddLookExtras(context => Extras(table, context));
    }

    /// <summary>
    /// Per loaded RACE id with head parts, its subrace and whether hats hide them now.
    /// </summary>
    internal static Dictionary<string, (Subrace Subrace, Func<bool> Hidden)> Table(KenshiRacesSettings settings, Func<string, GameRecord?> find)
    {
        var table = new Dictionary<string, (Subrace, Func<bool>)>(StringComparer.Ordinal);
        foreach (var (group, hidden, _) in Switches())
            foreach (var subrace in group.Subraces.Where(s => find(s.RaceId) is not null && HasHeadParts(s)))
                table[subrace.RaceId] = (subrace, () => hidden(settings));

        return table;
    }

    /// <summary>
    /// The race's body with the bare part map while its head parts show under hats; null while hats hide them, or for another race.
    /// </summary>
    internal static LookExtras? Extras(Dictionary<string, (Subrace Subrace, Func<bool> Hidden)> table, LookExtrasContext context)
    {
        if (!table.TryGetValue(context.Race.StringId, out var entry) || entry.Hidden()) return null;

        var body = entry.Subrace.Body(context.Female);
        return body.HeadParts ? new LookExtras { Body = Bare(context.Race, context.Female, body) } : null;
    }

    /// <summary>
    /// The race's own body files, with the part map without the head parts.
    /// </summary>
    internal static LookBody Bare(GameRecord race, bool female, RaceBody body)
    {
        string g = female ? "female" : "male";
        return new LookBody(Path(race, $"{g} mesh") ?? body.Mesh)
        {
            Texture = Path(race, $"body texture {g}"),
            Normal = Path(race, $"nm {g}"),
            Mask = Path(race, $"body mask {g}"),
            PartMap = body.BarePartMap,
        };
    }

    /// <summary>
    /// Whether a subrace's bodies have head parts.
    /// </summary>
    static bool HasHeadParts(Subrace s) => s.Male?.HeadParts == true || s.Female?.HeadParts == true;

    /// <summary>
    /// A path field of the race, null when empty.
    /// </summary>
    static string? Path(GameRecord race, string field) => race.GetPath(field) is { Length: > 0 } p ? p : null;
}
