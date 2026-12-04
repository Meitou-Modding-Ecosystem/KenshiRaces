using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesCheropon;

/// <summary>
/// The Cheropon pack's entry (docs/kenshi-races.md "Packages"): adds the Cheropon, barefoot fox-bats with their own heads, folded wings and a
/// spaded tail, in the data phase (<see cref="RacePack.Add"/> with <see cref="Races.CheroponRaces"/>), from the loaded game's own records, so the
/// shipped KenshiRacesCheropon.mod is empty; then wags their tails (<see cref="RaceTails.Add"/>).
/// </summary>
public sealed class CheroponPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.cheropon";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.CheroponRaces);

    public void Initialize(ModContext c) => RaceTails.Add(c, Races.CheroponRaces.Subraces);
}
