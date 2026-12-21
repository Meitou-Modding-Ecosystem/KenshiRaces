using Meitou.Data;
using Meitou.Simulation;

namespace KenshiRaces.Introductions;

/// <summary>
/// Husbandry's Beastmaster of Mourn as Kenshi Races sees him, by record id and platoon tag only (no assembly reference; Husbandry docs
/// "The Beastmaster of Mourn" and "Taking him for a walk").
/// </summary>
static class HusbandryLink
{
    /// <summary>
    /// His CHARACTER: in the data while Husbandry is loaded.
    /// </summary>
    public const string Character = "3-Husbandry.mod";

    /// <summary>
    /// His platoon's tag (<see cref="Meitou.Simulation.Factions.Platoon.ModTag"/>).
    /// </summary>
    public const string Tag = "husbandry.beastmaster";

    /// <summary>
    /// The tag that keeps Husbandry from walking him back to the bar, set in his platoon's <c>ModTags</c> under this mod's id.
    /// </summary>
    public const string AwayTag = "husbandry.away";

    /// <summary>
    /// Whether Husbandry is loaded: his record is in the data.
    /// </summary>
    public static bool Loaded(GameDatabase db) => db.Find(Character) is not null;

    /// <summary>
    /// His platoon; null when it is not in the world.
    /// </summary>
    public static Meitou.Simulation.Factions.Platoon? Platoon(World world) => world.Platoons.All.FirstOrDefault(p => p.ModTag == Tag);

    /// <summary>
    /// Him while loaded and alive; null otherwise.
    /// </summary>
    public static int? Find(World world)
    {
        if (Platoon(world) is not { SquadId: >= 0 } platoon || world.Squads.Find(platoon.SquadId) is not { } squad) return null;

        return Placing.Member(world, squad);
    }
}
