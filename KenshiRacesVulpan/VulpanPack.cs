using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesVulpan;

/// <summary>
/// The Vulpan pack's entry (docs/kenshi-races.md "Packages"): adds the Vulpan, barefoot fox people with their own heads and tails, in the data
/// phase (<see cref="RacePack.Add"/> with <see cref="Races.VulpanRaces"/>), from the loaded game's own records, so the shipped
/// KenshiRacesVulpan.mod is empty.
/// </summary>
public sealed class VulpanPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.vulpan";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.VulpanRaces);

    public void Initialize(ModContext c)
    {
    }
}
