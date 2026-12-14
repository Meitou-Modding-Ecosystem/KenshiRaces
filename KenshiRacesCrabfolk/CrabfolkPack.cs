using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesCrabfolk;

/// <summary>
/// The Crabfolk pack's entry (docs/kenshi-races.md "Packages"): adds the Crabfolk: crabman, crab queen, spider crab and ghost crab in the data phase
/// (<see cref="RacePack.Add"/> with <see cref="Races.Crabfolk"/>), from the loaded game's own records, so the shipped KenshiRacesCrabfolk.mod is
/// empty; then offers the setting that lets them hold weapons (<see cref="CrabfolkSettings"/>, <see cref="RaceRules.LiftWeaponBan"/>).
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
        RaceRules.LiftWeaponBan(Races.Crabfolk.Subraces.Select(s => s.RaceId), () => settings.HoldWeapons);
    }
}
