using GutenStructure.Localisation;
using Meitou.Data.Gameplay.Bodies;

namespace KenshiRaces;

/// <summary>
/// The races Kenshi Races adds (docs/kenshi-races.md "Races"): fourteen races of the character editor, Leoma, Crevan, Crabfolk, Tiefling, Batfolk,
/// Wolfkin, Owlkind, Vulpan, Cheropon, Leviathan, Scavmen, Moonfang, Inkol and Lagoviera, with their subraces, the beepbot, the Kat-Lon, the chibot and the cat lady as subraces of the game's Skeleton, and the
/// Shekdom as a subrace of the game's Shek. Dependents use the
/// ids in their own records (a CHARACTER's <c>race</c>, a squad's members) and add subraces with <see cref="RaceRecords.JoinGroup"/>. Subrace and character names are one lowercase word, so the console's <c>spawn</c> takes them unquoted.
/// </summary>
public static class Races
{
    /// <summary>
    /// The mod's data file name and folder; record ids end with the file name.
    /// </summary>
    public const string FileName = "KenshiRaces.mod", Folder = "KenshiRaces";

    /// <summary>
    /// The race packs' folders (docs/kenshi-races.md "Packages"): one mod per race of the editor, and one per subrace of a game race, holding its
    /// bodies' files in its items/races and adding its records with <see cref="RacePack.Add"/> (<see cref="Packs"/>).
    /// </summary>
    public const string LeomaFolder = "KenshiRacesLeoma", CrevanFolder = "KenshiRacesCrevan", CrabfolkFolder = "KenshiRacesCrabfolk",
        TieflingFolder = "KenshiRacesTiefling", BatfolkFolder = "KenshiRacesBatfolk", WolfkinFolder = "KenshiRacesWolfkin",
        BeepbotFolder = "KenshiRacesBeepbot", KatlonFolder = "KenshiRacesKatlon", ChibotFolder = "KenshiRacesChibot",
        CatladyFolder = "KenshiRacesCatlady", OwlkindFolder = "KenshiRacesOwlkind", ShekdomFolder = "KenshiRacesShekdom",
        VulpanFolder = "KenshiRacesVulpan", CheroponFolder = "KenshiRacesCheropon",
        LeviathanFolder = "KenshiRacesLeviathan", ScavmenFolder = "KenshiRacesScavmen", InkolFolder = "KenshiRacesInkol",
        BunnyFolder = "KenshiRacesBunny";

    /// <summary>
    /// The talk that lets a character of these races join the player's squad (<see cref="RecruitTalk"/>).
    /// </summary>
    public const string Recruit = "1-" + FileName;

    /// <summary>
    /// The RACE ids (one per subrace).
    /// </summary>
    public const string LeomaRace = "10-" + FileName, CrabmanRace = "12-" + FileName, CrabQueenRace = "14-" + FileName,
        CrevanRace = "18-" + FileName, SpidercrabRace = "22-" + FileName, GhostcrabRace = "24-" + FileName, TieflingRace = "26-" + FileName,
        BatfolkRace = "28-" + FileName, WolfkinRace = "36-" + FileName, BeepbotRace = "16-" + FileName, OwlkindRace = "43-" + FileName,
        KatlonRace = "47-" + FileName, ChibotRace = "49-" + FileName, CatladyRace = "52-" + FileName,
        ShekdomRace = "56-" + FileName, VulpanRace = "59-" + FileName, DuskVulpanRace = "72-" + FileName, CheroponRace = "64-" + FileName,
        LeviathanRace = "68-" + FileName, MidnightCrevanRace = "75-" + FileName,
        ScavmenRace = "78-" + FileName, ValkyriCrevanRace = "81-" + FileName, InkolRace = "88-" + FileName,
        BunnyRace = "91-" + FileName, ScorchBunnyRace = "95-" + FileName;

    /// <summary>
    /// The CHARACTER ids.
    /// </summary>
    public const string LeomaMaleCharacter = "11-" + FileName, CrabmanCharacter = "13-" + FileName, CrabQueenCharacter = "15-" + FileName,
        LeomaFemaleCharacter = "17-" + FileName, CrevanMaleCharacter = "19-" + FileName, CrevanFemaleCharacter = "21-" + FileName,
        SpidercrabCharacter = "23-" + FileName, GhostcrabCharacter = "25-" + FileName, TieflingFemaleCharacter = "27-" + FileName,
        TieflingMaleCharacter = "42-" + FileName,
        BatfolkMaleCharacter = "29-" + FileName, BatfolkFemaleCharacter = "35-" + FileName,
        WolfkinMaleCharacter = "37-" + FileName, WolfkinFemaleCharacter = "38-" + FileName, BeepbotCharacter = "20-" + FileName,
        OwlkindFemaleCharacter = "44-" + FileName, OwlkindMaleCharacter = "46-" + FileName, KatlonCharacter = "48-" + FileName,
        ChibotCharacter = "51-" + FileName, CatladyCharacter = "53-" + FileName,
        ShekdomMaleCharacter = "57-" + FileName, ShekdomFemaleCharacter = "58-" + FileName, VulpanMaleCharacter = "61-" + FileName,
        VulpanFemaleCharacter = "62-" + FileName, CheroponMaleCharacter = "66-" + FileName,
        CheroponFemaleCharacter = "67-" + FileName, LeviathanMaleCharacter = "70-" + FileName,
        LeviathanFemaleCharacter = "71-" + FileName, DuskVulpanMaleCharacter = "73-" + FileName, DuskVulpanFemaleCharacter = "74-" + FileName,
        MidnightCrevanMaleCharacter = "76-" + FileName, MidnightCrevanFemaleCharacter = "77-" + FileName,
        ScavmenCharacter = "80-" + FileName, ValkyriCrevanMaleCharacter = "82-" + FileName,
        ValkyriCrevanFemaleCharacter = "83-" + FileName, InkolCharacter = "90-" + FileName,
        BunnyMaleCharacter = "93-" + FileName, BunnyFemaleCharacter = "94-" + FileName, ScorchBunnyMaleCharacter = "96-" + FileName,
        ScorchBunnyFemaleCharacter = "97-" + FileName;

