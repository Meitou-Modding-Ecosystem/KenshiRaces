using System.Numerics;
using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// Wagging tails (docs/kenshi-races.md "Tails", docs/race-import.md "Tails"): the bake's bend poses, the import's options, the wag's pose and
/// turn, and the bone mesh that shows it.
/// </summary>
public sealed class TailTests
{
    static readonly RaceTail Tail = new("kenshiraces_testtail", 9, new(0.6f, 0, 1.1f), Quaternion.Identity);

    [Fact]
    public void A_still_tail_hangs_in_the_middle_pose_unturned()
    {
        var (step, turn) = RaceTails.Wag(Tail, 12.3, 1.5f, still: true);

        Assert.Equal(4, step);
        Assert.Equal(Quaternion.Identity, turn);
    }

    [Fact]
    public void A_wagging_tail_swings_its_base_within_the_swing_and_bends_through_every_pose()
    {
        var steps = new HashSet<int>();
        float widest = 0;
        for (int tick = 0; tick < 90; tick++)
        {
            var (step, turn) = RaceTails.Wag(Tail, tick / 30.0, 0, still: false);
            Assert.InRange(step, 0, Tail.Steps - 1);
            float angle = 2 * MathF.Acos(Math.Clamp(MathF.Abs(turn.W), 0, 1));
            Assert.True(angle <= RaceTails.Swing + 1e-4f, $"turned {angle} radians");
            Assert.True(MathF.Abs(turn.X) < 1e-6f && MathF.Abs(turn.Y) < 1e-6f, "turns about the body's forward axis only");
            widest = MathF.Max(widest, angle);
            steps.Add(step);
        }

        Assert.Equal(Enumerable.Range(0, Tail.Steps), steps.Order());
        Assert.True(widest > RaceTails.Swing * 0.9f);
    }

    [Fact]
    public void The_bend_lags_the_swing_by_a_quarter()
    {
        // At the start of a swing the base is centred and moving out, while the bend is still fully back the other way.
        var (step, turn) = RaceTails.Wag(Tail, 0, 0, still: false);

        Assert.Equal(0, step);
        Assert.Equal(Quaternion.Identity, turn);
    }

    [Fact]
    public void The_bone_mesh_names_the_pose_with_its_texture_on_the_pelvis()
    {
        var mesh = RaceTails.Mesh(Tail, 3, Quaternion.Identity);

        Assert.Equal(RaceTails.Key, mesh.Key);
        Assert.Equal("kenshiraces_testtail_3.mesh?kenshiraces_testtail_d.dds", mesh.Mesh);
        Assert.Equal("Bip01 Pelvis", mesh.Bone);
        Assert.Equal(Tail.Offset, mesh.Offset);
    }

    [Fact]
    public void Every_tail_of_the_catalogue_hangs_on_both_bodies_of_its_subrace()
    {
        var tailed = Races.All.Where(s => s.Male?.Tail is not null || s.Female?.Tail is not null).ToList();

        Assert.Contains(Races.Cheropon, tailed);
        foreach (var subrace in tailed)
        {
            Assert.NotNull(subrace.Body(false).Tail);
            Assert.NotNull(subrace.Body(true).Tail);
        }
    }

    [Theory]
    [InlineData(0, 9, -1f)]
    [InlineData(4, 9, 0f)]
    [InlineData(8, 9, 1f)]
    [InlineData(0, 1, 0f)]
    public void The_poses_bend_from_one_side_to_the_other(int step, int steps, float bend) =>
        Assert.Equal(bend, TailBake.Bend(step, steps), 5);

    [Fact]
    public void A_positive_bend_curls_the_tip_to_plus_x_and_leaves_the_root()
    {
        var tail = Chain();
        var chain = TailBake.Chain(tail);

        Assert.Equal([0, 1, 2], chain);
        var left = TailBake.Skinning(tail, chain, 0.5f);
        var right = TailBake.Skinning(tail, chain, -0.5f);
        var tip = new Vector3(0, -3, 0);
        Assert.Equal(Matrix4x4.Identity, left[0]);
        Assert.True(Vector3.Transform(tip, left[2]).X > 0.5f);
        Assert.True(Vector3.Transform(tip, right[2]).X < -0.5f);
        Assert.Equal(0, Vector3.Transform(new Vector3(0, -1, 0), left[1]).X, 5);
    }

    [Theory]
    [InlineData(new string[0], 6.5f, 9, 30f)]
    [InlineData(new[] { "length=4", "steps=5", "bend=20" }, 4f, 5, 20f)]
    public void The_bake_takes_length_steps_and_bend(string[] arguments, float length, int steps, float bend) =>
        Assert.Equal(new TailOptions(length, steps, bend), TailOptions.Parse(arguments));

    [Theory]
    [InlineData("steps=1")]
    [InlineData("steps=2.5")]
    [InlineData("length=0")]
    [InlineData("wag=3")]
    [InlineData("bend")]
    public void The_bake_refuses_anything_else(string argument) => Assert.Null(TailOptions.Parse([argument]));

    [Fact]
    public void The_fit_takes_lift_and_inset()
    {
        Assert.Equal(new TailFitOptions(0.6f, 0.2f), TailFitOptions.Parse([]));
        Assert.Equal(new TailFitOptions(-0.2f, 0.5f), TailFitOptions.Parse(["lift=-0.2", "inset=0.5"]));
        Assert.Null(TailFitOptions.Parse(["inset=-1"]));
        Assert.Null(TailFitOptions.Parse(["tail=1"]));
    }

    /// <summary>
    /// A tail of three joints hanging straight down a unit apart from the origin.
    /// </summary>
    static SourceBody Chain()
    {
        Vector3[] positions = [new(0, -0.5f, 0), new(0, -1.5f, 0), new(0, -3, 0)];
        return new SourceBody
        {
            Positions = positions,
            Normals = [.. positions.Select(_ => Vector3.UnitZ)],
            Uvs = [.. positions.Select(_ => Vector2.Zero)],
            Indices = [0, 1, 2],
            Influences = [[(0, 1f)], [(1, 1f)], [(2, 1f)]],
            JointNames = ["Bone_000", "Bone_001", "Bone_002"],
            JointParents = [-1, 0, 1],
            JointPositions = [Vector3.Zero, new(0, -1, 0), new(0, -2, 0)],
        };
    }
}
