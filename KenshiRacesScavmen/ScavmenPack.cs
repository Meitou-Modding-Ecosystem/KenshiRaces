using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesScavmen;

/// <summary>
/// The Scavmen pack's entry (docs/kenshi-races.md "Packages"): adds the Scavmen, rat people with long bare tails, in the data phase
/// (<see cref="RacePack.Add"/> with <see cref="Races.ScavmenRaces"/>), from the loaded game's own records, so the shipped KenshiRacesScavmen.mod
/// is empty.
/// </summary>
public sealed class ScavmenPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.scavmen";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.ScavmenRaces);

    public void Initialize(ModContext c)
    {
    }
}
