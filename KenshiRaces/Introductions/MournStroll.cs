using System.Numerics;
using GutenStructure.Localisation;
using Meitou.Simulation;
using Meitou.Simulation.Bodies;
using Meitou.Simulation.Dialogue;

namespace KenshiRaces.Introductions;

/// <summary>
/// Marlo's walks with Husbandry's Beastmaster while Marlo lives in Mourn (docs/kenshi-races.md "Marlo and the Beastmaster"): every
/// <see cref="Interval"/> game hours, when both stand idle, Marlo walks to the Beastmaster in the bar, the two walk to the town square and back to
/// the bar talking about crabs (<see cref="CrabTalk.Walks"/>, the next conversation each walk), and Marlo walks home to the square. While they walk the
/// Beastmaster's platoon carries Husbandry's away tag, so Husbandry does not take him back. Saved: the walks made and when the next may start
/// (<see cref="Write"/>); a load ends a walk under way and takes the tag off. Serial steps only.
/// </summary>
sealed class MournStroll(string modId)
{
    /// <summary>
    /// Where a walk stands.
    /// </summary>
    public enum Phase : byte
    {
        /// <summary>
        /// No walk.
        /// </summary>
        None,

        /// <summary>
        /// Marlo walks to the Beastmaster in the bar.
        /// </summary>
        Fetch,

        /// <summary>
        /// The two walk to the square.
        /// </summary>
        Out,

        /// <summary>
        /// The two walk back to the bar.
        /// </summary>
        Back,
    }

    #region Walking

    /// <summary>
    /// Game hours a walk may take before it is given up, and the shortest wait between walks (a hash adds up to 6 more).
    /// </summary>
    const double MaxHours = 2.5, Interval = 6;

    /// <summary>
    /// How near a point counts as there, and how far beside the Beastmaster Marlo walks, in game units.
    /// </summary>
    const float Reach = 25, Beside = 10;

    /// <summary>
    /// Where the walk stands.
    /// </summary>
    public Phase Now { get; private set; }

    /// <summary>
    /// When the next walk may start, in game hours; NaN until the first check.
    /// </summary>
    public double Next { get; private set; } = double.NaN;

    /// <summary>
    /// The walks made, which picks the next conversation.
    /// </summary>
    public int Walks { get; private set; }

    /// <summary>
    /// When the walk began, in game hours.
    /// </summary>
    double _since;

    /// <summary>
    /// The Beastmaster's spot in the bar, where he stood when the walk began.
    /// </summary>
    Vector3 _bar;

    /// <summary>
    /// One check of Marlo (<paramref name="marlo"/>, loaded) at home by <paramref name="square"/>: starts, moves on or ends a walk; returns whether
    /// one is under way (his keeper then leaves him be). Nothing while he lives elsewhere (<paramref name="mourn"/> false) or Husbandry's
    /// Beastmaster is not loaded and alive.
    /// </summary>
    public bool Run(World world, int marlo, Vector3 square, bool mourn)
    {
        int? beast = mourn ? HusbandryLink.Find(world) : null;
        if (beast is not { } b)
        {
            if (Now != Phase.None) End(world);
            return false;
        }

        if (Now == Phase.None) return Start(world, marlo, b);
        if (GivenUp(world, marlo, b))
        {
            End(world);
            return false;
        }

        Step(world, marlo, b, square);
        return Now != Phase.None;
    }

    /// <summary>
    /// Starts a walk when it is time and both stand idle: Marlo sets out for the Beastmaster. Takes off an away tag a loaded save left.
    /// </summary>
    bool Start(World world, int marlo, int beast)
    {
        LetGo(world);
        if (double.IsNaN(Next)) Next = world.GameHours + Wait(Walks);
        if (world.GameHours < Next || !Free(world, marlo) || !Free(world, beast)) return false;

        Now = Phase.Fetch;
        _since = world.GameHours;
        _bar = world.Characters.Next[beast].Position;
        Placing.Walk(world, marlo, _bar);
        return true;
    }

    /// <summary>
    /// Whether the walk is given up: too long, or either of them is fighting or down.
    /// </summary>
    bool GivenUp(World world, int marlo, int beast) =>
        world.GameHours - _since > MaxHours || Busy(world, marlo) || Busy(world, beast);

    /// <summary>
    /// Moves the walk on: at the Beastmaster the two set out for the square talking, at the square they turn back, at the bar it ends. Either of
    /// them standing idle short of the point is walked on.
    /// </summary>
    void Step(World world, int marlo, int beast, Vector3 square)
    {
        switch (Now)
        {
            case Phase.Fetch when Near(world, marlo, _bar):
                SetOut(world, marlo, beast, square);
                return;
            case Phase.Fetch:
                Keep(world, marlo, _bar);
                return;
            case Phase.Out when Near(world, marlo, Aside(square)) && Near(world, beast, square):
                Now = Phase.Back;
                Placing.Walk(world, beast, _bar);
                Placing.Walk(world, marlo, Aside(_bar));
                return;
            case Phase.Out:
                Keep(world, beast, square);
                Keep(world, marlo, Aside(square));
                return;
            case Phase.Back when Near(world, beast, _bar):
                End(world);
                Placing.Walk(world, marlo, square);
                return;
            case Phase.Back:
                Keep(world, beast, _bar);
                Keep(world, marlo, Aside(_bar));
                return;
        }
    }

