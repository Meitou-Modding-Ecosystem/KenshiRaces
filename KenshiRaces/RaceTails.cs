using System.Numerics;
using Meitou.Modding;
using Meitou.Simulation;

namespace KenshiRaces;

/// <summary>
/// Wagging tails (docs/kenshi-races.md "Tails"): every character of a subrace whose body has a <see cref="RaceBody.Tail"/> wears it on its pelvis
/// as a bone mesh (engine docs/modding.md "Bone meshes"), swung from side to side about its base while the pose swapped in curls the rest of it
/// a quarter swing behind, so the tip lags like a whip; a dead or unconscious character's hangs still. A race pack calls <see cref="Add"/> from its
/// <c>Initialize</c>; display only, nothing saved.
/// </summary>
public static class RaceTails
{
    /// <summary>
    /// The bone mesh key the tails use.
    /// </summary>
    public const string Key = "kenshi.races.tail";

    /// <summary>
    /// The wag's rate (swings there and back per second of game time).
    /// </summary>
    public const float Frequency = 0.8f;

    /// <summary>
    /// How far the base swings either way (radians, 10 degrees).
    /// </summary>
    public const float Swing = 10 * MathF.PI / 180;

    /// <summary>
    /// Registers the wag for those of <paramref name="subraces"/> whose bodies have tails and whose RACE is loaded; nothing when none has.
    /// </summary>
    public static void Add(ModContext c, IEnumerable<Subrace> subraces)
    {
        var tails = subraces
            .Where(s => (s.Male?.Tail ?? s.Female?.Tail) is not null && c.Data.Find(s.RaceId) is not null)
            .ToDictionary(s => s.RaceId, s => (Male: s.Body(false).Tail, Female: s.Body(true).Tail), StringComparer.Ordinal);
        if (tails.Count > 0) c.AddSystem("tails", _ => new TailWag(tails), SystemAnchor.End);
    }

    /// <summary>
    /// The pose and base turn of a tail at <paramref name="seconds"/> of game time: the base swings by <see cref="Swing"/> at
    /// <see cref="Frequency"/>, offset by <paramref name="phase"/> (radians, so tails nearby don't wag in step), and the pose's bend follows a
    /// quarter swing behind; the middle pose and no turn when <paramref name="still"/>.
    /// </summary>
    public static (int Step, Quaternion Turn) Wag(RaceTail tail, double seconds, float phase, bool still)
    {
        int middle = (tail.Steps - 1) / 2;
        if (still) return (middle, Quaternion.Identity);

        double angle = 2 * Math.PI * Frequency * seconds + phase;
        float bend = (float)Math.Sin(angle - Math.PI / 2);
        int step = (int)MathF.Round((bend + 1) / 2 * (tail.Steps - 1));
        var turn = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, Swing * (float)Math.Sin(angle));
        return (step, turn);
    }

    /// <summary>
    /// The bone mesh that shows <paramref name="tail"/> in pose <paramref name="step"/>, its base turned by <paramref name="turn"/> in the body's
    /// axes.
    /// </summary>
    public static BoneMesh Mesh(RaceTail tail, int step, Quaternion turn) =>
        new(Key, tail.Mesh(step), RaceTail.Bone, tail.Offset, Quaternion.Normalize(tail.Rotation * turn));
}

/// <summary>
/// Hangs and wags the tails of the characters of the races in its table (<see cref="RaceTails"/>), each tick in the serial world step.
/// </summary>
sealed class TailWag(Dictionary<string, (RaceTail? Male, RaceTail? Female)> tails) : ITickSystem
{
    /// <summary>
    /// Radians between neighbouring slots' wags (the golden angle), so a squad's tails swing out of step.
    /// </summary>
    const float SlotPhase = 2.39996f;

    public void SlowWorld(World world)
    {
        double seconds = world.Tick * (double)world.Settings.TickSeconds;
        var table = world.Characters;
        var next = table.Next;
        for (int slot = 0; slot < next.Length; slot++)
        {
            if (!next[slot].Alive || table.Cold(slot) is not { } cold) continue;
            if (cold.Race?.StringId is not { } race || !tails.TryGetValue(race, out var pair)) continue;
            if ((cold.Appearance?.Female == true ? pair.Female : pair.Male) is not { } tail) continue;

            bool still = cold.Medical is { } medical && (medical.Dead || medical.Unconscious);
            var (step, turn) = RaceTails.Wag(tail, seconds, slot * SlotPhase, still);
            cold.SetBoneMesh(RaceTails.Mesh(tail, step, turn));
        }
    }
}
