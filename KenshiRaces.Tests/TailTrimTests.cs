using System.Numerics;
using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// The tail trim (docs/race-import.md "Tail trim"): a tail's triangles off the centre line beside the body go; the centre, the rest of the body and
/// tail far from the body stay.
/// </summary>
public sealed class TailTrimTests
{
    [Fact]
    public void Only_tail_triangles_beside_the_body_and_off_the_centre_line_are_cut()
    {
        // The human: one point at the hip. Triangles: 0 tail on the centre line, 1 tail at the flank, 2 body at the flank, 3 tail at the flank
        // but far behind.
        var human = Human(new Vector3(0, 9, -1.5f));
        Vector3[] positions =
        [
            new(0, 9, -2), new(0.2f, 9, -2), new(0, 8.8f, -2),
            new(1.5f, 9, -2), new(1.7f, 9, -2), new(1.5f, 8.8f, -2),
            new(1.5f, 9, -1.6f), new(1.7f, 9, -1.6f), new(1.5f, 8.8f, -1.6f),
            new(1.5f, 4, -6), new(1.7f, 4, -6), new(1.5f, 3.8f, -6),
        ];
        bool[] tail = [true, true, true, true, true, true, false, false, false, true, true, true];
        int[] indices = [.. Enumerable.Range(0, positions.Length)];

        var (kept, cut) = TailTrim.Apply(positions, indices, tail, human, 1.1f);

        Assert.Equal(1, cut);
        Assert.Equal([0, 1, 2, 6, 7, 8, 9, 10, 11], kept);
    }

    /// <summary>
    /// A human body of the given points.
    /// </summary>
    static HumanBody Human(params Vector3[] points) => new()
    {
        Positions = points,
        Uvs = [.. points.Select(_ => Vector2.Zero)],
        Bones = [.. points.Select(_ => (ushort)0)],
        Weights = [.. points.Select(_ => new Dictionary<ushort, float> { [0] = 1 })],
        Indices = [],
    };
}
