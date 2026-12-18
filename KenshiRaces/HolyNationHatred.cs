using GutenStructure.Localisation;
using Meitou.Data.Fcs;
using Meitou.Modding;

namespace KenshiRaces;

/// <summary>
/// The Holy Nation attacks the races on sight as it does Skeletons (docs/kenshi-races.md "Holy Nation"). The game's kill on sight is the
/// dialogue <c>Holy Nation spots skeleton</c> (<see cref="Root"/>), in the packages of the Holy Nation's paladins, guards and priests: target not
/// in combat, not an ally, not caged or a slave, within talking range, then a line for robot limbs that attacks (DA 6) and goes on to the battle
/// cry. Each race pack adds its subraces to one more line under that root (<see cref="Line"/>), listing them as its <c>target race</c>, so the
/// same speakers attack them the same way. A Skeleton-model subrace is a robot and is attacked by the game's own line already.
/// </summary>
static class HolyNationHatred
{
    /// <summary>
    /// The game's DIALOGUE <c>Holy Nation spots skeleton</c>.
    /// </summary>
    public const string Root = "19066-Dialogue.mod";

    /// <summary>
    /// The game's DIALOG_ACTION DA 6 ATTACK_CHASE_FOREVER its robot line uses, and the battle cry line that follows it.
    /// </summary>
    public const string Attack = "43403-Dialogue.mod", BattleCry = "19068-Dialogue.mod";

    /// <summary>
    /// The line this mod adds under <see cref="Root"/>.
    /// </summary>
    public const string Line = "63-" + Races.FileName;

    /// <summary>
    /// Raises the line over the game's insult line for Shek and hivers (two conditions and a target race: 6 with the race bonus), which a Shek
    /// subrace also matches through its RACE_GROUP, so the attack wins.
    /// </summary>
    const int ScoreBonus = 3;

    /// <summary>
    /// What the speaker shouts.
    /// </summary>
    static readonly string[] Shouts =
    [
        ModText.Mark("Abomination!"),
        ModText.Mark("A beast walks among us!"),
        ModText.Mark("Unclean creature! Okran's fire will cleanse you!"),
        ModText.Mark("Foul beast! You'll burn for this!"),
        ModText.Mark("Narko's spawn, here in the light!"),
        ModText.Mark("I see you, monster! Okran sees you too!"),
        ModText.Mark("Burn the animal! Burn it!"),
    ];

    /// <summary>
    /// Adds <paramref name="subraces"/> to the line's targets, first adding the line under the root when no earlier pack has; nothing without the
    /// game's root (a game without Dialogue.mod) or a subrace that is not a robot.
    /// </summary>
    public static void Add(ModDataContext c, IEnumerable<Subrace> subraces)
    {
        var targets = Targets(subraces);
        if (targets.Count == 0 || c.Data.Find(Root) is null) return;

        if (c.Data.Find(Line) is null)
        {
            c.Apply(NewLine(targets));
            c.Edit(Root).References["lines"] = [new FcsReference(Line, 0, 0, 0)];
            return;
        }

        c.Edit(Line).References["target race"] = targets;
    }

    /// <summary>
    /// The subraces the Holy Nation needs telling to attack, as <c>target race</c> entries: all but the Skeleton-model ones, robots it attacks
    /// already.
    /// </summary>
    internal static List<FcsReference> Targets(IEnumerable<Subrace> subraces) =>
    [
        .. subraces
            .Where(s => s.Traits?.Model != RaceModel.Skeleton)
            .Select(s => new FcsReference(s.RaceId, 0, 0, 0)),
    ];

    /// <summary>
    /// The new line: said by the speaker to a target of <paramref name="targets"/>, it attacks and goes on to the battle cry.
    /// </summary>
    internal static FcsRecord NewLine(List<FcsReference> targets)
    {
        var line = new FcsRecord { StringId = Line, RecordType = FcsRecordType.DialogueLine, Name = "DIALOGUE_LINE" };
        line.Floats["chance permanent"] = 100;
        line.Floats["chance temporary"] = 100;
        line.Ints["repetition limit"] = 0;
        line.Ints["score bonus"] = ScoreBonus;
        line.Ints["speaker"] = 0;
        line.Ints["target is type"] = 0;
        foreach (var (i, text) in Shouts.Index()) line.Strings[$"text{i}"] = ModText.Get(text);

        line.References["target race"] = targets;
        line.References["effects"] = [new FcsReference(Attack, 0, 0, 0)];
        line.References["lines"] = [new FcsReference(BattleCry, 0, 0, 0)];
        return line;
    }
}
