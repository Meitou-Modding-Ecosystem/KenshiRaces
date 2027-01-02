using System.Numerics;

namespace KenshiRaces.Tests;

/// <summary>
/// Wagging tails (docs/kenshi-races.md "Tails"): the wag's pose and turn, and the bone mesh that shows it.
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
}
