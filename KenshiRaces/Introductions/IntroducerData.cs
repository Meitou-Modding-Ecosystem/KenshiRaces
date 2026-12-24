using GutenStructure.Localisation;
using Meitou.Data;
using Meitou.Data.Fcs;

namespace KenshiRaces.Introductions;

/// <summary>
/// The introducer's records (docs/kenshi-races.md "Getting the races"): his CHARACTER, a Drifter Greenlander in Armoured Rags and an Ashland Hat,
/// his SQUAD_TEMPLATE and his conversation (records 200 to 299 of the mod's ids), which offers a race and a character only while a pack holding
/// it is loaded;
/// each pack adds one SQUAD_TEMPLATE per race character for the friend who arrives (300 + the character's number, <see cref="RacePack"/>). The
/// kit and faction name the game's records by id; a linked record the game lacks is left out.
/// </summary>
static class IntroducerData
{
    #region Ids

    /// <summary>
    /// His CHARACTER, his SQUAD_TEMPLATE and his DIALOGUE.
    /// </summary>
    public const string Character = "200-" + Races.FileName, Squad = "201-" + Races.FileName, Talk = "202-" + Races.FileName;

    /// <summary>
    /// His name.
    /// </summary>
    public static readonly string Name = ModText.Mark("Marlo the Far-Walker");

    /// <summary>
    /// The introduction's price in cats.
    /// </summary>
    public const int Price = 10000;

    /// <summary>
    /// The dialogue codes the mod handles (README "Numbers"): condition 5000 holds when no introduction is on its way (value 1) or one is (value 0);
    /// effect 5000 orders the introduction of the race character whose record number is the value; condition 5001 holds when a subrace of the
    /// race of <see cref="Races.Groups"/> at its DIALOG_ACTION's <c>tag</c> is loaded (value 1), or none is (value 0); condition 5002 the same for
    /// the RACE whose record number is the <c>tag</c>. A subrace is loaded when its pack is installed.
    /// </summary>
    public const int NoneOnTheWay = 5000, Introduce = 5000, GroupLoaded = 5001, RaceLoaded = 5002;

    /// <summary>
    /// The RACE id of a record number of the mod.
    /// </summary>
    public static string RaceOf(int number) => Id(number);

    /// <summary>
    /// The SQUAD_TEMPLATE of the friend who arrives as a race character: that character alone.
    /// </summary>
    public static string ArrivalSquad(RaceCharacter character) => $"{300 + Number(character)}-{Races.FileName}";

    /// <summary>
    /// The record number of a race character (the number before the file name in its id).
    /// </summary>
    public static int Number(RaceCharacter character) => Number(character.Id);

    /// <summary>
    /// The record number of one of the mod's ids (the number before the file name).
    /// </summary>
    static int Number(string id) => int.Parse(id[..id.IndexOf('-')]);

    /// <summary>
    /// The race character of a record number; null for none of this mod's.
    /// </summary>
    public static RaceCharacter? Of(int number) =>
        Races.All.SelectMany(s => s.Characters).FirstOrDefault(c => c.Id == $"{number}-{Races.FileName}");

