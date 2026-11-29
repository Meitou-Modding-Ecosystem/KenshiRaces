using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesSkeletons;

/// <summary>
/// The Skeletons pack's entry (docs/kenshi-races.md "Packages"): adds the beepbot, the Kat-Lon and the chibot, skeletal robots joining the game's
/// Skeleton in the data phase (<see cref="RacePack.Add"/> with <see cref="Races.SkeletonRaces"/>), from the loaded game's own records, so the shipped
/// KenshiRacesSkeletons.mod is empty.
/// </summary>
public sealed class SkeletonsPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.skeletons";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.SkeletonRaces);

    public void Initialize(ModContext c)
    {
    }
}
