using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesInkol;

/// <summary>
/// The Inkol pack's entry (docs/kenshi-races.md "Packages"): adds the Inkol, squid people, in the data phase (<see cref="RacePack.Add"/> with
/// <see cref="Races.InkolRaces"/>), from the loaded game's own records, so the shipped KenshiRacesInkol.mod is empty.
/// </summary>
public sealed class InkolPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.inkol";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.InkolRaces);

    public void Initialize(ModContext c)
    {
    }
}