    /// <summary>
    /// The chibot's braids: their ATTACHMENT and their colour's COLOR_DATA (<see cref="RaceHair"/>).
    /// </summary>
    internal const string ChibotBraids = "54-" + FileName, ChibotBraidColour = "55-" + FileName;

    /// <summary>
    /// The RACE_GROUP ids: the races the character editor lists.
    /// </summary>
    public const string LeomaGroup = "30-" + FileName, CrevanGroup = "31-" + FileName, CrabfolkGroup = "32-" + FileName, TieflingGroup = "33-" + FileName,
        BatfolkGroup = "34-" + FileName, WolfkinGroup = "39-" + FileName, OwlkindGroup = "45-" + FileName,
        VulpanGroup = "60-" + FileName, CheroponGroup = "65-" + FileName, LeviathanGroup = "69-" + FileName, ScavmenGroup = "79-" + FileName,
        InkolGroup = "89-" + FileName, BunnyGroup = "92-" + FileName;

    /// <summary>
    /// The game's own Skeleton RACE_GROUP (rebirth.mod), which the beepbot, the Kat-Lon, the chibot and the cat lady join (<see cref="SkeletonRaces"/>).
    /// </summary>
    public const string SkeletonGroup = "42903-rebirth.mod";

    /// <summary>
    /// The game's own Shek RACE_GROUP (rebirth.mod), which the Shekdom joins (<see cref="ShekRaces"/>).
    /// </summary>
    public const string ShekGroup = "42902-rebirth.mod";

    /// <summary>
    /// The WEAPON the Crabfolk punch with (<see cref="RaceFists"/>).
    /// </summary>
    public const string CrabFists = "50-" + FileName;

    /// <summary>
    /// A Skeleton's mechanics (no hunger, robot health and repairs, the Skeleton's aptitudes and fists), but every hat and no boots.
    /// </summary>
    public static readonly RaceTraits BeepbotTraits = new([], [])
    {
        Model = RaceModel.Skeleton,
        NoHats = false,
        NoShoes = true,
    };

    /// <summary>
    /// A Shek's RACE whole (<see cref="RaceModel.Shek"/>): the Shek's aptitudes, strength, health and gear.
    /// </summary>
    public static readonly RaceTraits ShekTraits = new([], []) { Model = RaceModel.Shek };

    /// <summary>
    /// Strong, sword-loving lions: tougher all over, bad at armour, farming, polearms, heavy weapons and robotics.
    /// </summary>
    public static readonly RaceTraits LeomaTraits = new(
        [StatsEnumerated.Strength, StatsEnumerated.Sabres, StatsEnumerated.Athletics, StatsEnumerated.SmithingWeapon, StatsEnumerated.Labouring],
        [StatsEnumerated.SmithingArmour, StatsEnumerated.Farming, StatsEnumerated.Polearms, StatsEnumerated.HeavyWeapons, StatsEnumerated.Robotics])
    {
        Health = PartHealth.AllBut(head: 100, rest: 120),
    };

    /// <summary>
    /// Sharp-eyed, light-fingered crows: frail limbs, a hard skull, no footwear (talons), and of head gear only the Ashland Hat and its goggles.
    /// </summary>
    public static readonly RaceTraits CrevanTraits = new(
        [
            StatsEnumerated.Perception, StatsEnumerated.Stealth, StatsEnumerated.Lockpicking, StatsEnumerated.Thieving, StatsEnumerated.Assassination,
            StatsEnumerated.Robotics, StatsEnumerated.Dodge,
        ],
        [
            StatsEnumerated.Katanas, StatsEnumerated.Sabres, StatsEnumerated.Hackers, StatsEnumerated.HeavyWeapons, StatsEnumerated.Blunt,
            StatsEnumerated.Polearms, StatsEnumerated.Farming, StatsEnumerated.Labouring,
        ])
    {
        Health = new PartHealth(Head: 140, Chest: 100, Stomach: 100, Arms: 90, Legs: 90),
        NoShoes = true,
        HatsOnly = ["Ashland"],
    };

    /// <summary>
    /// The midnight Crevan: the Crevan's frame and combat penalties, but scholars of their hoard, quick at science and the crafts instead of
    /// the thieving skills.
    /// </summary>
    public static readonly RaceTraits MidnightCrevanTraits = CrevanTraits with
    {
        Good =
        [
            StatsEnumerated.Science, StatsEnumerated.Engineering, StatsEnumerated.Robotics, StatsEnumerated.SmithingWeapon,
            StatsEnumerated.SmithingArmour, StatsEnumerated.SmithingBow, StatsEnumerated.Perception, StatsEnumerated.Dodge,
        ],
    };

