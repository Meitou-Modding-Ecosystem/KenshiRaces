using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesWolfkin;

/// <summary>
/// The Wolfkin pack's entry (docs/kenshi-races.md "Packages"): adds the Wolfkin, wolf people (male and female, with human faces) in the data phase
/// (<see cref="RacePack.Add"/> with <see cref="Races.WolfkinRaces"/>), from the loaded game's own records, so the shipped KenshiRacesWolfkin.mod is
/// empty.
/// </summary>
public sealed class WolfkinPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.wolfkin";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.WolfkinRaces);

    public void Initialize(ModContext c)
    {
    }
}
