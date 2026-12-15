using System.Numerics;
using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// Taking the ears off the human head (docs/race-import.md "Earless") on a synthetic head: a coarse sphere about the X axis, 2 units tall,
/// whose two poles are fine cones standing out of it (the ears), every vertex on bone 1 and the ears' base rings on bone 2.
/// </summary>
public sealed class HumanEarsTests
{
    /// <summary>
    /// Sphere rings from pole to pole (the first and last are the ears' bases).
    /// </summary>
    const int Rings = 8;

    /// <summary>
    /// Vertices around each ring.
    /// </summary>
    const int Around = 12;

    /// <summary>
    /// Rings of each ear's cone above its base, the last the tip.
    /// </summary>
    const int EarRings = 6;

    [Fact]
    public void Both_ears_go_and_the_head_stays_closed_and_wound_out()
    {
        var (earless, removed) = HumanEars.Remove(Head());

        Assert.Equal([EarTriangles, EarTriangles], removed);
        Assert.Equal(SphereTriangles + 2 * Around, earless.Indices.Length / 3);
        Assert.Empty(OpenOrFlippedEdges(earless));
    }

    [Fact]
    public void The_root_is_pulled_in_to_the_skull_beside_it()
    {
        var (earless, _) = HumanEars.Remove(Head());

        float skull = MathF.Cos(2 * MathF.PI / (2 * Rings));
        Assert.All(earless.Positions, p => Assert.True(MathF.Abs(p.X) <= skull + 0.021f, $"{p} stands out of the skull"));
    }

    [Fact]
    public void The_patch_moves_with_the_face_poses_and_keeps_the_roots_weights()
    {
        var head = Head();
        var (earless, _) = HumanEars.Remove(head);

        var pose = earless.Poses.Single(p => p.Name == "base");
        var lifted = pose.Offsets.Select(o => o.Vertex).ToHashSet();
        var patch = Enumerable.Range(0, earless.Positions.Length).Where(v => MathF.Abs(earless.Positions[v].X) > 0.715f).ToList();
        Assert.NotEmpty(patch);
        Assert.All(patch, v => Assert.Contains(v, lifted));
        Assert.All(pose.Offsets, o => Assert.True(Vector3.Distance(Lift, o.Offset) < 1e-6f, $"{o.Offset}"));
        Assert.All(patch, v => Assert.Equal(1f, earless.Weights[v].GetValueOrDefault((ushort)2), 4));
        Assert.Empty(earless.Poses.Single(p => p.Name == "tip").Offsets);
    }

    [Fact]
    public void The_human_body_takes_the_earless_head_in_place_of_its_own()
    {
        var head = Head();
        var (earless, _) = HumanEars.Remove(head);
        var human = new HumanBody
        {
            Positions = [new(0, -5, 0), new(1, -5, 0), new(0, -5, 1), .. head.Positions],
            Uvs = [new(0.5f, 0.5f), new(0.5f, 0.5f), new(0.5f, 0.5f), .. head.Uvs],
            Bones = [.. Enumerable.Repeat((ushort)1, 3 + head.Positions.Length)],
            Weights = [.. Enumerable.Range(0, 3 + head.Positions.Length).Select(_ => new Dictionary<ushort, float> { [1] = 1 })],
            Indices = [0, 1, 2, .. head.Indices.Select(v => v + 3)],
        };

        var worn = HumanEars.WithHead(human, earless);

        Assert.Equal(3 + earless.Positions.Length, worn.Positions.Length);
        Assert.Equal(3 + earless.Indices.Length, worn.Indices.Length);
        Assert.DoesNotContain(worn.Positions, p => MathF.Abs(p.X) > 1);
    }

    [Fact]
    public void The_game_body_takes_the_earless_head_and_keeps_its_own_poses()
    {
        var head = Head();
        var (earless, _) = HumanEars.Remove(head);
        int n = 3 + head.Positions.Length;
        var body = new SkinnedMesh(
            [new(0, -5, 0), new(1, -5, 0), new(0, -5, 1), .. head.Positions],
            [.. Enumerable.Repeat(Vector3.UnitY, n)],
            [new(0.5f, 0.5f), new(0.5f, 0.5f), new(0.5f, 0.5f), .. head.Uvs],
            [],
            [0, 1, 2, .. head.Indices.Select(v => v + 3)],
            [.. Enumerable.Range(0, n).Select(_ => new Dictionary<ushort, float> { [1] = 1 })])
        {
            Poses = [new MeshPose("chest", [(1, Vector3.UnitZ), (5, Vector3.UnitZ)])],
        };

        var worn = HumanEars.WithHead(body, earless);

        Assert.Equal(3 + earless.Positions.Length, worn.Positions.Length);
        Assert.Equal([0, 1, 2], worn.Indices[..3]);
        Assert.Equal(3 + earless.Indices.Length, worn.Indices.Length);
        Assert.Equal((1, Vector3.UnitZ), worn.Poses.Single(p => p.Name == "chest").Offsets.Single());
        Assert.Equal(earless.Poses.Single(p => p.Name == "base").Offsets.Length, worn.Poses.Single(p => p.Name == "base").Offsets.Length);
        Assert.All(worn.Poses.Single(p => p.Name == "base").Offsets, o => Assert.True(o.Vertex >= 3));
    }

