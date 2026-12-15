using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesBunny;

/// <summary>
/// The Lagoviera pack's entry (docs/kenshi-races.md "Packages"): adds the bunny people, on a Greenlander's or a Scorchlander's body, in the data
/// phase (<see cref="RacePack.Add"/> with <see cref="Races.BunnyRaces"/>), from the loaded game's own records, so the shipped KenshiRacesBunny.mod
/// is empty. Kenshi Races offers their ears' colour in the editor.
/// </summary>
public sealed class BunnyPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.bunny";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.BunnyRaces);

    public void Initialize(ModContext c)
    {
    }
}
