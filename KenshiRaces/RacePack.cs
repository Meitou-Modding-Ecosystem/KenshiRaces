using KenshiRaces.Introductions;
using Meitou.Modding;

namespace KenshiRaces;

/// <summary>
/// What a race pack adds in its data phase (docs/kenshi-races.md "Packages"): one entry of <see cref="Races.Packs"/>, its subraces and characters
/// (<see cref="RaceRecords.AddGroup"/>), the fists its traits name (<see cref="RaceFists"/>), and the squads Marlo's friends of that race arrive
/// in, and its subraces to the Holy Nation's kill on sight (<see cref="HolyNationHatred"/>). Each pack is a mod of its own (e.g.
/// <c>KenshiRacesLeoma</c>) depending on Kenshi Races, so a player installs only the races they want.
/// </summary>
public static class RacePack
{
    /// <summary>
    /// Adds <paramref name="group"/>'s records: its fists, its subraces and RACE_GROUP, one arrival squad per character, and the
    /// Holy Nation's hatred of its subraces.
    /// </summary>
    public static void Add(ModDataContext c, RaceGroup group)
    {
        if (group.Subraces.Any(s => s.Traits?.Fists == Races.CrabFists)) RaceFists.Add(c);
        RaceRecords.AddGroup(c, group);
        foreach (var squad in IntroducerData.ArrivalSquads(c.Data, group)) c.Apply(squad);
        HolyNationHatred.Add(c, group.Subraces);
    }
}
