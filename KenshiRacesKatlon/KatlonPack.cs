using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesKatlon;

/// <summary>
/// The Katlon pack's entry (docs/kenshi-races.md "Packages"): adds the Kat-Lon, a skeletal robot with a broad swept-back helmet head, as a subrace of
/// the game's Skeleton in the data phase (<see cref="RacePack.Add"/> with <see cref="Races.KatlonRaces"/>), from the loaded game's own records, so
/// the shipped KenshiRacesKatlon.mod is empty.
/// </summary>
public sealed class KatlonPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.katlon";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.KatlonRaces);

    public void Initialize(ModContext c)
    {
    }
}
