using System.Numerics;
using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// The fit turns a model's head upright only forward and back: a head top the rig put far off the midline (an asymmetric head) loses its
/// sideways lean, a small lean stays. A rig without a head top joint gets one over the head joint at its highest head vertex.
/// </summary>
public sealed class HeadLeanTests
{
    [Fact]
    public void A_head_leaning_far_sideways_is_turned_upright_keeping_its_forward_lean()
    {
        var kittyCatlon = new Vector3(-0.106f, 0.294f, -0.111f);

        Assert.Equal(new Vector3(0, 0.294f, -0.111f), BodyFit.Upright(kittyCatlon));
    }

    [Fact]
    public void A_small_sideways_lean_stays()
    {
        var leonid = new Vector3(0.01f, 0.29f, 0.07f);

        Assert.Equal(leonid, BodyFit.Upright(leonid));
    }

    [Fact]
    public void A_rig_without_a_head_top_gets_one_over_the_head_joint_at_the_highest_vertex_the_head_carries_most()
    {
        Vector3[] positions = [new(0.08f, 1.70f, -0.09f), new(0, 1.60f, 0.05f), new(0, 1.90f, 0), new(0.3f, 1.65f, 0)];
        var body = new SourceBody
        {
            Positions = positions,
            Normals = [.. positions.Select(_ => Vector3.UnitZ)],
            Uvs = [.. positions.Select(_ => Vector2.Zero)],
            Indices = [0, 1, 2, 1, 2, 3],
            Influences = [[(1, 0.9f), (0, 0.1f)], [(1, 1f)], [(0, 0.6f), (1, 0.4f)], [(0, 1f)]],
            JointNames = ["Bip001 Neck", "Bip001 Head"],
            JointParents = [-1, 0],
            JointPositions = [new(0, 1.40f, 0), new(0.004f, 1.46f, 0)],
        };

        Assert.Equal(new Vector3(0.004f, 1.70f, -0.09f), BodyFit.HeadTop(body));
    }

    [Fact]
    public void A_rig_without_a_head_joint_has_no_head_top()
    {
        var body = new SourceBody
        {
            Positions = [Vector3.UnitY],
            Normals = [Vector3.UnitZ],
            Uvs = [Vector2.Zero],
            Indices = [0, 0, 0],
            Influences = [[(0, 1f)]],
            JointNames = ["Bip001 Neck"],
            JointParents = [-1],
            JointPositions = [Vector3.Zero],
        };

        Assert.Null(BodyFit.HeadTop(body));
    }
}
