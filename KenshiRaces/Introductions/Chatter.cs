using GutenStructure.Localisation;
using Meitou.Simulation;
using Meitou.Simulation.Dialogue;
using Meitou.Simulation.Factions;

namespace KenshiRaces.Introductions;

/// <summary>
/// What Marlo and Husbandry's Beastmaster say about each other while both mods are loaded (docs/kenshi-races.md "Marlo and the Beastmaster"):
/// each, standing idle and free with a player character within <see cref="Hearing"/>, says his next line about the other (<see cref="CrabTalk"/>,
/// the "near" lines when Marlo lives in Mourn too), at most once every <see cref="Gap"/> game hours. Display only, not saved. Serial steps only.
/// </summary>
sealed class Chatter
{
    /// <summary>
    /// How near a player character must stand to hear, in game units.
    /// </summary>
    const float Hearing = 60;

    /// <summary>
    /// Game hours between one speaker's lines.
    /// </summary>
    const double Gap = 1.5;

    /// <summary>
    /// When Marlo and the Beastmaster may next speak, in game hours.
    /// </summary>
    double _marloNext, _beastNext;

    /// <summary>
    /// The lines each has said, which picks the next.
    /// </summary>
    int _marloSaid, _beastSaid;

    /// <summary>
    /// One check: Marlo (<paramref name="marlo"/>, when loaded) and the Beastmaster (when loaded) each say a line about the other to a player
    /// character nearby. Nothing while Husbandry is not loaded (<paramref name="husbandry"/>) or a walk is under way.
    /// </summary>
    public void Run(World world, int? marlo, bool mourn, bool husbandry, bool walking)
    {
        if (!husbandry || walking) return;

        var marloLines = mourn ? CrabTalk.MarloNear : CrabTalk.MarloAbout;
        if (marlo is { } m && Says(world, m, ref _marloNext, marloLines, ref _marloSaid)) return;

        var beastLines = mourn ? CrabTalk.BeastmasterNear : CrabTalk.BeastmasterAbout;
        if (HusbandryLink.Find(world) is { } b) Says(world, b, ref _beastNext, beastLines, ref _beastSaid);
    }

    /// <summary>
    /// Says the next of <paramref name="lines"/> (<paramref name="said"/> counts them) over <paramref name="speaker"/> when it is time, he stands
    /// idle and free, and a player character stands within <see cref="Hearing"/>; returns whether he said it.
    /// </summary>
    static bool Says(World world, int speaker, ref double next, IReadOnlyList<string> lines, ref int said)
    {
        if (world.GameHours < next || !Placing.Idle(world, speaker, world.Characters.Cold(speaker)!) || !Heard(world, speaker)) return false;
        if (world.Systems.OfType<DialogueSystem>().FirstOrDefault() is not { } dialogue) return false;

        var options = new SpeechOptions { OnlyWhenFree = true, Logged = true };
        if (!dialogue.Say(world, world.Characters.IdOf(speaker), ModText.Get(lines[said % lines.Count]), options)) return false;

        next = world.GameHours + Gap;
        said++;
        return true;
    }

    /// <summary>
    /// Whether a living player character, not an animal, stands within <see cref="Hearing"/> of <paramref name="speaker"/>.
    /// </summary>
    static bool Heard(World world, int speaker)
    {
        var table = world.Characters;
        var at = table.Next[speaker].Position;
        for (int s = 0; s < table.HighWater; s++)
        {
            if (!table.Next[s].Alive || table.Cold(s) is not { IsPlayer: true, Medical.Dead: false } c || SquadRegistry.IsAnimal(c)) continue;
            if (Placing.Flat(table.Next[s].Position, at) <= Hearing) return true;
        }

        return false;
    }
}
