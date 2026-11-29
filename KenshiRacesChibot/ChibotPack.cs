using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesChibot;

/// <summary>
/// The Chibot pack's entry (docs/kenshi-races.md "Packages"): adds the chibot, a slim skeletal robot with a woman's figure and looped braids, as a
/// subrace of the game's Skeleton in the data phase (<see cref="RacePack.Add"/> with <see cref="Races.ChibotRaces"/>), from the loaded game's own
/// records, so the shipped KenshiRacesChibot.mod is empty.
/// </summary>
public sealed class ChibotPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.chibot";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.ChibotRaces);

    public void Initialize(ModContext c)
    {
    }
}
