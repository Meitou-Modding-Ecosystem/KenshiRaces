using KenshiRaces;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Modding;
using Meitou.Simulation;

namespace KenshiRacesCrabfolk;

/// <summary>
/// The Crabfolk pack's entry (docs/kenshi-races.md "Packages"): adds the Crabfolk: crabman, crab queen, spider crab and ghost crab in the data phase
/// (<see cref="RacePack.Add"/> with <see cref="Races.Crabfolk"/>), from the loaded game's own records, so the shipped KenshiRacesCrabfolk.mod is
/// empty; then offers the setting that lets them hold weapons (<see cref="CrabfolkSettings"/>, <see cref="RaceRules.LiftWeaponBan"/>) and, while
/// it is on, takes back their martial arts aptitude (<see cref="ClawTraining"/>).
/// </summary>
public sealed class CrabfolkPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.crabfolk";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.Crabfolk);

    public void Initialize(ModContext c)
    {
        var settings = new CrabfolkSettings();
        c.AddSettings(settings);
        var races = Races.Crabfolk.Subraces.Select(s => s.RaceId).ToHashSet(StringComparer.Ordinal);
        RaceRules.LiftWeaponBan(races, () => settings.HoldWeapons);
        if (Races.CrabfolkTraits.Good.Contains(StatsEnumerated.MartialArts))
            c.AddSystem("claw training", _ => new ClawTraining(settings, races), SystemAnchor.End);
    }
}