    /// <summary>
    /// What the player reads for each race character in messages: "crab queen", "Leoma woman".
    /// </summary>
    internal static readonly Dictionary<string, string> Labels = new()
    {
        [Races.LeomaMaleCharacter] = ModText.Mark("Leoma man"),
        [Races.LeomaFemaleCharacter] = ModText.Mark("Leoma woman"),
        [Races.CrevanMaleCharacter] = ModText.Mark("Crevan man"),
        [Races.CrevanFemaleCharacter] = ModText.Mark("Crevan woman"),
        [Races.MidnightCrevanMaleCharacter] = ModText.Mark("Midnight Crevan man"),
        [Races.MidnightCrevanFemaleCharacter] = ModText.Mark("Midnight Crevan woman"),
        [Races.ValkyriCrevanMaleCharacter] = ModText.Mark("Valkyri Crevan man"),
        [Races.ValkyriCrevanFemaleCharacter] = ModText.Mark("Valkyri Crevan woman"),
        [Races.CrabmanCharacter] = ModText.Mark("crabman"),
        [Races.CrabQueenCharacter] = ModText.Mark("crab queen"),
        [Races.SpidercrabCharacter] = ModText.Mark("spider crab"),
        [Races.GhostcrabCharacter] = ModText.Mark("ghost crab"),
        [Races.TieflingMaleCharacter] = ModText.Mark("tiefling man"),
        [Races.TieflingFemaleCharacter] = ModText.Mark("tiefling woman"),
        [Races.BatfolkMaleCharacter] = ModText.Mark("Batfolk man"),
        [Races.BatfolkFemaleCharacter] = ModText.Mark("Batfolk woman"),
        [Races.WolfkinMaleCharacter] = ModText.Mark("Wolfkin man"),
        [Races.WolfkinFemaleCharacter] = ModText.Mark("Wolfkin woman"),
        [Races.BeepbotCharacter] = ModText.Mark("beepbot"),
        [Races.KatlonCharacter] = ModText.Mark("Kat-Lon"),
        [Races.ChibotCharacter] = ModText.Mark("chibot"),
        [Races.CatladyCharacter] = ModText.Mark("cat lady"),
        [Races.OwlkindMaleCharacter] = ModText.Mark("Owlkind man"),
        [Races.OwlkindFemaleCharacter] = ModText.Mark("Owlkind woman"),
        [Races.ShekdomMaleCharacter] = ModText.Mark("Shekdom man"),
        [Races.ShekdomFemaleCharacter] = ModText.Mark("Shekdom woman"),
        [Races.VulpanMaleCharacter] = ModText.Mark("Vulpan man"),
        [Races.VulpanFemaleCharacter] = ModText.Mark("Vulpan woman"),
        [Races.DuskVulpanMaleCharacter] = ModText.Mark("Dusk Vulpan man"),
        [Races.DuskVulpanFemaleCharacter] = ModText.Mark("Dusk Vulpan woman"),
        [Races.CheroponMaleCharacter] = ModText.Mark("Cheropon man"),
        [Races.CheroponFemaleCharacter] = ModText.Mark("Cheropon woman"),
        [Races.LeviathanMaleCharacter] = ModText.Mark("Leviathan man"),
        [Races.LeviathanFemaleCharacter] = ModText.Mark("Leviathan woman"),
        [Races.ScavmenCharacter] = ModText.Mark("Scavman"),
        [Races.Moonfang.Characters[0].Id] = ModText.Mark("Moonfang man"),
        [Races.Moonfang.Characters[1].Id] = ModText.Mark("Moonfang woman"),
        [Races.InkolCharacter] = ModText.Mark("Inkol"),
        [Races.BunnyMaleCharacter] = ModText.Mark("Lagoviera man"),
        [Races.BunnyFemaleCharacter] = ModText.Mark("Lagoviera woman"),
        [Races.ScorchBunnyMaleCharacter] = ModText.Mark("Scorchlander Lagoviera man"),
        [Races.ScorchBunnyFemaleCharacter] = ModText.Mark("Scorchlander Lagoviera woman"),
    };

    /// <summary>
    /// A race character as the player reads it in messages; its name for one without a label.
    /// </summary>
    public static string Label(RaceCharacter character) => ModText.Get(Labels.GetValueOrDefault(character.Id, character.Name));

    /// <summary>
    /// The game's records he names: the Drifters (his faction and his friends'), Armoured Rags and an Ashland Hat.
    /// </summary>
    public const string Drifters = "51707-rebirth.mod", ArmouredRags = "2307-clothes_v1.mod", AshlandHat = "55393-rebirth.mod";

    /// <summary>
    /// The squad flags he and his friends have off: no home, no regrowth.
    /// </summary>
    static readonly string[] OffFlags = ["building public", "regenerates", "roaming military", "malnourished", "sell home"];