    /// <summary>
    /// The two set out for the square: the Beastmaster is tagged away from the bar, both walk and the next conversation starts.
    /// </summary>
    void SetOut(World world, int marlo, int beast, Vector3 square)
    {
        if (HusbandryLink.Platoon(world) is { } platoon) platoon.ModTags[modId] = HusbandryLink.AwayTag;
        Now = Phase.Out;
        Placing.Walk(world, beast, square);
        Placing.Walk(world, marlo, Aside(square));
        Talk(world, marlo, beast, Walks);
    }

    /// <summary>
    /// Ends the walk: the Beastmaster's tag comes off, the next walk is set, and Marlo's keeper walks him home.
    /// </summary>
    void End(World world)
    {
        LetGo(world);
        Now = Phase.None;
        Walks++;
        Next = world.GameHours + Wait(Walks);
    }

    /// <summary>
    /// Takes this mod's away tag off the Beastmaster's platoon.
    /// </summary>
    void LetGo(World world)
    {
        if (HusbandryLink.Platoon(world) is { } platoon && platoon.ModTags.GetValueOrDefault(modId) == HusbandryLink.AwayTag)
            platoon.ModTags.Remove(modId);
    }

    /// <summary>
    /// Game hours until walk <paramref name="walk"/>: <see cref="Interval"/> plus 0 to 6 by a hash of its number.
    /// </summary>
    internal static double Wait(int walk) => Interval + (double)(Rng.StableHash($"kenshi races stroll {walk}") % 7);

    /// <summary>
    /// A point <see cref="Beside"/> units east of <paramref name="at"/>, where Marlo walks beside the Beastmaster.
    /// </summary>
    static Vector3 Aside(Vector3 at) => at + new Vector3(Beside, 0, 0);

    /// <summary>
    /// Walks a character to a point when it stands idle short of it.
    /// </summary>
    static void Keep(World world, int slot, Vector3 point)
    {
        if (!Near(world, slot, point) && Placing.Idle(world, slot, world.Characters.Cold(slot)!)) Placing.Walk(world, slot, point);
    }

    /// <summary>
    /// Whether a character stands within <see cref="Reach"/> of a point.
    /// </summary>
    static bool Near(World world, int slot, Vector3 point) => Placing.Flat(world.Characters.Next[slot].Position, point) <= Reach;

    /// <summary>
    /// Whether a character stands idle and able.
    /// </summary>
    static bool Free(World world, int slot) => Placing.Idle(world, slot, world.Characters.Cold(slot)!);

    /// <summary>
    /// Whether a character is fighting or down.
    /// </summary>
    static bool Busy(World world, int slot)
    {
        var cold = world.Characters.Cold(slot)!;
        return cold.InCombat || CharacterFacts.Down(cold);
    }

    /// <summary>
    /// Writes the walks made and when the next may start; a walk under way is not saved.
    /// </summary>
    public void Write(BinaryWriter w)
    {
        w.Write(Walks);
        w.Write(Next);
    }

    /// <summary>
    /// Reads what <see cref="Write"/> wrote.
    /// </summary>
    public void Read(BinaryReader r)
    {
        Walks = r.ReadInt32();
        Next = r.ReadDouble();
    }

    #endregion

    #region Talking

    /// <summary>
    /// Game seconds between lines of a conversation, and how long a line waits for a speaker held by something else.
    /// </summary>
    const float Pause = 1.5f, WaitSeconds = 6;

    /// <summary>
    /// Starts conversation <paramref name="walk"/> (modulo their number) between the two as a speech chain, each turning to the other; a line
    /// its speaker cannot say is skipped.
    /// </summary>
    static void Talk(World world, int marlo, int beast, int walk)
    {
        if (world.Systems.OfType<DialogueSystem>().FirstOrDefault() is not { } dialogue) return;

        var table = world.Characters;
        CharacterId m = table.IdOf(marlo), b = table.IdOf(beast);
        var turns = Conversation(walk)
            .Select(t => new SpeechTurn(t.Marlo ? m : b, ModText.Get(t.Text))
            {
                Options = new SpeechOptions { Facing = t.Marlo ? b : m, Logged = true },
                PauseAfter = Pause,
            })
            .ToList();
        dialogue.StartChain(world, turns, new SpeechChainOptions { OnDropout = SpeechChainDropout.Skip, WaitSeconds = WaitSeconds });
    }

    /// <summary>
    /// The conversation of walk <paramref name="walk"/>: <see cref="CrabTalk.Walks"/> in turn.
    /// </summary>
    internal static IReadOnlyList<(bool Marlo, string Text)> Conversation(int walk) => CrabTalk.Walks[walk % CrabTalk.Walks.Count];

    #endregion
}
