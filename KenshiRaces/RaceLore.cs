namespace KenshiRaces;

/// <summary>
/// The race descriptions the character editor shows (a RACE's <c>description</c>, docs/kenshi-races.md "Lore") in place of the model race's
/// (<see cref="RaceRecords.FillRace"/> copies the Greenlander's); a subrace without one keeps its model's.
/// </summary>
static class RaceLore
{
    /// <summary>
    /// The RACE field the editor's Race Description panel shows.
    /// </summary>
    public const string Field = "description";

    /// <summary>
    /// The Crevan's Shadow Creed.
    /// </summary>
    public const string Crevan =
        "The Crevan keep the Shadow Creed, and few outsiders have heard more than its name. They live in small, closed flocks that say little to " +
        "strangers and less to anyone else, and they never stay long in one town.\n\n" +
        "What draws them is old knowledge. Ancient science books, engineering research, relics of the First Empire and stranger things besides, " +
        "bought or bartered when they must and stolen when they can. Nothing they take stays with them for long. Each prize is wrapped, hidden " +
        "and carried to the coast, and from there it crosses the ocean to the Nest, a place no Crevan will describe and no outsider has ever seen.\n\n" +
        "The Holy Nation calls them thieves and heretics. The Tech Hunters call them rivals. The Crevan say nothing, and remember everything.";

    /// <summary>
    /// The midnight Crevan's turn on the Shadow Creed: the keepers of the Nest, who study the hoard rather than add to it.
    /// </summary>
    public const string MidnightCrevan =
        "The midnight Crevan keep the Shadow Creed as their black feathered kin do, but they keep it at home. Few of them ever leave the Nest. " +
        "They live among the hoard, in halls stacked with ancient science books, engineering research and relics of the First Empire, and " +
        "they spend their lives taking it apart and putting it back together.\n\n" +
        "Their kin call them hoarders and lazy. The midnight Crevan call themselves the keepers. A thing stolen is only worth something once " +
        "someone understands it, and they would rather spend a year over one cracked machine than an hour on the road looking for another.\n\n" +
        "The few who do cross the ocean come with tools, not lockpicks. They will mend your gear, price your relics to the cat and ask a great " +
        "many questions about where you found them.";

    /// <summary>
    /// The Scavmen: rat folk who scavenge the coasts of Shun and hide from the spiders in the ruins.
    /// </summary>
    public const string Scavmen =
        "The Scavmen are small, quick rat folk from the coasts of Shun. Nobody knows where they came from, and they don't much care to say. " +
        "They live in the old ruins along the shore, in cellars and broken towers the skin spiders can't fit into, and they come out at low " +
        "tide to pick over whatever the sea and the First Empire left behind.\n\n" +
        "A Scavman would rather run than fight, and he is right to. They are weak in the arm and soft in the hide, and a spider eats them whole. " +
        "So they learned to be clever instead. They mend what they find, patch each other up after a bad night, and keep a loaded crossbow " +
        "by the door. A ruin held by Scavmen bristles with turrets built from salvage, and they hit what they aim at.\n\n" +
        "Traders on the coast call them vermin until something breaks. Then they go looking for a Scavman.";

    /// <summary>
    /// The description of a subrace, null to keep its model race's.
    /// </summary>
    public static string? Of(Subrace subrace) => subrace.RaceId switch
    {
        Races.CrevanRace => Crevan,
        Races.MidnightCrevanRace => MidnightCrevan,
        Races.ScavmenRace => Scavmen,
        _ => null,
    };
}
