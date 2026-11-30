using KenshiRaces;
using Meitou.Modding;

namespace KenshiRacesBeepbot;

/// <summary>
/// The Beepbot pack's entry (docs/kenshi-races.md "Packages"): adds the beepbot, a scrap-built skeletal robot in a rag skirt, as a subrace of the
/// game's Skeleton in the data phase (<see cref="RacePack.Add"/> with <see cref="Races.BeepbotRaces"/>), from the loaded game's own records, so the
/// shipped KenshiRacesBeepbot.mod is empty.
/// </summary>
public sealed class BeepbotPack : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races.beepbot";

    public void EditData(ModDataContext c) => RacePack.Add(c, Races.BeepbotRaces);

    public void Initialize(ModContext c)
    {
    }
}
