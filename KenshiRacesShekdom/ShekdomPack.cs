using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesShekdom;

/// <summary>
/// The Shekdom pack's entry (docs/kenshi-races.md "Packages"): adds the Shekdom, red, bone-plated Shek with antlers and a tail, as a subrace of
/// the game's Shek in the data phase (<see cref="RacePack.Add"/> with <see cref="Races.ShekRaces"/>), from the loaded game's own records, so the
/// shipped KenshiRacesShekdom.mod is empty.
/// </summary>
public sealed class ShekdomPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.shekdom";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.ShekRaces);

    public void Initialize(ModContext c)
    {
    }
}
