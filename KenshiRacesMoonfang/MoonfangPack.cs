using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesMoonfang;

/// <summary>Adds the Moonfang and animates their tails.</summary>
public sealed class MoonfangPack : IMod, IModDataPhase
{
    /// <summary>The mod's manifest id.</summary>
    public const string Id = "kenshi.races.moonfang";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.MoonfangRaces);

    public void Initialize(ModContext c) => RaceTails.Add(c, Races.MoonfangRaces.Subraces);
}
