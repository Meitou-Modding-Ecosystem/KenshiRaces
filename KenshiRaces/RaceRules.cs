using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Combat;

namespace KenshiRaces;

/// <summary>
/// The race traits the game's RACE fields can't hold (docs/kenshi-races.md "Traits"), read back from the fields <see cref="RaceRecords.FillRace"/>
/// writes, for every loaded race (a dependent's too): gear a race may not wear or hold (engine docs/modding.md "Wear rules") and the share of a
/// blow's damage that reaches its body ("Hits before they land"). A race pack may lift a race's weapon ban while a setting allows it
/// (<see cref="LiftWeaponBan"/>).
/// </summary>
public static class RaceRules
{
    /// <summary>
    /// The FCS slots of head gear and footwear.
    /// </summary>
    const int HeadSlot = 3, BootsSlot = 9;

    /// <summary>
    /// Per RACE id, whether its weapon ban is lifted now (<see cref="LiftWeaponBan"/>); copied on write, so the wear rule reads it from any thread.
    /// </summary>
    static volatile Dictionary<string, Func<bool>> s_lifts = new(StringComparer.Ordinal);

    /// <summary>
    /// Lets the races of <paramref name="raceIds"/> hold weapons and crossbows whenever <paramref name="lifted"/> answers true, though their traits
    /// ban them (<see cref="RaceTraits.NoWeapons"/>), e.g. a pack's setting. Asked at each check, so a change applies to the next equip without a
    /// restart; a weapon already held stays. Call it from <c>Initialize</c>; <paramref name="lifted"/> must be quick and may run on any thread.
    /// </summary>
    public static void LiftWeaponBan(IEnumerable<string> raceIds, Func<bool> lifted)
    {
        var lifts = new Dictionary<string, Func<bool>>(s_lifts, StringComparer.Ordinal);
        foreach (var id in raceIds) lifts[id] = lifted;
        s_lifts = lifts;
    }

    /// <summary>
    /// Whether <paramref name="race"/>'s weapon ban is lifted now.
    /// </summary>
    internal static bool WeaponsLifted(string race) => s_lifts.TryGetValue(race, out var lifted) && lifted();

    /// <summary>
    /// Per RACE id, whether its head gear limit is lifted now (<see cref="LiftHatLimit"/>); copied on write.
    /// </summary>
    static volatile Dictionary<string, Func<bool>> s_hatLifts = new(StringComparer.Ordinal);

    /// <summary>
    /// Lets the races of <paramref name="raceIds"/> wear any head gear whenever <paramref name="lifted"/> answers true, though their traits limit it
    /// (<see cref="RaceTraits.HatsOnly"/>): while hats hide their head parts (<see cref="HatParts"/>). Asked at each check.
    /// </summary>
    internal static void LiftHatLimit(IEnumerable<string> raceIds, Func<bool> lifted)
    {
        var lifts = new Dictionary<string, Func<bool>>(s_hatLifts, StringComparer.Ordinal);
        foreach (var id in raceIds) lifts[id] = lifted;
        s_hatLifts = lifts;
    }

    /// <summary>
    /// Whether <paramref name="race"/>'s head gear limit is lifted now.
    /// </summary>
    internal static bool HatsLifted(string race) => s_hatLifts.TryGetValue(race, out var lifted) && lifted();

    /// <summary>
    /// Registers the wear rule and, when a race takes less damage, the hit filter.
    /// </summary>
    public static void Register(ModContext c)
    {
        var races = c.Records((int)FcsRecordType.Race).ToList();
        var weapons = Weapons(c);
        var hats = c.Records((int)FcsRecordType.Armour).Where(r => r.Ints.GetValueOrDefault("slot") == HeadSlot).Select(r => r.StringId)
            .ToHashSet(StringComparer.Ordinal);
        var refused = Refused(c, races, weapons);
        if (refused.Count > 0) c.AddWearRule((item, race, _) => Allows(refused, weapons, hats, item, race));

        var damage = races
            .Where(r => r.Floats.TryGetValue(RaceRecords.DamageTakenField, out float share) && share != 1)
            .ToDictionary(r => r.StringId, r => r.Floats[RaceRecords.DamageTakenField], StringComparer.Ordinal);
        if (damage.Count > 0) c.AddSystem("damage taken", _ => new DamageTaken(damage), SystemAnchor.End);
    }