    /// <summary>
    /// The valkyri Crevan, sworn guards of the Nest: katanas, hackers and polearms, melee, strength and dexterity, but frail bones (toughness), no
    /// head for science and no thieving skills; the Crevan's health, gear and the rest of their penalties.
    /// </summary>
    public static readonly RaceTraits ValkyriCrevanTraits = CrevanTraits with
    {
        Good =
        [
            StatsEnumerated.Katanas, StatsEnumerated.Hackers, StatsEnumerated.Polearms, StatsEnumerated.MeleeAttack, StatsEnumerated.MeleeDefence,
            StatsEnumerated.Strength, StatsEnumerated.Dexterity, StatsEnumerated.Perception,
        ],
        Bad =
        [
            StatsEnumerated.Toughness, StatsEnumerated.Science, StatsEnumerated.Stealth, StatsEnumerated.Lockpicking, StatsEnumerated.Thieving,
            StatsEnumerated.Assassination, StatsEnumerated.Sabres, StatsEnumerated.HeavyWeapons, StatsEnumerated.Blunt, StatsEnumerated.Farming,
            StatsEnumerated.Labouring,
        ],
    };

    /// <summary>
    /// Shelled brawlers: martial arts only (no weapons or crossbows), no helmets or sandals, heavy claws, a shell that turns a fifth of each blow.
    /// </summary>
    public static readonly RaceTraits CrabfolkTraits = new(
        [
            StatsEnumerated.MartialArts, StatsEnumerated.Strength, StatsEnumerated.Toughness, StatsEnumerated.MeleeAttack, StatsEnumerated.MeleeDefence,
            StatsEnumerated.Swimming, StatsEnumerated.Labouring, StatsEnumerated.Engineering,
        ],
        [
            StatsEnumerated.Dodge, StatsEnumerated.Turrets, StatsEnumerated.Crossbows, StatsEnumerated.FriendlyFire, StatsEnumerated.Stealth,
            StatsEnumerated.Lockpicking, StatsEnumerated.Thieving, StatsEnumerated.Assassination, StatsEnumerated.Medic, StatsEnumerated.SmithingWeapon,
            StatsEnumerated.SmithingArmour, StatsEnumerated.SmithingBow,
        ])
    {
        Health = new PartHealth(Head: 100, Chest: 200, Stomach: 200, Arms: 250, Legs: 120),
        NoHats = true,
        NoFootwear = ["Sandals"],
        NoWeapons = true,
        Fists = CrabFists,
        DamageTaken = 0.8f,
    };

    /// <summary>
    /// Nimble, light-fingered foxes: quick at the thieving skills, slow at labouring, farming and smithing; barefoot (paws), and of head gear only
    /// what leaves the ears free: bandanas, hachiganes, goggles, face plates and the skeleton mask.
    /// </summary>
    public static readonly RaceTraits VulpanTraits = new(
        [StatsEnumerated.Stealth, StatsEnumerated.Lockpicking, StatsEnumerated.Thieving, StatsEnumerated.Assassination],
        [
            StatsEnumerated.Labouring, StatsEnumerated.Farming, StatsEnumerated.SmithingWeapon, StatsEnumerated.SmithingArmour,
            StatsEnumerated.SmithingBow,
        ])
    {
        NoShoes = true,
        HatsOnly =
        [
            "Bandana", "Red Bandana", "Black Bandana", "Hachigane", "Side-Angle Hachigane", "Paladin's Heavy Hachigane", "Square Goggles",
            "Ashlander Stormgoggles", "Armoured Face Plates", "Skeleton Mask",
        ],
    };

    /// <summary>
    /// Bat-eared fox-bats: a Greenlander's aptitudes, barefoot (clawed feet), and of head gear only what leaves their tall ears free, as the
    /// Vulpan.
    /// </summary>
    public static readonly RaceTraits CheroponTraits = new([], [])
    {
        NoShoes = true,
        HatsOnly = VulpanTraits.HatsOnly,
    };

    /// <summary>
    /// Shark-headed tribal warriors: strong, quick and hard to hurt, at home in the water and with the spear, but no crafters or scholars; the
    /// Greenlander's health; no hats, as no hat fits round a shark's head and dorsal fin.
    /// </summary>
    public static readonly RaceTraits LeviathanTraits = new(
        [StatsEnumerated.Strength, StatsEnumerated.Dexterity, StatsEnumerated.Toughness, StatsEnumerated.Swimming, StatsEnumerated.Polearms],
        [
            StatsEnumerated.Science, StatsEnumerated.Engineering, StatsEnumerated.Robotics, StatsEnumerated.SmithingWeapon,
            StatsEnumerated.SmithingArmour, StatsEnumerated.SmithingBow, StatsEnumerated.Cooking,
        ])
    {
        NoHats = true,
    };

    /// <summary>
    /// Rat people of the Shun coast: nimble hands for crossbows, turrets, crafting, robotics and medicine, poor fighters, weak and frail; the
    /// Greenlander's health. No head gear or footwear fits the ears and clawed feet.
    /// </summary>
    public static readonly RaceTraits ScavmenTraits = new(
        [
            StatsEnumerated.Dexterity, StatsEnumerated.SmithingWeapon, StatsEnumerated.SmithingArmour, StatsEnumerated.SmithingBow,
            StatsEnumerated.Robotics, StatsEnumerated.Medic, StatsEnumerated.Crossbows, StatsEnumerated.Turrets, StatsEnumerated.FriendlyFire,
        ],
        [
            StatsEnumerated.Strength, StatsEnumerated.Toughness, StatsEnumerated.MeleeAttack, StatsEnumerated.MeleeDefence, StatsEnumerated.Dodge,
            StatsEnumerated.MartialArts, StatsEnumerated.Katanas, StatsEnumerated.Sabres, StatsEnumerated.Hackers, StatsEnumerated.HeavyWeapons,
            StatsEnumerated.Blunt, StatsEnumerated.Polearms,
        ]) { NoHats = true, NoShoes = true };

