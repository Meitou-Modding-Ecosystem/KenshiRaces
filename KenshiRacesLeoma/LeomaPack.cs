using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesLeoma;

/// <summary>
/// The Leoma pack's entry (docs/kenshi-races.md "Packages"): adds the Leoma, lion people (male and female) in the data phase (<see
/// cref="RacePack.Add"/> with <see cref="Races.LeomaRaces"/>), from the loaded game's own records, so the shipped KenshiRacesLeoma.mod is empty.
/// </summary>
public sealed class LeomaPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.leoma";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.LeomaRaces);

    public void Initialize(ModContext c)
    {
    }
}
