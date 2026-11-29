using System.Numerics;
using RaceImport;
using StructureImport;

namespace KenshiRaces.Tests;

/// <summary>
/// The race import's <c>hair</c> (docs/race-import.md "Hair") splits the hair standing out of a model's head into a mesh of its own, closes the
/// head where it was, and draws it in brightness along its own colour.
/// </summary>
public sealed class HairSplitTests
{
    [Fact]
    public void Hair_is_seeded_sideways_of_the_head_and_grows_only_behind_it()
    {
        var hair = HairSplit.Select(Head());

        Assert.Equal([false, true, true, false], hair);
    }

    [Fact]
    public void Splitting_the_hair_off_leaves_the_body_closed_and_wound_the_same_way()
    {
        var cube = Cube();
        bool[] hair = new bool[12];
        (hair[0], hair[1]) = (true, true);

        var (body, split, source) = HairSplit.Split(cube, [.. Enumerable.Range(0, 8)], cube.Indices, hair);

        Assert.Equal(6, split.Indices.Length);
        Assert.Equal(4, split.Positions.Length);
        Assert.Equal(12 * 3, body.Indices.Length);
        Assert.Equal(body.Positions.Length, source.Length);
        var edges = DirectedEdges(body).ToList();
        Assert.Equal(edges.Count, edges.Distinct().Count());
        Assert.All(edges, e => Assert.Contains((e.Item2, e.Item1), edges));
    }

    [Fact]
    public void The_hair_texture_holds_each_texels_brightness_along_the_hairs_tint()
    {
        var image = new Rgba(4, 4, (200, 150, 100, 255));

        var tint = HairTexture.Tint(image, [new(0.1f, 0.1f), new(0.6f, 0.6f)]);

        Assert.Equal(1, tint.X, 4);
        Assert.Equal(0.75f, tint.Y, 4);
        Assert.Equal(0.5f, tint.Z, 4);
        Assert.Equal(0xFFBF80, HairTexture.Rgb(tint));
        Assert.Equal(200, HairTexture.Brightness([200, 150, 100, 255], 0, tint));
        Assert.Equal(255, HairTexture.Brightness([255, 255, 255, 255], 0, tint));
        Assert.Equal(0, HairTexture.Brightness([0, 0, 0, 255], 0, tint));
    }

    /// <summary>
    /// A head joint at 1.5 with the model's top at 1.75: a skull triangle, a hair triangle far to the side, one behind the head joining it and
    /// one in front of the head joining it, all on the head.
    /// </summary>
    static SourceBody Head()
    {
        Vector3[] positions =
        [
            new(-0.02f, 1.6f, 0), new(0.02f, 1.6f, 0), new(0, 1.75f, 0),
            new(0.2f, 1.6f, -0.05f), new(0.22f, 1.65f, -0.05f), new(0.2f, 1.7f, -0.05f),
            new(0.08f, 1.6f, -0.05f), new(0.08f, 1.65f, -0.05f),
            new(0.08f, 1.6f, 0.05f), new(0.08f, 1.65f, 0.05f),
        ];
        return new SourceBody
        {
            Positions = positions,
            Normals = [.. positions.Select(_ => Vector3.UnitZ)],
            Uvs = [.. positions.Select(_ => Vector2.Zero)],
            Indices = [0, 1, 2, 3, 4, 5, 6, 7, 3, 8, 9, 3],
            Influences = [.. positions.Select(_ => new (int, float)[] { (1, 1f) })],
            JointNames = ["Bip001 Neck", "Bip001 Head"],
            JointParents = [-1, 0],
            JointPositions = [new(0, 1.4f, 0), new(0, 1.5f, 0)],
        };
    }

    /// <summary>
    /// A closed unit cube, each face two triangles wound outwards, all on one bone; triangles 0 and 1 make the face at z 1.
    /// </summary>
    static SkinnedMesh Cube()
    {
        Vector3[] positions = [new(0, 0, 0), new(1, 0, 0), new(1, 1, 0), new(0, 1, 0), new(0, 0, 1), new(1, 0, 1), new(1, 1, 1), new(0, 1, 1)];
        int[] indices =
        [
            4, 5, 6, 4, 6, 7,
            1, 0, 3, 1, 3, 2,
            0, 4, 7, 0, 7, 3,
            5, 1, 2, 5, 2, 6,
            3, 7, 6, 3, 6, 2,
            0, 1, 5, 0, 5, 4,
        ];
        return new SkinnedMesh(positions, [.. positions.Select(_ => Vector3.UnitZ)], [.. positions.Select(_ => Vector2.Zero)], [], indices,
            [.. positions.Select(_ => new Dictionary<ushort, float> { [0] = 1 })]);
    }

    /// <summary>
    /// Each triangle's edges in winding order, by position.
    /// </summary>
    static IEnumerable<(Vector3, Vector3)> DirectedEdges(SkinnedMesh mesh)
    {
        for (int t = 0; t < mesh.Indices.Length; t += 3)
            for (int k = 0; k < 3; k++)
                yield return (mesh.Positions[mesh.Indices[t + k]], mesh.Positions[mesh.Indices[t + (k + 1) % 3]]);
    }
}