    /// <summary>
    /// The Cheropon's spaded tail (Blendshi's docs/races.md "Tails"): baked from <c>spade tail.glb</c> with the import's defaults (6.5 units long, 9
    /// poses, 30 degrees of bend), placed on each body by <c>tailfit</c> with its defaults.
    /// </summary>
    const string CheroponTail = "kenshiraces_cheropontail";

    /// <summary>
    /// A Scorchlander's mechanics and aptitudes (strength 0.9, keen sight).
    /// </summary>
    public static readonly RaceTraits TieflingTraits = new([], []) { Model = RaceModel.Scorchlander };

    /// <summary>
    /// The tieflings' spaded tail (Blendshi's docs/races.md "Tails"): <c>spade tail.glb</c> baked into their own pack with the import's defaults, as
    /// the Cheropon's.
    /// </summary>
    const string TieflingTail = "kenshiraces_tieflingtail";

    /// <summary>
    /// The tieflings' horns (docs/kenshi-races.md "Options"): imported <c>attach=ramhorns.glb attach=horns.glb</c>, the curled ram horns
    /// round the ears or the short swept ones.
    /// </summary>
    static readonly RaceOption Horns =
        new("horns", ModText.Mark("Horns"), [ModText.Mark("None"), ModText.Mark("Ram horns"), ModText.Mark("Short horns")]);

    /// <summary>
    /// The turn from <c>Bip01 Pelvis</c>'s frame to the body's axes, the same on both rigs (<c>tailfit</c>'s rotation).
    /// </summary>
    static readonly System.Numerics.Quaternion FromPelvis = new(-0.70711f, -0.70711f, 0f, 0f);

    /// <summary>
    /// Lion people with manes and tails.
    /// </summary>
    public static readonly Subrace Leoma = new("leoma", LeomaRace, Body(LeomaFolder, "leomamale", true), Body(LeomaFolder, "leomafemale", true) with { BustSlider = true },
        [new("leomamale", LeomaMaleCharacter, false), new("leomafemale", LeomaFemaleCharacter, true)], LeomaTraits);

    /// <summary>
    /// Feathered crow people.
    /// </summary>
    public static readonly Subrace Crevan = new("crevan", CrevanRace, Body(CrevanFolder, "crevanmale", true),
        Body(CrevanFolder, "crevanfemale", true) with { BustSlider = true },
        [new("crevanmale", CrevanMaleCharacter, false), new("crevanfemale", CrevanFemaleCharacter, true)], CrevanTraits);

    /// <summary>
    /// Midnight Crevan: the Crevan with blue feathers and gold where theirs are black and silver, each body imported from its own recoloured
    /// model (<c>crevanmale-midnight-rigged.glb</c>, <c>crevanfemale-midnight-rigged.glb</c>) with the Crevan's options
    /// (<see cref="MidnightCrevanTraits"/>).
    /// </summary>
    public static readonly Subrace MidnightCrevan = new("midnightcrevan", MidnightCrevanRace, Body(CrevanFolder, "midnightcrevanmale", true),
        Body(CrevanFolder, "midnightcrevanfemale", true) with { BustSlider = true },
        [new("midnightcrevanmale", MidnightCrevanMaleCharacter, false), new("midnightcrevanfemale", MidnightCrevanFemaleCharacter, true)],
        MidnightCrevanTraits);

    /// <summary>
    /// The valkyri Crevan: black and violet feathered retextures of the Crevan, imported <c>male</c> and <c>female</c> from their own rigs
    /// (<see cref="ValkyriCrevanTraits"/>).
    /// </summary>
    public static readonly Subrace ValkyriCrevan = new("valkyricrevan", ValkyriCrevanRace, Body(CrevanFolder, "valkyricrevanmale", true),
        Body(CrevanFolder, "valkyricrevanfemale", true) with { BustSlider = true },
        [new("valkyricrevanmale", ValkyriCrevanMaleCharacter, false), new("valkyricrevanfemale", ValkyriCrevanFemaleCharacter, true)],
        ValkyriCrevanTraits);

    /// <summary>
    /// Crab-shelled men.
    /// </summary>
    public static readonly Subrace Crabman = new("crabman", CrabmanRace, Body(CrabfolkFolder, "crabman", false),
        null, [new("crabman", CrabmanCharacter, false)],
        CrabfolkTraits);

    /// <summary>
    /// The crab people's queens (fitted to the male skeleton, so single gender as the crabmen).
    /// </summary>
    public static readonly Subrace CrabQueen = new("crabqueen", CrabQueenRace, Body(CrabfolkFolder, "crabqueen", false), null,
        [new("crabqueen", CrabQueenCharacter, false)], CrabfolkTraits);

    /// <summary>
    /// The spider crabs (male fit, single gender), with the Crabfolk's traits until their own are settled.
    /// </summary>
    public static readonly Subrace Spidercrab = new("spidercrab", SpidercrabRace, Body(CrabfolkFolder, "spidercrab", true), null,
        [new("spidercrab", SpidercrabCharacter, false)], CrabfolkTraits);