    #endregion

    #region Records

    /// <summary>
    /// Every record of the core, in id order: his character, squad and conversation.
    /// </summary>
    public static IEnumerable<FcsRecord> Build(GameDatabase game) => [CharacterRecord(game), SquadRecord(game, Squad, ModText.Get(Name), Character), .. Conversation()];

    /// <summary>
    /// The introducer: a Drifter (<see cref="RaceRecords.FillCharacter"/>'s model) of the Greenlander race, a man, in Armoured Rags and an Ashland
    /// Hat, with his conversation. Not <c>named</c>, which the Drifter is: a named character takes a random name at its spawn instead of the record's.
    /// </summary>
    static FcsRecord CharacterRecord(GameDatabase game)
    {
        var record = New(Character, FcsRecordType.Character, ModText.Get(Name));
        RaceRecords.CopyFrom(RaceRecords.Model(game, FcsRecordType.Character, RaceRecords.Drifter, RaceRecords.DrifterName), record);
        record.Bools["named"] = false;
        record.Ints["female chance"] = 0;
        record.Ints["money min"] = 0;
        record.Ints["money max"] = 0;
        record.Ints["bounty chance"] = 0;
        foreach (string list in RaceRecords.KitLists) record.References[list] = [];

        record.References["clothing"] = Links(game, [ArmouredRags, AshlandHat], 1, 100);
        record.References["race"] = Links(game, [RaceRecords.Greenlander], 100, 0);
        record.References["dialogue"] = [new FcsReference(Talk, 0, 0, 0)];
        return record;
    }

    /// <summary>
    /// A squad of one character, of the Drifters, with no AI package: the mod holds and walks it.
    /// </summary>
    static FcsRecord SquadRecord(GameDatabase game, string id, string name, string leader)
    {
        var record = New(id, FcsRecordType.SquadTemplate, name);
        foreach (string flag in OffFlags) record.Bools[flag] = false;

        record.Bools["dont multiply"] = true;
        record.Ints["num random chars"] = 0;
        record.Ints["num random chars max"] = 0;
        record.Bools["is trader"] = false;
        record.Strings["building name"] = "";
        record.Strings["layout interior"] = "";
        record.Strings["layout exterior"] = "";
        record.References["leader"] = [new FcsReference(leader, 1, 0, 0)];
        record.References["faction"] = Links(game, [Drifters], 0, 0);
        return record;
    }

    /// <summary>
    /// One squad per character of a race group, named for it: what the group's pack adds (<see cref="RacePack"/>).
    /// </summary>
    public static IEnumerable<FcsRecord> ArrivalSquads(GameDatabase game, RaceGroup group) =>
        group.Subraces.SelectMany(s => s.Characters).Select(c => SquadRecord(game, ArrivalSquad(c), ModText.Format("Marlo's friend: {1}", Label(c)), c.Id));

    /// <summary>
    /// Links to those of the game's records that exist, each with the values given.
    /// </summary>
    static List<FcsReference> Links(GameDatabase game, IEnumerable<string> ids, int value0, int value1) =>
        [.. ids.Where(id => game.Find(id) is not null).Select(id => new FcsReference(id, value0, value1, 0))];

    /// <summary>
    /// A new record of the mod.
    /// </summary>
    static FcsRecord New(string id, FcsRecordType type, string name) => new() { StringId = id, RecordType = type, Name = name };

    #endregion

    #region Conversation

    /// <summary>
    /// The DIALOG_ACTIONs: DA 8 take money, the mod's introduce effect, and the conditions DC 2 player money and the mod's none-on-the-way.
    /// </summary>
    const int PayAction = 203, IntroduceAction = 204, FreeCondition = 205, MoneyCondition = 206;

