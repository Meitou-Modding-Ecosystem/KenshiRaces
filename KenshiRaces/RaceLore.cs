using GutenStructure.Localisation;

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
    public static readonly string Crevan = ModText.Mark(
        "The Crevan keep the Shadow Creed, and few outsiders have heard more than its name. They live in small, closed flocks that say little to " +
        "strangers and less to anyone else, and they never stay long in one town.\n\n" +
        "What draws them is old knowledge. Ancient science books, engineering research, relics of the First Empire and stranger things besides, " +
        "bought or bartered when they must and stolen when they can. Nothing they take stays with them for long. Each prize is wrapped, hidden " +
        "and carried to the coast, and from there it crosses the ocean to the Nest, a place no Crevan will describe and no outsider has ever seen.\n\n" +
        "The Holy Nation calls them thieves and heretics. The Tech Hunters call them rivals. The Crevan say nothing, and remember everything.");

    /// <summary>
    /// The midnight Crevan's turn on the Shadow Creed: the keepers of the Nest, who study the hoard rather than add to it.
    /// </summary>
    public static readonly string MidnightCrevan = ModText.Mark(
        "The midnight Crevan keep the Shadow Creed as their black feathered kin do, but they keep it at home. Few of them ever leave the Nest. " +
        "They live among the hoard, in halls stacked with ancient science books, engineering research and relics of the First Empire, and " +
        "they spend their lives taking it apart and putting it back together.\n\n" +
        "Their kin call them hoarders and lazy. The midnight Crevan call themselves the keepers. A thing stolen is only worth something once " +
        "someone understands it, and they would rather spend a year over one cracked machine than an hour on the road looking for another.\n\n" +
        "The few who do cross the ocean come with tools, not lockpicks. They will mend your gear, price your relics to the cat and ask a great " +
        "many questions about where you found them.");

    /// <summary>
    /// The valkyri Crevan's turn on the Shadow Creed: the sworn guards of the Nest.
    /// </summary>
    public static readonly string ValkyriCrevan = ModText.Mark(
        "The valkyri are the Crevan who swore their lives to the Nest. Where their kin creep and steal, the valkyri stand guard, and they take " +
        "that oath in a ritual no outsider has watched and lived to describe. They train from the day they can hold a blade, with the katana, " +
        "the hacker and the long polearm, until the fighting comes as easily as breathing.\n\n" +
        "Their bones are light and hollow like all their kind, so a heavy blow hurts them more than it should, and they know it. They strike " +
        "first and strike hard so that it never lands.\n\n" +
        "The valkyri live by a strict code of honour and chastity. They will not pick a lock or lift a purse, and they look down on kin who do. " +
        "Nor do they have much patience for the old books in the hoard. They leave the reading to the keepers. Their task is to make sure " +
        "nobody takes the hoard back.");

    /// <summary>
    /// The Leviathan: tribal shark people driven out of their ancestral deep by something they will not name.
    /// </summary>
    public static readonly string Leviathan = ModText.Mark(
        "The Leviathan are a tribal people of the deep sea, shark from the neck up and built like a cliff below it. For as long as anyone " +
        "remembers they kept to their ancestral waters far beneath the waves, and the people of the land knew them only as a fisherman's tale.\n\n" +
        "That has changed. Something in the depths has driven them out, and they will not say what it was. Year by year more of them haul " +
        "themselves onto the northeast coast, hungry and angry and far from home.\n\n" +
        "They wear crude armour lashed together from shell and scrap, and they fight with spears no better than a sharpened pole. It hardly " +
        "matters. A Leviathan is stronger and quicker than any man and takes a blow that would fold a Shek, and the few United Cities samurai " +
        "who have met them on the shore came away with a new respect for the old tales. Do not ask one to mend your sword or read your books. " +
        "Ask one to hold a line, and that line will not break.");

    /// <summary>
    /// The Scavmen: rat folk who scavenge the coasts of Shun and hide from the spiders in the ruins.
    /// </summary>
    public static readonly string Scavmen = ModText.Mark(
        "The Scavmen are small, quick rat folk from the coasts of Shun. Nobody knows where they came from, and they don't much care to say. " +
        "They live in the old ruins along the shore, in cellars and broken towers the skin spiders can't fit into, and they come out at low " +
        "tide to pick over whatever the sea and the First Empire left behind.\n\n" +
        "A Scavman would rather run than fight, and he is right to. They are weak in the arm and soft in the hide, and a spider eats them whole. " +
        "So they learned to be clever instead. They mend what they find, patch each other up after a bad night, and keep a loaded crossbow " +
        "by the door. A ruin held by Scavmen bristles with turrets built from salvage, and they hit what they aim at.\n\n" +
        "Traders on the coast call them vermin until something breaks. Then they go looking for a Scavman.");

    /// <summary>
    /// The Lagoviera: rabbit people of the deep forests, seen in the United Cities only as outcasts.
    /// </summary>
    public static readonly string Lagoviera = ModText.Mark(
        "The Lagoviera are rabbit people of the deep forests, where the trees still stand tall enough to hide a whole village. They live in " +
        "close clans bound to their woods, and they say the forest speaks to anyone with ears long enough to hear it. Their elders keep the old " +
        "laws, and the oldest of them is this. Whoever leaves the forest can never come back.\n\n" +
        "So every Lagoviera you meet in the United Cities is an outcast. Some broke a law, some wanted to see the world, and some could not " +
        "stand the quiet. The forest closes behind them all the same, and few of them will talk about it.\n\n" +
        "In the cities they find work where strength counts. They swing heavy blades and shoot a crossbow with a hunter's eye, and they can " +
        "work a field from dawn to dusk. They want nothing to do with deep water, the stove or the forge. Nobles hire them as guards for the " +
        "ears alone, since nothing creeps up on a Lagoviera.");

    /// <summary>
    /// The Inkol: squid people who fled the deep ahead of the Leviathan.
    /// </summary>
    public static readonly string Inkol = ModText.Mark(
        "The Inkol came ashore before the Leviathan did, and for a long while nobody knew what to make of them. Squid from the shoulders up, " +
        "soft of limb and slow on dry land, they crawled out of the surf looking hunted. The few who would talk said the shark people had " +
        "chased them out of the deep water.\n\n" +
        "Now the Leviathan are coming ashore too, more of them every year, and rumours are spreading about what could drive both peoples up " +
        "from the depths at once. The Inkol say nothing. Perhaps they do not know.\n\n" +
        "They keep to themselves, apart even from their own kind, in quiet places near the water. An Inkol is curious about everything. They " +
        "take machines apart for the joy of it, close a wound with a dozen careful fingers and open a lock before its owner finds the key. " +
        "Swords and bows were made for human hands, and an Inkol holds one like a stranger. Brace one against a wall behind a harpoon turret, " +
        "though, and every limb finds its work. They eat little, but their limbs are soft and break easily.");

    /// <summary>
    /// The description of a subrace, null to keep its model race's.
    /// </summary>
    public static string? Of(Subrace subrace) => subrace.RaceId switch
    {
        Races.CrevanRace => Crevan,
        Races.MidnightCrevanRace => MidnightCrevan,
        Races.ValkyriCrevanRace => ValkyriCrevan,
        Races.ScavmenRace => Scavmen,
        Races.LeviathanRace => Leviathan,
        Races.BunnyRace or Races.ScorchBunnyRace => Lagoviera,
        Races.InkolRace => Inkol,
        Races.MoonfangRace => ModText.Mark(
            "Moonfang hunt in small packs across the Cannibal Plains. They would sooner eat what they steal from traders or fishing villages " +
            "than grow or cook it themselves. One packmate keeps the watch talking while the others lift the catch, and that is one " +
            "of their simpler capers. They make an art of mischief and keep their roving caravans hidden.\n\n" +
            "On a clear night out on the plains, you can sometimes hear them howling at the midnight sky."),
        _ => null,
    };
}