    /// <summary>
    /// The ghost crabs (male fit, single gender), with the Crabfolk's traits until their own are settled.
    /// </summary>
    public static readonly Subrace Ghostcrab = new("ghostcrab", GhostcrabRace, Body(CrabfolkFolder, "ghostcrab", true), null,
        [new("ghostcrab", GhostcrabCharacter, false)], CrabfolkTraits);

    /// <summary>
    /// The tieflings: a Scorchlander's body and head (the game's own human body, imported <c>human</c>) with a wagging spaded tail
    /// (<see cref="RaceTails"/>), a choice of horns (<see cref="RaceOptions"/>) and skin tones from red through purple and blue to near black
    /// (<see cref="RaceRecords.TieflingEditorLimits"/>); a Scorchlander's traits.
    /// </summary>
    public static readonly Subrace Tiefling = new("tiefling", TieflingRace,
        GameBody(TieflingFolder, "tieflingmale") with { Tail = new(TieflingTail, 9, new(0.600f, 0.045f, 0.994f), FromPelvis), Options = [Horns],
            EditorLimits = RaceRecords.TieflingEditorLimits, HeadParts = true },
        GameBody(TieflingFolder, "tieflingfemale") with { Tail = new(TieflingTail, 9, new(0.600f, 0.045f, 0.861f), FromPelvis), Options = [Horns],
            EditorLimits = RaceRecords.TieflingEditorLimits, HeadParts = true },
        [new("tieflingmale", TieflingMaleCharacter, false), new("tieflingfemale", TieflingFemaleCharacter, true)], TieflingTraits);

    /// <summary>
    /// Bat people: a human head and face (the Greenlander's heads, hair and face sliders) on a furred body with wing membranes along the arms,
    /// folded behind them; a Greenlander's traits.
    /// </summary>
    public static readonly Subrace Batfolk = new("batfolk", BatfolkRace, EaredBody(BatfolkFolder, "batfolkmale", true),
        EaredBody(BatfolkFolder, "batfolkfemale", false),
        [new("batfolkmale", BatfolkMaleCharacter, false), new("batfolkfemale", BatfolkFemaleCharacter, true)]);

    /// <summary>
    /// Wolf people: a human head and face (the Greenlander's heads, hair and face sliders) with the model's wolf ears on the skull, on a furred
    /// body; a Greenlander's traits.
    /// </summary>
    public static readonly Subrace Wolfkin = new("wolfkin", WolfkinRace, EaredBody(WolfkinFolder, "wolfkinmale", true),
        EaredBody(WolfkinFolder, "wolfkinfemale", true),
        [new("wolfkinmale", WolfkinMaleCharacter, false), new("wolfkinfemale", WolfkinFemaleCharacter, true)]);

    /// <summary>
    /// Scrap-built skeletal robots in a rag skirt (male fit, single gender), imported <c>rigid</c> so their ribs and joints keep their shape;
    /// a skeleton subrace (<see cref="BeepbotTraits"/>).
    /// </summary>
    public static readonly Subrace Beepbot = new("beepbot", BeepbotRace, Body(BeepbotFolder, "beepbot", true),
        null, [new("beepbot", BeepbotCharacter, false)],
        BeepbotTraits);

    /// <summary>
    /// Kat-Lon: skeletal robots with a broad, swept-back helmet head (male fit, single gender), imported <c>rigid</c> like the beepbot; a
    /// skeleton subrace (<see cref="BeepbotTraits"/>).
    /// </summary>
    public static readonly Subrace Katlon = new("katlon", KatlonRace, Body(KatlonFolder, "katlon", true),
        null, [new("katlon", KatlonCharacter, false)],
        BeepbotTraits);

    /// <summary>
    /// Chibot: slim skeletal robots with a woman's figure and looped braids (male fit, single gender), imported <c>rigid conform platetone hair</c>,
    /// the braids her hairstyle in their tan (0xFFC191, the import's tint); a skeleton subrace (<see cref="BeepbotTraits"/>).
    /// </summary>
    public static readonly Subrace Chibot = new("chibot", ChibotRace,
        Body(ChibotFolder, "chibot", true) with { PlateTone = true, Hair = new(ChibotBraids, ChibotBraidColour, 0xFFC191) },
        null, [new("chibot", ChibotCharacter, false)],
        BeepbotTraits);

    /// <summary>
    /// Cat lady: a skeletal robot with cat ears and a long rag dress (male fit, single gender), imported <c>rigid</c> like the beepbot; a
    /// skeleton subrace (<see cref="BeepbotTraits"/>).
    /// </summary>
    public static readonly Subrace Catlady = new("catlady", CatladyRace, Body(CatladyFolder, "catlady", true), null,
        [new("catlady", CatladyCharacter, false)], BeepbotTraits);

    /// <summary>
    /// Shekdom: red, bone-plated Shek with antlers and a tail, in patched shorts (the woman also a chest wrap and a braid), imported
    /// <c>palms redtone rigid conform</c> (their own weights, so the flanks don't stretch with the arms; the woman slimmed by half), so the editor's Skin Tone takes their red skin from an orange red to black; the antlers ride the head bone and the tail
    /// the pelvis. A subrace of the game's Shek (<see cref="ShekTraits"/>).
    /// </summary>
    public static readonly Subrace Shekdom = new("shekdom", ShekdomRace, RedBody(ShekdomFolder, "shekdommale"), RedBody(ShekdomFolder, "shekdomfemale"),
        [new("shekdommale", ShekdomMaleCharacter, false), new("shekdomfemale", ShekdomFemaleCharacter, true)], ShekTraits);