    /// <summary>
    /// The first of the group-loaded condition DIALOG_ACTIONs (<see cref="GroupLoaded"/>), one per race in <see cref="Races.Groups"/> order (from
    /// 270, room for 30), and of the race-loaded ones (<see cref="RaceLoaded"/>), one per subrace in <see cref="Races.All"/> order (from 240, room
    /// for 30). The groups' started at 230 until an eleventh race reached 240; nothing saved refers to them.
    /// </summary>
    const int FirstLoadedCondition = 270, FirstRaceCondition = 240;

    /// <summary>
    /// The game's DIALOG_ACTION numbers used: DA 8 TAKE_MONEY, DC 2 PLAYERMONEY (compare by 0: at least the value, 1: below it).
    /// </summary>
    const int TakeMoney = 8, PlayerMoney = 2, AtLeast = 0;

    /// <summary>
    /// His lines and the player's (from 210), in record number order.
    /// </summary>
    const int Greeting = 210, AskWhere = 211, Where = 212, AskFriends = 213, Friends = 214, Doubt = 215, Proof = 216, AskMeet = 217, Offer = 218,
        Busy = 219, Bye = 220, Decline = 221, Shrug = 222, Deal = 223;

    /// <summary>
    /// The first line number of each race group's pair (the player's pick, then his answer listing its characters), two per group from 600; the
    /// player's pick of a character is 700 + its record number: clear of the animation library's techniques (from 100) and the arrival squads
    /// (300 + a character's number).
    /// </summary>
    const int FirstGroupLine = 600, FirstCharacterLine = 700;

    /// <summary>
    /// The speakers: him, then the player.
    /// </summary>
    const int Him = 0, Player = 1;

    /// <summary>
    /// The player's choices at his greeting and after each of his answers.
    /// </summary>
    static readonly int[] Choices = [AskWhere, AskFriends, AskMeet, Bye];

    /// <summary>
    /// The DIALOGUE, its actions and lines.
    /// </summary>
    static IEnumerable<FcsRecord> Conversation()
    {
        var dialogue = New(Talk, FcsRecordType.Dialogue, "kenshi races introducer");
        dialogue.Bools["for enemies"] = false;
        dialogue.Bools["locked"] = false;
        dialogue.Bools["monologue"] = true;
        dialogue.Bools["one at a time"] = false;
        dialogue.Strings["tag"] = "";
        Chances(dialogue);
        dialogue.References["lines"] = [Ref(Greeting)];

        return [dialogue, .. Actions(), .. Lines(), .. Groups()];
    }

    /// <summary>
    /// The four DIALOG_ACTIONs.
    /// </summary>
    static IEnumerable<FcsRecord> Actions()
    {
        var pay = New(Id(PayAction), FcsRecordType.DialogAction, "DIALOG_ACTION");
        pay.Ints["action name"] = TakeMoney;
        var introduce = New(Id(IntroduceAction), FcsRecordType.DialogAction, "DIALOG_ACTION");
        introduce.Ints["action name"] = Introduce;
        return [pay, introduce, Condition(FreeCondition, NoneOnTheWay), Condition(MoneyCondition, PlayerMoney), .. LoadedConditions(),
            .. RaceConditions()];
    }

    /// <summary>
    /// Per race group, the condition that a subrace of it is loaded: <see cref="GroupLoaded"/> with the group's index as the tag.
    /// </summary>
    static IEnumerable<FcsRecord> LoadedConditions()
    {
        foreach (var (index, _) in Races.Groups.Index())
        {
            var record = Condition(FirstLoadedCondition + index, GroupLoaded);
            record.Ints["tag"] = index;
            yield return record;
        }
    }

    /// <summary>
    /// Per subrace, the condition that it is loaded: <see cref="RaceLoaded"/> with its RACE number as the tag.
    /// </summary>
    static IEnumerable<FcsRecord> RaceConditions()
    {
        foreach (var (index, subrace) in Races.All.Index())
        {
            var record = Condition(FirstRaceCondition + index, RaceLoaded);
            record.Ints["tag"] = Number(subrace.RaceId);
            yield return record;
        }
    }

