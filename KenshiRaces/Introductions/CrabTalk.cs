using GutenStructure.Localisation;

namespace KenshiRaces.Introductions;

/// <summary>
/// What Marlo and Husbandry's Beastmaster of Mourn say when both mods are loaded (docs/kenshi-races.md "Marlo and the Beastmaster"): the
/// conversations of their walks round Mourn, where neither is sure whether the other means a crab or a crab person (Marlo's friend Pinchwell is
/// Crabfolk), and the lines each says about the other to a player character nearby, wherever the two of them are.
/// </summary>
static class CrabTalk
{
    /// <summary>
    /// The conversations of a walk, each a list of turns: true when Marlo speaks, false when the Beastmaster does. A walk takes the next one.
    /// </summary>
    public static readonly IReadOnlyList<IReadOnlyList<(bool Marlo, string Text)>> Walks =
    [
        [
            (true, ModText.Mark("Fine day for a walk. I spent the whole morning with my crab, you know.")),
            (false, ModText.Mark("Good. A crab needs its keeper near. Did it eat?")),
            (true, ModText.Mark("Half my dried fish. Then he told me a story about the coast.")),
            (false, ModText.Mark("This one has never heard a crab tell a story.")),
            (true, ModText.Mark("Then you've never sat with the right crab. Pinchwell could talk the shell off a turtle.")),
            (false, ModText.Mark("Pinchwell. A strong name. Does it pull a cart?")),
            (true, ModText.Mark("I'd never ask him to. He'd want paying.")),
            (false, ModText.Mark("This one does not pay crabs. This one feeds them.")),
            (true, ModText.Mark("Then you and Pinchwell would not get on at all.")),
        ],
        [
            (false, ModText.Mark("The male crab in the pen cracked his shell on the fence.")),
            (true, ModText.Mark("Oh no. Pinchwell did the same last winter. Walked straight into a door frame.")),
            (false, ModText.Mark("Soft-skins keep crabs in their houses?")),
            (true, ModText.Mark("Where else would he sleep? He pays his own rent.")),
            (false, ModText.Mark("This one rubs grease into the crack. Then the crab stops biting.")),
            (true, ModText.Mark("Grease. I'll tell him. He's terrible at looking after himself.")),
            (false, ModText.Mark("Do not tell the crab. Just do it. Crabs do not listen.")),
            (true, ModText.Mark("Now that's unkind. He doesn't listen, I'll grant you, but he can hear every word.")),
        ],
        [
            (true, ModText.Mark("What do you feed yours? Mine eats better than I do.")),
            (false, ModText.Mark("Raw meat. Bones. Whatever the Hive does not want.")),
            (true, ModText.Mark("Raw? Mine wants his fish cooked or he sulks for a week.")),
            (false, ModText.Mark("A sulking crab. This one would strike the shell until it stopped.")),
            (true, ModText.Mark("Strike him? He'd strike you back. He carries a club.")),
            (false, ModText.Mark("Crabs do not carry clubs.")),
            (true, ModText.Mark("Mine does. A big iron one. He calls it Supper.")),
            (false, ModText.Mark("This one will look at the crabs in the pen again tonight.")),
        ],
        [
            (false, ModText.Mark("This one put a male and a female crab together. Soon there will be young.")),
            (true, ModText.Mark("That's lovely. Pinchwell's sister just had a little one too.")),
            (false, ModText.Mark("How many eggs?")),
            (true, ModText.Mark("Eggs? I don't think I'd ask her that.")),
            (false, ModText.Mark("A good female lays many. Most are eaten.")),
            (true, ModText.Mark("Eaten! By who?")),
            (false, ModText.Mark("Other crabs. Birds. This one, in a lean season.")),
            (true, ModText.Mark("I'm going to forget you said that. And you are never meeting her.")),
        ],
        [
            (true, ModText.Mark("I like your armour. That's crab shell, isn't it?")),
            (false, ModText.Mark("Crab armour. The best this one could find.")),
            (true, ModText.Mark("Doesn't it bother you? Wearing a crab, I mean.")),
            (false, ModText.Mark("No. The crab was not using it any more.")),
            (true, ModText.Mark("I'd keep that to yourself around Pinchwell. He's touchy about his shell.")),
            (false, ModText.Mark("This one could sell him a better one.")),
            (true, ModText.Mark("I don't think he'd want one that somebody else has worn.")),
            (false, ModText.Mark("Soft-skins are strange about crabs.")),
        ],
        [
            (true, ModText.Mark("Pinchwell beat a garru in a race once. Down the whole beach and back.")),
            (false, ModText.Mark("A crab is slow. A garru is fast. You lie.")),
            (true, ModText.Mark("He cheated. Rode a raft for half of it.")),
            (false, ModText.Mark("Crabs do not ride rafts.")),
            (true, ModText.Mark("Well, he can't swim, so what else was he going to do?")),
            (false, ModText.Mark("The crabs in the pen swim. Badly.")),
            (true, ModText.Mark("There, you see? They've got something in common.")),
            (false, ModText.Mark("Soft-skin. Is your crab a person?")),
            (true, ModText.Mark("Of course he's a person. What did you think we were talking about all this time?")),
            (false, ModText.Mark("This one does not know any more.")),
        ],
    ];

    /// <summary>
    /// Marlo about the Beastmaster, while Marlo is far from Mourn (in Black Scratch's bar).
    /// </summary>
    public static readonly IReadOnlyList<string> MarloAbout =
    [
        ModText.Mark("There's a hiver in Mourn who sells crabs. We still can't agree on what a crab is."),
        ModText.Mark("If you're ever in Mourn, say hello to the Beastmaster for me. Don't let him near Pinchwell."),
        ModText.Mark("The Beastmaster in Mourn told me crabs can't talk. I've known him three years and I still think he's joking."),
        ModText.Mark("I owe a hiver in Mourn a drink. He owes me an apology."),
        ModText.Mark("Best beast breaker in the south, the Beastmaster of Mourn. Terrible listener, mind."),
    ];

    /// <summary>
    /// Marlo about the Beastmaster, while both are in Mourn.
    /// </summary>
    public static readonly IReadOnlyList<string> MarloNear =
    [
        ModText.Mark("The Beastmaster and I are going for a walk later. He doesn't know it yet."),
        ModText.Mark("That hiver in the bar is the only one in Mourn who listens to my stories. He just doesn't believe a word of them."),
        ModText.Mark("I keep asking the Beastmaster to meet Pinchwell. He keeps asking how heavy he is."),
    ];

    /// <summary>
    /// The Beastmaster about Marlo, while Marlo is far from Mourn.
    /// </summary>
    public static readonly IReadOnlyList<string> BeastmasterAbout =
    [
        ModText.Mark("There is a soft-skin in Black Scratch who talks to his crab. This one worries for him."),
        ModText.Mark("The Far-Walker owes this one a crab. Or the crab owes this one. This one is not sure."),
        ModText.Mark("Soft-skin. If you see the old walker in Black Scratch, tell him to grease the shell."),
        ModText.Mark("The Far-Walker says his crab pays rent. This one has many crabs. None pay rent."),
    ];

    /// <summary>
    /// The Beastmaster about Marlo, while both are in Mourn.
    /// </summary>
    public static readonly IReadOnlyList<string> BeastmasterNear =
    [
        ModText.Mark("The old walker stands in the square all day. He says he waits for a friend. This one thinks the friend is a crab."),
        ModText.Mark("The walker wants this one to meet his crab. This one will bring a pole."),
        ModText.Mark("The Far-Walker talks more than any beast in the pen. He is easier to feed."),
    ];
}