    /// <summary>
    /// Owl people: their own feathered, beaked heads and taloned hands and feet, imported <c>palms</c> so their hands hang palm to thigh; a
    /// Greenlander's traits.
    /// </summary>
    public static readonly Subrace Owlkind = new("owlkind", OwlkindRace, Body(OwlkindFolder, "owlkindmale", true),
        Body(OwlkindFolder, "owlkindfemale", true),
        [new("owlkindmale", OwlkindMaleCharacter, false), new("owlkindfemale", OwlkindFemaleCharacter, true)]);

    /// <summary>
    /// Fox people: their own furred, pointed-eared heads, imported <c>palms colour=&lt;high poly&gt;</c> (Meshy's rigged low poly takes its colour
    /// from the high poly), the tail riding the pelvis (<see cref="VulpanTraits"/>).
    /// </summary>
    public static readonly Subrace Vulpan = new("vulpan", VulpanRace, Body(VulpanFolder, "vulpanmale", true),
        Body(VulpanFolder, "vulpanfemale", true) with { BustSlider = true },
        [new("vulpanmale", VulpanMaleCharacter, false), new("vulpanfemale", VulpanFemaleCharacter, true)], VulpanTraits);

    /// <summary>
    /// Dusk Vulpan: the Vulpan in black fur with blue: each body is the Vulpan's mesh, normal map and part map unchanged, with the colour baked
    /// from <c>vulpanmale2.glb</c> and <c>vulpanfemale2.glb</c> (the same models recoloured).
    /// </summary>
    public static readonly Subrace DuskVulpan = new("duskvulpan", DuskVulpanRace, Body(VulpanFolder, "duskvulpanmale", true),
        Body(VulpanFolder, "duskvulpanfemale", true) with { BustSlider = true },
        [new("duskvulpanmale", DuskVulpanMaleCharacter, false), new("duskvulpanfemale", DuskVulpanFemaleCharacter, true)], VulpanTraits);

    /// <summary>
    /// Fox-bats: their own big-eared heads, the Batfolk's folded wings on their backs and a spaded tail wagging from the base of the spine
    /// (<see cref="RaceTails"/>), imported <c>palms colour=&lt;high poly&gt; attach=batwings.glb</c> (<see cref="CheroponTraits"/>).
    /// </summary>
    public static readonly Subrace Cheropon = new("cheropon", CheroponRace,
        Body(CheroponFolder, "cheroponmale", true) with { Tail = new(CheroponTail, 9, new(0.600f, 0.045f, 1.098f), FromPelvis) },
        Body(CheroponFolder, "cheroponfemale", true) with { BustSlider = true, Tail = new(CheroponTail, 9, new(0.600f, 0.045f, 1.120f), FromPelvis) },
        [new("cheroponmale", CheroponMaleCharacter, false), new("cheroponfemale", CheroponFemaleCharacter, true)], CheroponTraits);

    /// <summary>
    /// Shark people: their own shark heads and dorsal fins, the man heavily muscled, imported <c>palms bulky colour=&lt;high poly&gt;</c> so their
    /// bulk is pulled under the clothing (<see cref="LeviathanTraits"/>); his lean body <c>kenshiraces_leviathanmale2</c> ships beside him.
    /// </summary>
    public static readonly Subrace Leviathan = new("leviathan", LeviathanRace, Body(LeviathanFolder, "leviathanmale", true),
        Body(LeviathanFolder, "leviathanfemale", true) with { BustSlider = true },
        [new("leviathanmale", LeviathanMaleCharacter, false), new("leviathanfemale", LeviathanFemaleCharacter, true)], LeviathanTraits);

    /// <summary>
    /// Rat people with their own heads, round ears and a long bare tail that rides the pelvis (it may poke through armour), imported <c>palms
    /// colour=&lt;high poly&gt;</c> (male fit, single gender, <see cref="ScavmenTraits"/>).
    /// </summary>
    public static readonly Subrace Scavmen = new("scavmen", ScavmenRace, Body(ScavmenFolder, "scavmen", true), null,
        [new("scavmen", ScavmenCharacter, false)], ScavmenTraits);

    /// <summary>
    /// Squid people: born swimmers, curious and deft with medicine, technology, crafting and above all locks, and braced against a wall their
    /// many limbs make them fine turret gunners (the wall-mounted harpoons). Weapons made for human fingers and running on land come hard to them.
    /// Soft limbs (80 hit points; the head 100, the body 120) and a slow hunger (0.7 of the Greenlander's). No head gear, as no hat fits on the
    /// mantle.
    /// </summary>
    public static readonly RaceTraits InkolTraits = new(
        [
            StatsEnumerated.Swimming, StatsEnumerated.Medic, StatsEnumerated.Science, StatsEnumerated.Engineering, StatsEnumerated.Robotics,
            StatsEnumerated.SmithingWeapon, StatsEnumerated.SmithingArmour, StatsEnumerated.SmithingBow, StatsEnumerated.Lockpicking,
            StatsEnumerated.Turrets,
        ],
        [
            StatsEnumerated.Athletics, StatsEnumerated.Katanas, StatsEnumerated.Sabres, StatsEnumerated.Hackers, StatsEnumerated.HeavyWeapons,
            StatsEnumerated.Blunt, StatsEnumerated.Polearms, StatsEnumerated.Crossbows,
        ])
    {
        Health = new PartHealth(Head: 100, Chest: 120, Stomach: 120, Arms: 80, Legs: 80),
        Hunger = 0.7f,
        NoHats = true,
    };