    /// <summary>
    /// Whether a subrace of the race at an index of <see cref="Races.Groups"/> is in the data.
    /// </summary>
    public static bool AnyLoaded(GameDatabase data, int group) =>
        group >= 0 && group < Races.Groups.Count && Races.Groups[group].Subraces.Any(s => data.Find(s.RaceId) is not null);

    /// <summary>
    /// A condition DIALOG_ACTION (compare by 0, who 0).
    /// </summary>
    static FcsRecord Condition(int number, int code)
    {
        var record = New(Id(number), FcsRecordType.DialogAction, "DIALOG_ACTION");
        record.Ints["condition name"] = code;
        record.Ints["compare by"] = AtLeast;
        record.Ints["who"] = 0;
        return record;
    }

    /// <summary>
    /// The talk before the choice of a race: greeting, his travels, his friends, the offer, and the refusal while a friend is on the way.
    /// </summary>
    static IEnumerable<FcsRecord> Lines() =>
    [
        Line(Greeting, Him, Choices,
            ModText.Mark("Psst. You there. You've the look of someone who's walked a few roads. Not as many as old Marlo, mind. Nobody has.")),
        Line(AskWhere, Player, [Where], ModText.Mark("Where have you been, then?")),
        Line(Where, Him, Choices,
            ModText.Mark("Past the edge of every map the Hub ever sold. South over the acid sea, east where the Ashlands just... stop. Sand like glass, skies"
                + " the wrong colour. Lost a boot in a place the old machines never reached. Came back with stories nobody wants to hear.")),
        Line(AskFriends, Player, [Friends], ModText.Mark("Strange places. Strange people too?")),
        Line(Friends, Him, [Doubt, .. Choices],
            ModText.Mark("Friends, I'd call them. Lion folk with manes like a beak thing's ruff. Crow people, feathers and all, who'd steal the teeth from"
                + " your mouth. Crabs that walk like men and think like them too. A lass with horns who smiles like she knows how you'll die."
                + " Bats with faces like ours, and wolves who'll hear you before you see them.")),
        Line(Doubt, Player, [Proof], ModText.Mark("You expect me to believe that?")),
        Line(Proof, Him, Choices,
            ModText.Mark("No. Nobody does. That's why I'm drinking alone in Black Scratch. But a man gets lonely out there, and a friend owes a favour."
                + " Pay me and I'll send word. They'll come and find you. Then you can tell me I'm a liar.")),
        Line(AskMeet, Player, [Offer, Busy], ModText.Mark("Introduce me to one of your friends.")),
        Line(Offer, Him, [.. GroupPicks(), Decline],
            ModText.Mark("Ten thousand cats. Don't look at me like that, the road's long and the messages cost. Who'd you like to meet?"),
            conditions: [(FreeCondition, 1)]),
        Line(Busy, Him, Choices,
            ModText.Mark("One at a time, friend. The last one's still on the road to you, and I'm not sending another until you've met them."),
            conditions: [(FreeCondition, 0)]),
        Line(Bye, Player, [], ModText.Mark("I'll be going.")),
        Line(Decline, Player, [Shrug], ModText.Mark("Not today.")),
        Line(Shrug, Him, Choices, ModText.Mark("Suit yourself. I'll be here. Nobody else listens to me.")),
        Line(Deal, Him, Choices,
            ModText.Mark("Done. I'll send word tonight. Give it three days and they'll turn up at your outpost. No outpost? Then they'll wait until you've built"
                + " one. Patient folk, my friends. Mostly.")),
    ];

    /// <summary>
    /// The player's pick of each race group.
    /// </summary>
    static int[] GroupPicks() => [.. Races.Groups.Index().Select(g => FirstGroupLine + 2 * g.Index)];