    /// <summary>
    /// The offset of the "base" pose, which moves the ears' base rings.
    /// </summary>
    static readonly Vector3 Lift = new(0, 0.01f, 0);

    /// <summary>
    /// The sphere's own triangles between its inner rings.
    /// </summary>
    const int SphereTriangles = 2 * Around * (Rings - 2);

    /// <summary>
    /// One ear's triangles: quads between its rings, then a fan to the tip.
    /// </summary>
    const int EarTriangles = 2 * Around * (EarRings - 1) + Around;

    /// <summary>
    /// The synthetic head, its uvs all below 0 (the head texture), with a "base" pose on the ears' base rings and a "tip" pose on their tips.
    /// </summary>
    static HumanHead Head()
    {
        var positions = new List<Vector3>();
        var rings = Ear(positions, 1);
        for (int r = 2; r < Rings - 1; r++) rings.Add(SphereRing(positions, r));
        rings.AddRange(Enumerable.Reverse(Ear(positions, -1)));

        var indices = new List<int>();
        for (int r = 0; r + 1 < rings.Count; r++) Band(indices, positions, rings[r], rings[r + 1]);

        var bases = rings[EarRings].Concat(rings[^(EarRings + 1)]).ToHashSet();
        int[] tips = [rings[0][0], rings[^1][0]];
        return new HumanHead
        {
            Positions = [.. positions],
            Normals = [.. positions.Select(Vector3.Normalize)],
            Uvs = [.. positions.Select(_ => new Vector2(0.5f, -0.5f))],
            Weights = [.. Enumerable.Range(0, positions.Count).Select(v => new Dictionary<ushort, float> { [bases.Contains(v) ? (ushort)2 : (ushort)1] = 1 })],
            Indices = [.. indices],
            Poses = [new MeshPose("base", [.. bases.Select(v => (v, Lift))]), new MeshPose("tip", [.. tips.Select(v => (v, Vector3.One))])],
        };
    }

    /// <summary>
    /// One ear's rings from its tip (a ring of one) to its base, which is the sphere's first ring from that pole.
    /// </summary>
    static List<int[]> Ear(List<Vector3> positions, float sign)
    {
        float baseRadius = MathF.Sin(MathF.PI / Rings), baseX = MathF.Cos(MathF.PI / Rings);
        var rings = new List<int[]>();
        for (int k = 0; k <= EarRings; k++)
        {
            float x = sign * (baseX + 0.04f * (EarRings - k));
            rings.Add(k == 0 ? [Add(positions, new Vector3(x, 0, 0))] : Ring(positions, x, baseRadius * k / EarRings));
        }

        return rings;
    }

    /// <summary>
    /// The sphere's ring <paramref name="r"/> from the +X pole.
    /// </summary>
    static int[] SphereRing(List<Vector3> positions, int r) =>
        Ring(positions, MathF.Cos(MathF.PI * r / Rings), MathF.Sin(MathF.PI * r / Rings));

    /// <summary>
    /// A ring of <see cref="Around"/> vertices about the X axis.
    /// </summary>
    static int[] Ring(List<Vector3> positions, float x, float radius) =>
        [.. Enumerable.Range(0, Around).Select(i => Add(positions, new Vector3(x, radius * MathF.Cos(2 * MathF.PI * i / Around), radius * MathF.Sin(2 * MathF.PI * i / Around))))];

    /// <summary>
    /// Adds a vertex; returns its index.
    /// </summary>
    static int Add(List<Vector3> positions, Vector3 p)
    {
        positions.Add(p);
        return positions.Count - 1;
    }

    /// <summary>
    /// The triangles between two neighbouring rings (a ring of one makes a fan), each wound out of the head.
    /// </summary>
    static void Band(List<int> indices, List<Vector3> positions, int[] a, int[] b)
    {
        for (int i = 0; i < Around; i++)
        {
            int j = (i + 1) % Around;
            if (b.Length > 1) Outward(indices, positions, a[i % a.Length], b[i], b[j]);
            if (a.Length > 1) Outward(indices, positions, a[i], a[j], b[j % b.Length]);
        }
    }

    /// <summary>
    /// A triangle wound so its normal points away from the head's middle.
    /// </summary>
    static void Outward(List<int> indices, List<Vector3> positions, int a, int b, int c)
    {
        var normal = Vector3.Cross(positions[b] - positions[a], positions[c] - positions[a]);
        var centre = (positions[a] + positions[b] + positions[c]) / 3;
        indices.AddRange(Vector3.Dot(normal, centre) >= 0 ? [a, b, c] : [a, c, b]);
    }

    /// <summary>
    /// The directed edges (by position) not matched by exactly one edge running the other way: a hole, or a triangle wound against its neighbours.
    /// </summary>
    static List<(int, int)> OpenOrFlippedEdges(HumanHead head)
    {
        var weld = Surface.Weld(head.Positions);
        var directed = new Dictionary<(int, int), int>();
        for (int t = 0; t < head.Indices.Length; t += 3)
            for (int k = 0; k < 3; k++)
            {
                var edge = (weld[head.Indices[t + k]], weld[head.Indices[t + (k + 1) % 3]]);
                directed[edge] = directed.GetValueOrDefault(edge) + 1;
            }

        return [.. directed.Where(e => e.Value != 1 || directed.GetValueOrDefault((e.Key.Item2, e.Key.Item1)) != 1).Select(e => e.Key)];
    }
}
