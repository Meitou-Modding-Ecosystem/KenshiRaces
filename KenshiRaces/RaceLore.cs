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
    /// The Crevan's Shadow Creed, shared by every Crevan subrace.
    /// </summary>
    public const string Crevan =
        "The Crevan keep the Shadow Creed, and few outsiders have heard more than its name. They live in small, closed flocks that say little to " +
        "strangers and less to anyone else, and they never stay long in one town.\n\n" +
        "What draws them is old knowledge. Ancient science books, engineering research, relics of the First Empire and stranger things besides, " +
        "bought or bartered when they must and stolen when they can. Nothing they take stays with them for long. Each prize is wrapped, hidden " +
        "and carried to the coast, and from there it crosses the ocean to the Nest, a place no Crevan will describe and no outsider has ever seen.\n\n" +
        "The Holy Nation calls them thieves and heretics. The Tech Hunters call them rivals. The Crevan say nothing, and remember everything.";

    /// <summary>
    /// The description of a subrace, null to keep its model race's.
    /// </summary>
    public static string? Of(Subrace subrace) => subrace.RaceId switch
    {
        Races.CrevanRace or Races.MidnightCrevanRace => Crevan,
        _ => null,
    };
}
