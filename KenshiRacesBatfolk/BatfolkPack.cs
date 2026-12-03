using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesBatfolk;

/// <summary>
/// The Batfolk pack's entry (docs/kenshi-races.md "Packages"): adds the Batfolk, bat people (male and female, with human faces) in the data phase
/// (<see cref="RacePack.Add"/> with <see cref="Races.BatfolkRaces"/>), from the loaded game's own records, so the shipped KenshiRacesBatfolk.mod is
/// empty.
/// </summary>
public sealed class BatfolkPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.batfolk";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.BatfolkRaces);

    public void Initialize(ModContext c)
    {
    }
}