    /// <summary>
    /// The wear rule: whether a wearer of <paramref name="race"/> may wear or hold <paramref name="item"/>. A refused weapon is allowed while the
    /// race's weapon ban is lifted, a refused hat while its head gear limit is.
    /// </summary>
    internal static bool Allows(Dictionary<string, HashSet<string>> refused, HashSet<string> weapons, HashSet<string> hats, string item, string race)
    {
        if (!refused.TryGetValue(race, out var items) || !items.Contains(item)) return true;
        if (hats.Contains(item)) return HatsLifted(race);

        return weapons.Contains(item) && WeaponsLifted(race);
    }

    /// <summary>
    /// The ids of every WEAPON and CROSSBOW.
    /// </summary>
    static HashSet<string> Weapons(ModContext c) =>
        c.Records((int)FcsRecordType.Weapon)
            .Concat(c.Records((int)FcsRecordType.Crossbow))
            .Select(r => r.StringId)
            .ToHashSet(StringComparer.Ordinal);

    /// <summary>
    /// Per race with gear limits, the item ids it may not wear or hold.
    /// </summary>
    static Dictionary<string, HashSet<string>> Refused(ModContext c, List<GameRecord> races, HashSet<string> weapons)
    {
        var armour = c.Records((int)FcsRecordType.Armour).ToList();
        var result = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var race in races)
        {
            var items = RefusedBy(race, armour, weapons);
            if (items.Count > 0) result[race.StringId] = items;
        }

        return result;
    }

    /// <summary>
    /// The items one race refuses: head gear not named by its hats-only list, footwear named in its no-footwear list, and every weapon and
    /// crossbow when it holds none.
    /// </summary>
    internal static HashSet<string> RefusedBy(GameRecord race, List<GameRecord> armour, IEnumerable<string> weapons)
    {
        var hatsOnly = Names(race, RaceRecords.HatsOnlyField);
        var noFootwear = Names(race, RaceRecords.NoFootwearField);
        var items = new HashSet<string>(StringComparer.Ordinal);

        foreach (var item in armour)
        {
            int slot = item.Ints.GetValueOrDefault("slot");
            bool hat = slot == HeadSlot && hatsOnly.Length > 0 && !hatsOnly.Any(n => item.Name.StartsWith(n, StringComparison.OrdinalIgnoreCase));
            bool shoe = slot == BootsSlot && noFootwear.Any(n => item.Name.Contains(n, StringComparison.OrdinalIgnoreCase));
            if (hat || shoe) items.Add(item.StringId);
        }

        if (race.Bools.GetValueOrDefault(RaceRecords.NoWeaponsField)) items.UnionWith(weapons);
        return items;
    }

    /// <summary>
    /// A '|'-separated name list field, empty when absent.
    /// </summary>
    static string[] Names(GameRecord race, string field) =>
        race.Strings.GetValueOrDefault(field, "").Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

/// <summary>
/// Scales each blow that lands on a character of a listed race (melee, bolt or execution, before armour and toughness) by that race's share.
/// </summary>
sealed class DamageTaken(Dictionary<string, float> shares) : ICombatHitFilter
{
    public void HitLanding(World world, ref PendingHit hit)
    {
        if (!world.Characters.TryResolveNext(hit.Victim, out int slot)) return;
        if (world.Characters.Cold(slot)?.Race?.StringId is not { } race || !shares.TryGetValue(race, out float share)) return;

        var p = hit.Packet;
        hit.Packet = p with { Cut = p.Cut * share, Blunt = p.Blunt * share, Pierce = p.Pierce * share, Stun = p.Stun * share };
    }
}