    /// <summary>
    /// Squid people whose tall mantle stands on the neck, tentacles hanging over the chest, from Meshy's reduced rig (Blendshi's docs/races.md
    /// "Reduced rigs"), imported <c>colour=&lt;high poly&gt;</c> (male fit, single gender, <see cref="InkolTraits"/>).
    /// </summary>
    public static readonly Subrace Inkol = new("inkol", InkolRace, Body(InkolFolder, "inkol", true), null,
        [new("inkol", InkolCharacter, false)], InkolTraits);

    /// <summary>
    /// The Lagoviera, rabbit people of the deep forests: strong and sharp-eyed, at home with heavy weapons, crossbows, the farm and hard labour;
    /// clumsy with the other weapons, poor swimmers, cooks and crafters. Of head gear only what leaves their tall ears free, as the Vulpan. The
    /// Scorchlander subrace (<see cref="ScorchBunny"/>) takes the same aptitudes on the Scorchlander's body.
    /// </summary>
    public static readonly RaceTraits BunnyTraits = new(
        [
            StatsEnumerated.Strength, StatsEnumerated.Perception, StatsEnumerated.HeavyWeapons, StatsEnumerated.Crossbows,
            StatsEnumerated.Farming, StatsEnumerated.Labouring,
        ],
        [
            StatsEnumerated.Katanas, StatsEnumerated.Sabres, StatsEnumerated.Hackers, StatsEnumerated.Blunt, StatsEnumerated.Polearms,
            StatsEnumerated.Swimming, StatsEnumerated.Cooking, StatsEnumerated.SmithingWeapon, StatsEnumerated.SmithingArmour,
            StatsEnumerated.SmithingBow,
        ]) { HatsOnly = VulpanTraits.HatsOnly };

    /// <summary>
    /// The colour of the bunny ears' fur (docs/kenshi-races.md "Colours"): the ears are the first part of the human body's strip
    /// (<c>attach=bunnyears.glb</c>, the 512 square tile at the top right of the 2560 by 2048 texture), whose fur sits in the tile's middle round
    /// its centre and whose pink lining in its corner, out of the disk. Untinted, the fur is the model's white.
    /// </summary>
    static readonly RaceColour EarColour = new("ears", ModText.Mark("Ear colour"), new(0.9f, 0.125f), 0.09f, new(0.08f, 0.07f, 0.88f));

    /// <summary>
    /// One of the bunny bodies: the game's human body with the human ears taken off and the bunny ears on the skull, imported
    /// <c>human earless attach=bunnyears.glb</c>.
    /// </summary>
    static RaceBody BunnyBody(string name) => GameBody(BunnyFolder, name) with { Colours = [EarColour], HeadParts = true };

    /// <summary>
    /// The bunny bodies, which both bunny subraces wear.
    /// </summary>
    static readonly RaceBody BunnyMale = BunnyBody("bunnymale"), BunnyFemale = BunnyBody("bunnyfemale");

    /// <summary>
    /// The Lagoviera, rabbit people on a Greenlander's body and head, the human ears taken off for long rabbit ears whose fur the editor colours.
    /// </summary>
    public static readonly Subrace Bunny = new("lagoviera", BunnyRace, BunnyMale, BunnyFemale,
        [new("bunnymale", BunnyMaleCharacter, false), new("bunnyfemale", BunnyFemaleCharacter, true)], BunnyTraits);

    /// <summary>
    /// The Scorchlander Lagoviera: the same bodies and aptitudes as <see cref="Bunny"/> on the Scorchlander's model (its heads, skin tones,
    /// strength and sight).
    /// </summary>
    public static readonly Subrace ScorchBunny = new("scorchlagoviera", ScorchBunnyRace, BunnyMale, BunnyFemale,
        [new("scorchbunnymale", ScorchBunnyMaleCharacter, false), new("scorchbunnyfemale", ScorchBunnyFemaleCharacter, true)],
        BunnyTraits with { Model = RaceModel.Scorchlander });

    /// <summary>The Moonfang pack folder.</summary>
    public const string MoonfangFolder = "KenshiRacesMoonfang";

    /// <summary>The Moonfang race record.</summary>
    public const string MoonfangRace = "84-" + FileName;

    const string MoonfangEditor = @".\mods\KenshiRacesMoonfang\items\races\kenshiraces_editor_moonfang.xml";
    const string MoonfangTail = "kenshiraces_moonfangtail";

    /// <summary>Pack hunters of the Cannibal Plains.</summary>
    public static readonly Subrace Moonfang = new("moonfang", MoonfangRace,
        Body(MoonfangFolder, "moonfangmale", true) with
        {
            EditorLimits = MoonfangEditor, Tail = new(MoonfangTail, 9, new(-0.460f, 0.045f, 1.265f), FromPelvis),
        },
        Body(MoonfangFolder, "moonfangfemale", true) with
        {
            EditorLimits = MoonfangEditor, Tail = new(MoonfangTail, 9, new(0f, 0.045f, 0.911f), FromPelvis),
        },
        [new("moonfangmale", "85-" + FileName, false), new("moonfangfemale", "86-" + FileName, true)],
        new([StatsEnumerated.Thieving, StatsEnumerated.Assassination, StatsEnumerated.Athletics, StatsEnumerated.Lockpicking, StatsEnumerated.Blunt],
            [StatsEnumerated.Farming, StatsEnumerated.Cooking, StatsEnumerated.Crossbows, StatsEnumerated.Turrets])
        { NoHats = true, NoShoes = true });

