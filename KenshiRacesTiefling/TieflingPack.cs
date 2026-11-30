using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesTiefling;

/// <summary>
/// The Tiefling pack's entry (docs/kenshi-races.md "Packages"): adds the Tiefling (male and female, with human faces) in the data phase (<see
/// cref="RacePack.Add"/> with <see cref="Races.TieflingRaces"/>), from the loaded game's own records, so the shipped KenshiRacesTiefling.mod is
/// empty.
/// </summary>
public sealed class TieflingPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.tiefling";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.TieflingRaces);

    public void Initialize(ModContext c)
    {
    }
}