    /// <summary>
    /// What he says of each group.
    /// </summary>
    static readonly Dictionary<string, string> Sayings = new()
    {
        [Races.LeomaGroup] = ModText.Mark("The Leoma. Proud as a Shek and twice as hairy. Don't stare at the mane. A man or a woman?"),
        [Races.CrevanGroup] = ModText.Mark("The Crevan. Clever, light-fingered, and they never forget a face. Count your cats after. Black, midnight blue or the valkyri who guard them, man or woman?"),
        [Races.CrabfolkGroup] = ModText.Mark("Crab people, from the shallows past the end of the world. Which shell do you want?"),
        [Races.TieflingGroup] = ModText.Mark("Her. I'll warn her you're coming. Don't ask about the horns."),
        [Races.BatfolkGroup] = ModText.Mark("The Batfolk. Faces like yours, wings like nothing you've seen. They sleep all day and see in the dark. A man or a woman?"),
        [Races.WolfkinGroup] =
            ModText.Mark("The Wolfkin. They hear you coming a mile off, and they run in packs. Loyal to the bone, once you're one of theirs. A man or a woman?"),
        [Races.SkeletonGroup] =
            ModText.Mark("The machines. Scrap and springs that walk and talk, more or less. Nobody knows who built them, and they don't say. Which one?"),
        [Races.OwlkindGroup] = ModText.Mark("An Owlkind. She'll see you long before you see her, and she hunts at night. Mind the talons."),
        [Races.ShekGroup] = ModText.Mark("Shekdom. Red as rust, plated in bone, antlers like a beak thing's ribs. The Shek don't talk about them. A man or a woman?"),
        [Races.VulpanGroup] = ModText.Mark("The Vulpan. Light on their feet and lighter with their fingers. Keep a hand on your purse while you talk. Red or dusk, man or woman?"),
        [Races.CheroponGroup] =
            ModText.Mark("The Cheropon. Ears like sails, wings folded on their backs, and a tail that never stops twitching. They hear a coin drop across town. A man or a woman?"),
        [Races.LeviathanGroup] =
            ModText.Mark("The Leviathan. Shark from the neck up, and the men are built like a wall below it. They say their kind swim the deep water past the Fog Islands. A man or a woman?"),
        [Races.ScavmenGroup] =
            ModText.Mark("A Scavman. Rat folk off the Shun coast, all whiskers and tail. They live in the ruins and keep out of the spiders' way. Hand him a broken thing and he'll fix it."),
        [Races.InkolGroup] =
            ModText.Mark("An Inkol. Squid from the shoulders up, with a face full of tentacles. I've never seen one eat, and I've never asked."),
        [Races.BunnyGroup] =
            ModText.Mark("A Lagoviera. Rabbit folk out of the deep forest, and if you meet one out here, their own people threw them out. I wouldn't ask why. Greenlander or Scorchlander, man or woman?"),
    };

    /// <summary>
    /// The player's name for each group.
    /// </summary>
    static readonly Dictionary<string, string> Picks = new()
    {
        [Races.LeomaGroup] = ModText.Mark("The lion folk."),
        [Races.CrevanGroup] = ModText.Mark("The crow people."),
        [Races.CrabfolkGroup] = ModText.Mark("The crabs."),
        [Races.TieflingGroup] = ModText.Mark("The woman with horns."),
        [Races.BatfolkGroup] = ModText.Mark("The bat people."),
        [Races.WolfkinGroup] = ModText.Mark("The wolf people."),
        [Races.SkeletonGroup] = ModText.Mark("The machines."),
        [Races.OwlkindGroup] = ModText.Mark("The owl people."),
        [Races.ShekGroup] = ModText.Mark("The red Shek with antlers."),
        [Races.VulpanGroup] = ModText.Mark("The fox people."),
        [Races.CheroponGroup] = ModText.Mark("The fox-bats."),
        [Races.LeviathanGroup] = ModText.Mark("The shark people."),
        [Races.ScavmenGroup] = ModText.Mark("The rat people."),
        [Races.InkolGroup] = ModText.Mark("The squid people."),
        [Races.BunnyGroup] = ModText.Mark("The rabbit people."),
    };