    /// <summary>The Moonfang editor group and release pack.</summary>
    public static readonly RaceGroup MoonfangRaces = new(ModText.Mark("Moonfang"), "87-" + FileName, [Moonfang]);

    /// <summary>
    /// The character editor's races.
    /// </summary>
    public static readonly RaceGroup LeomaRaces = new(ModText.Mark("Leoma"), LeomaGroup, [Leoma]),
        CrevanRaces = new(ModText.Mark("Crevan"), CrevanGroup, [Crevan, MidnightCrevan, ValkyriCrevan]),
        Crabfolk = new(ModText.Mark("Crabfolk"), CrabfolkGroup, [Crabman, CrabQueen, Spidercrab, Ghostcrab]),
        TieflingRaces = new(ModText.Mark("Tiefling"), TieflingGroup, [Tiefling]), BatfolkRaces = new(ModText.Mark("Batfolk"), BatfolkGroup, [Batfolk]),
        WolfkinRaces = new(ModText.Mark("Wolfkin"), WolfkinGroup, [Wolfkin]),
        SkeletonRaces = new("Skeleton", SkeletonGroup, [Beepbot, Katlon, Chibot, Catlady], Existing: true),
        OwlkindRaces = new(ModText.Mark("Owlkind"), OwlkindGroup, [Owlkind]),
        VulpanRaces = new(ModText.Mark("Vulpan"), VulpanGroup, [Vulpan, DuskVulpan]),
        CheroponRaces = new(ModText.Mark("Cheropon"), CheroponGroup, [Cheropon]),
        LeviathanRaces = new(ModText.Mark("Leviathan"), LeviathanGroup, [Leviathan]),
        ScavmenRaces = new(ModText.Mark("Scavmen"), ScavmenGroup, [Scavmen]),
        InkolRaces = new(ModText.Mark("Inkol"), InkolGroup, [Inkol]),
        BunnyRaces = new(ModText.Mark("Lagoviera"), BunnyGroup, [Bunny, ScorchBunny]),
        ShekRaces = new("Shek", ShekGroup, [Shekdom], Existing: true);

    /// <summary>
    /// What each Skeleton subrace's pack adds: the subrace, joined to the game's Skeleton. The Shekdom's pack adds <see cref="ShekRaces"/>.
    /// </summary>
    public static readonly RaceGroup BeepbotRaces = new("Skeleton", SkeletonGroup, [Beepbot], Existing: true),
        KatlonRaces = new("Skeleton", SkeletonGroup, [Katlon], Existing: true),
        ChibotRaces = new("Skeleton", SkeletonGroup, [Chibot], Existing: true),
        CatladyRaces = new("Skeleton", SkeletonGroup, [Catlady], Existing: true);

    /// <summary>
    /// What each race pack adds (<see cref="RacePack.Add"/>), in the order of <see cref="Groups"/>: a race of the editor whole, and each
    /// subrace of a game race on its own.
    /// </summary>
    public static IReadOnlyList<RaceGroup> Packs { get; } = [LeomaRaces, CrevanRaces, Crabfolk, TieflingRaces, BatfolkRaces, WolfkinRaces,
        BeepbotRaces, KatlonRaces, ChibotRaces, CatladyRaces, OwlkindRaces, ShekRaces, VulpanRaces,
        CheroponRaces, LeviathanRaces, ScavmenRaces, MoonfangRaces, InkolRaces, BunnyRaces];

    /// <summary>
    /// Every race of the mod, in the editor's order.
    /// </summary>
    public static IReadOnlyList<RaceGroup> Groups { get; } = [LeomaRaces, CrevanRaces, Crabfolk, TieflingRaces, BatfolkRaces, WolfkinRaces,
        SkeletonRaces, OwlkindRaces, ShekRaces, VulpanRaces, CheroponRaces,
        LeviathanRaces, ScavmenRaces, MoonfangRaces, InkolRaces, BunnyRaces];

    /// <summary>
    /// Every subrace of the mod.
    /// </summary>
    public static IReadOnlyList<Subrace> All { get; } = [.. Groups.SelectMany(g => g.Subraces)];

    /// <summary>
    /// One of the races' bodies: its files are <c>kenshiraces_&lt;name&gt;*</c> in its pack's folder.
    /// </summary>
    static RaceBody Body(string folder, string name, bool normalMap) => new(folder, "kenshiraces_" + name, normalMap);

    /// <summary>
    /// One of the races' bodies wearing the human head (<see cref="RaceBody.HumanHead"/>).
    /// </summary>
    static RaceBody HeadedBody(string folder, string name, bool normalMap) => Body(folder, name, normalMap) with { HumanHead = true };

    /// <summary>
    /// One of the races' bodies with a human head and the wolf ears on its skull, which hats hide (<see cref="RaceBody.HeadParts"/>).
    /// </summary>
    static RaceBody EaredBody(string folder, string name, bool normalMap) => HeadedBody(folder, name, normalMap) with { HeadParts = true };

    /// <summary>
    /// One of the races' bodies, with a normal map, whose red skin takes the editor's skin tone (<see cref="RaceBody.RedTone"/>).
    /// </summary>
    static RaceBody RedBody(string folder, string name) => Body(folder, name, true) with { RedTone = true };

    /// <summary>
    /// The game's own human body with parts merged into it, wearing the human head (<see cref="RaceBody.GameBody"/>).
    /// </summary>
    static RaceBody GameBody(string folder, string name) => HeadedBody(folder, name, true) with { GameBody = true };
}
