using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesCatlady;

/// <summary>
/// The Catlady pack's entry (docs/kenshi-races.md "Packages"): adds the cat lady, a skeletal robot with cat ears in a long rag dress, as a subrace of
/// the game's Skeleton in the data phase (<see cref="RacePack.Add"/> with <see cref="Races.CatladyRaces"/>), from the loaded game's own records, so
/// the shipped KenshiRacesCatlady.mod is empty.
/// </summary>
public sealed class CatladyPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.catlady";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.CatladyRaces);

    public void Initialize(ModContext c)
    {
    }
}
