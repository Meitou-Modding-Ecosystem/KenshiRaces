using System.Numerics;
using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// A reduced rig (Meshy's smaller auto-rig: no Spine1, no clavicles, no head, the head weighted to the neck) gets the Biped joints the fit needs,
/// placed from the joints it has, and its head takes the neck's weight; a full rig is left as it is.
/// </summary>
public sealed class RigCompletionTests
{
    /// <summary>
    /// The joints of the Inkol's reduced rig (the trunk and the arms), metres.
    /// </summary>
    static readonly (string Name, int Parent, Vector3 At)[] Reduced =
    [
        ("Bip001 Pelvis", -1, new(0, 0.683f, -0.007f)),
        ("Bip001 Spine", 0, new(0, 0.816f, -0.007f)),
        ("Bip001 Spine2", 1, new(0, 0.965f, -0.007f)),
        ("Bip001 Neck", 2, new(0, 1.202f, -0.037f)),
        ("Bip001 L UpperArm", 2, new(0.186f, 1.113f, -0.022f)),
        ("Bip001 R UpperArm", 2, new(-0.186f, 1.113f, -0.022f)),
    ];

    /// <summary>
    /// Vertices on the chest (spine), just above the neck joint, and on the head's top, all but the chest's on the neck.
    /// </summary>
    static SourceBody Body((string Name, int Parent, Vector3 At)[] joints)
    {
        Vector3[] positions = [new(0, 0.9f, 0.1f), new(0, 1.24f, 0.05f), new(0.1f, 1.5f, 0.1f), new(0.05f, 1.9f, 0.3f)];
        return new SourceBody
        {
            Positions = positions,
            Normals = [.. positions.Select(_ => Vector3.UnitZ)],
            Uvs = [.. positions.Select(_ => Vector2.Zero)],
            Indices = [0, 1, 2, 1, 2, 3],
            Influences = [[(1, 1f)], [(3, 1f)], [(3, 0.8f), (2, 0.2f)], [(3, 1f)]],
            JointNames = [.. joints.Select(j => j.Name)],
            JointParents = [.. joints.Select(j => j.Parent)],
            JointPositions = [.. joints.Select(j => j.At)],
        };
    }

    [Fact]
    public void A_full_rig_is_left_as_it_is()
    {
        var full = Reduced
            .Append(("Bip001 Spine1", 1, new Vector3(0, 0.89f, 0)))
            .Append(("Bip001 L Clavicle", 2, new Vector3(0.05f, 1.13f, 0)))
            .Append(("Bip001 R Clavicle", 2, new Vector3(-0.05f, 1.13f, 0)))
            .Append(("Bip001 Head", 3, new Vector3(0, 1.3f, 0)))
            .ToArray();
        var body = Body(full);

        Assert.Same(body, RigCompletion.Complete(body));
    }

    [Fact]
    public void Spine1_is_added_halfway_up_the_spine_and_parents_Spine2()
    {
        var body = RigCompletion.Complete(Body(Reduced));
        int spine1 = Index(body, "Bip001 Spine1");

        Assert.Equal(0.8905f, body.JointPositions[spine1].Y, 4);
        Assert.Equal(Index(body, "Bip001 Spine"), body.JointParents[spine1]);
        Assert.Equal(spine1, body.JointParents[Index(body, "Bip001 Spine2")]);
    }

    [Fact]
    public void Each_clavicle_starts_at_the_base_of_the_neck_and_parents_its_upper_arm()
    {
        var body = RigCompletion.Complete(Body(Reduced));

        foreach (var (side, sign) in new[] { ("L", 1f), ("R", -1f) })
        {
            int clavicle = Index(body, $"Bip001 {side} Clavicle");
            var at = body.JointPositions[clavicle];

            Assert.Equal(sign * 0.186f * 0.3f, at.X, 4);
            Assert.InRange(at.Y, 0.965f, 1.202f);
            Assert.Equal(Index(body, "Bip001 Spine2"), body.JointParents[clavicle]);
            Assert.Equal(clavicle, body.JointParents[Index(body, $"Bip001 {side} UpperArm")]);
        }
    }

    [Fact]
    public void The_head_sits_above_the_neck_with_a_head_top_straight_over_it_at_the_heads_highest_vertex()
    {
        var body = RigCompletion.Complete(Body(Reduced));
        int head = Index(body, "Bip001 Head"), top = Index(body, "mixamorig:HeadTop_End");
        var at = body.JointPositions[head];

        Assert.Equal(Index(body, "Bip001 Neck"), body.JointParents[head]);
        Assert.True(at.Y > 1.202f);
        Assert.Equal(head, body.JointParents[top]);
        Assert.Equal(at with { Y = 1.9f }, body.JointPositions[top]);
    }

    [Fact]
    public void The_head_takes_the_necks_weight_above_it_and_a_share_between()
    {
        var body = RigCompletion.Complete(Body(Reduced));
        int neck = Index(body, "Bip001 Neck"), head = Index(body, "Bip001 Head"), spine2 = Index(body, "Bip001 Spine2");

        Assert.Equal([(Index(body, "Bip001 Spine"), 1f)], body.Influences[0]);
        Assert.InRange(Weight(body, 1, head), 0.01f, 0.99f);
        Assert.Equal(1, Weight(body, 1, neck) + Weight(body, 1, head), 5);
        Assert.Equal(0.8f, Weight(body, 2, head), 5);
        Assert.Equal(0.2f, Weight(body, 2, spine2), 5);
        Assert.Equal(0, Weight(body, 2, neck));
        Assert.Equal([(head, 1f)], body.Influences[3]);
    }

    [Fact]
    public void A_rig_without_a_neck_is_left_as_it_is()
    {
        var body = Body(Reduced.Take(3).ToArray());

        Assert.Same(body, RigCompletion.Complete(body));
    }

    static int Index(SourceBody body, string name) => Array.IndexOf(body.JointNames, name);

    static float Weight(SourceBody body, int vertex, int joint) => body.Influences[vertex].Where(i => i.Joint == joint).Sum(i => i.Weight);
}
