using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesLeviathan;

/// <summary>
/// The Leviathan pack's entry (docs/kenshi-races.md "Packages"): adds the Leviathan, shark-headed people with their own heads and dorsal fins, in
/// the data phase (<see cref="RacePack.Add"/> with <see cref="Races.LeviathanRaces"/>), from the loaded game's own records, so the shipped
/// KenshiRacesLeviathan.mod is empty.
/// </summary>
public sealed class LeviathanPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.leviathan";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.LeviathanRaces);

    public void Initialize(ModContext c)
    {
    }
}