    /// <summary>
    /// The player's name for each race character.
    /// </summary>
    internal static readonly Dictionary<string, string> Characters = new()
    {
        [Races.LeomaMaleCharacter] = ModText.Mark("A Leoma man."),
        [Races.LeomaFemaleCharacter] = ModText.Mark("A Leoma woman."),
        [Races.CrevanMaleCharacter] = ModText.Mark("A Crevan man."),
        [Races.CrevanFemaleCharacter] = ModText.Mark("A Crevan woman."),
        [Races.MidnightCrevanMaleCharacter] = ModText.Mark("A midnight Crevan man, blue feathered and trimmed in gold."),
        [Races.MidnightCrevanFemaleCharacter] = ModText.Mark("A midnight Crevan woman, blue feathered and trimmed in gold."),
        [Races.ValkyriCrevanMaleCharacter] = ModText.Mark("A valkyri Crevan man, black and violet feathered, sworn to guard the Nest."),
        [Races.ValkyriCrevanFemaleCharacter] = ModText.Mark("A valkyri Crevan woman, black and violet feathered, sworn to guard the Nest."),
        [Races.CrabmanCharacter] = ModText.Mark("A crabman."),
        [Races.CrabQueenCharacter] = ModText.Mark("A crab queen."),
        [Races.SpidercrabCharacter] = ModText.Mark("A spider crab."),
        [Races.GhostcrabCharacter] = ModText.Mark("A ghost crab."),
        [Races.TieflingMaleCharacter] = ModText.Mark("A tiefling man."),
        [Races.TieflingFemaleCharacter] = ModText.Mark("A tiefling woman."),
        [Races.BatfolkMaleCharacter] = ModText.Mark("A Batfolk man."),
        [Races.BatfolkFemaleCharacter] = ModText.Mark("A Batfolk woman."),
        [Races.WolfkinMaleCharacter] = ModText.Mark("A Wolfkin man."),
        [Races.WolfkinFemaleCharacter] = ModText.Mark("A Wolfkin woman."),
        [Races.BeepbotCharacter] = ModText.Mark("A beepbot."),
        [Races.KatlonCharacter] = ModText.Mark("A Kat-Lon."),
        [Races.ChibotCharacter] = ModText.Mark("A chibot."),
        [Races.CatladyCharacter] = ModText.Mark("A cat lady."),
        [Races.OwlkindMaleCharacter] = ModText.Mark("An Owlkind man."),
        [Races.OwlkindFemaleCharacter] = ModText.Mark("An Owlkind woman."),
        [Races.ShekdomMaleCharacter] = ModText.Mark("A Shekdom man."),
        [Races.ShekdomFemaleCharacter] = ModText.Mark("A Shekdom woman."),
        [Races.VulpanMaleCharacter] = ModText.Mark("A Vulpan man."),
        [Races.VulpanFemaleCharacter] = ModText.Mark("A Vulpan woman."),
        [Races.DuskVulpanMaleCharacter] = ModText.Mark("A dusk Vulpan man, black with blue fur."),
        [Races.DuskVulpanFemaleCharacter] = ModText.Mark("A dusk Vulpan woman, black with a blue ruff."),
        [Races.CheroponMaleCharacter] = ModText.Mark("A Cheropon man."),
        [Races.CheroponFemaleCharacter] = ModText.Mark("A Cheropon woman."),
        [Races.LeviathanMaleCharacter] = ModText.Mark("A Leviathan man."),
        [Races.LeviathanFemaleCharacter] = ModText.Mark("A Leviathan woman."),
        [Races.ScavmenCharacter] = ModText.Mark("A Scavman."),
        [Races.Moonfang.Characters[0].Id] = ModText.Mark("A Moonfang man."),
        [Races.Moonfang.Characters[1].Id] = ModText.Mark("A Moonfang woman."),
        [Races.InkolCharacter] = ModText.Mark("An Inkol."),
        [Races.BunnyMaleCharacter] = ModText.Mark("A Lagoviera man."),
        [Races.BunnyFemaleCharacter] = ModText.Mark("A Lagoviera woman."),
        [Races.ScorchBunnyMaleCharacter] = ModText.Mark("A Scorchlander Lagoviera man."),
        [Races.ScorchBunnyFemaleCharacter] = ModText.Mark("A Scorchlander Lagoviera woman."),
    };

