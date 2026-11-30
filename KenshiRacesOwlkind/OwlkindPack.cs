using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesOwlkind;

/// <summary>
/// The Owlkind pack's entry (docs/kenshi-races.md "Packages"): adds the Owlkind, owl people (male and female) in the data phase (<see
/// cref="RacePack.Add"/> with <see cref="Races.OwlkindRaces"/>), from the loaded game's own records, so the shipped KenshiRacesOwlkind.mod is empty.
/// </summary>
public sealed class OwlkindPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.owlkind";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.OwlkindRaces);

    public void Initialize(ModContext c)
    {
    }
}
