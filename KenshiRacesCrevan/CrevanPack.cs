using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesCrevan;

/// <summary>
/// The Crevan pack's entry (docs/kenshi-races.md "Packages"): adds the Crevan, crow people (male and female) in the data phase (<see
/// cref="RacePack.Add"/> with <see cref="Races.CrevanRaces"/>), from the loaded game's own records, so the shipped KenshiRacesCrevan.mod is empty.
/// </summary>
public sealed class CrevanPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.crevan";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.CrevanRaces);

    public void Initialize(ModContext c)
    {
    }
}