    /// <summary>
    /// Per race group: the player's pick, shown only while a subrace of it is loaded, his answer, and the player's pick of each of its
    /// characters, shown only while its subrace is loaded and with the price in hand, which pays him and orders the introduction.
    /// </summary>
    static IEnumerable<FcsRecord> Groups()
    {
        foreach (var (index, group) in Races.Groups.Index())
        {
            int pick = FirstGroupLine + 2 * index;
            var characters = group.Subraces.SelectMany(s => s.Characters).ToList();
            int[] picks = [.. characters.Select(c => FirstCharacterLine + Number(c)), Decline];
            yield return Line(pick, Player, [pick + 1], Picks.GetValueOrDefault(group.Id, ModText.Get(group.Name) + "."),
                conditions: [(FirstLoadedCondition + index, 1)]);
            yield return Line(pick + 1, Him, picks, Sayings.GetValueOrDefault(group.Id, ModText.Mark("Them? I know a few. Which one?")));
            foreach (var subrace in group.Subraces)
            {
                foreach (var character in subrace.Characters) yield return CharacterPick(character, subrace);
            }
        }
    }

    /// <summary>
    /// The player's pick of a race character: with its subrace loaded, at least the price (DC 2) and none on the way, it pays him (DA 8) and
    /// orders the introduction.
    /// </summary>
    static FcsRecord CharacterPick(RaceCharacter character, Subrace subrace)
    {
        int number = Number(character);
        int loaded = FirstRaceCondition + Races.All.ToList().IndexOf(subrace);
        var line = Line(FirstCharacterLine + number, Player, [Deal], Characters.GetValueOrDefault(character.Id, character.Name + "."),
            conditions: [(MoneyCondition, Price), (FreeCondition, 1), (loaded, 1)]);
        line.References["effects"] = [new FcsReference(Id(PayAction), Price, 0, 0), new FcsReference(Id(IntroduceAction), number, 0, 0)];
        return line;
    }

    /// <summary>
    /// A DIALOGUE_LINE: who says it, its text, the lines that may follow and its conditions (each a condition record's number and its value).
    /// </summary>
    static FcsRecord Line(int number, int speaker, int[] next, string text, (int Record, int Value)[]? conditions = null)
    {
        var line = New(Id(number), FcsRecordType.DialogueLine, "DIALOGUE_LINE");
        Chances(line);
        line.Ints["speaker"] = speaker;
        line.Strings["text0"] = ModText.Get(text);
        if (next.Length > 0) line.References["lines"] = [.. next.Select(Ref)];
        if (conditions is not null) line.References["conditions"] = [.. conditions.Select(c => new FcsReference(Id(c.Record), c.Value, 0, 0))];

        return line;
    }

    /// <summary>
    /// The fields every line and dialogue of the game carries: always chosen, no repetition limit, no score bonus, any target.
    /// </summary>
    static void Chances(FcsRecord record)
    {
        record.Floats["chance permanent"] = 100;
        record.Floats["chance temporary"] = 100;
        record.Ints["repetition limit"] = 0;
        record.Ints["score bonus"] = 0;
        record.Ints["target is type"] = 0;
    }

    /// <summary>
    /// A link to the record of a number.
    /// </summary>
    static FcsReference Ref(int number) => new(Id(number), 0, 0, 0);

    /// <summary>
    /// The string id of a record number.
    /// </summary>
    static string Id(int number) => $"{number}-{Races.FileName}";

    #endregion
}
