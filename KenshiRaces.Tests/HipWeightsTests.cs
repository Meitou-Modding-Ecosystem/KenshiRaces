using System.Numerics;
using Meitou.Data.Ogre;
using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// With <c>hips</c> a rigid body's thigh weights end at the hip as the human's do (docs/race-import.md "Hips"), the cut going to the pelvis, so a
/// deep crouch no longer drags the belly after the thighs.
/// </summary>
public sealed class HipWeightsTests
{
    [Fact]
    public void The_cap_is_full_under_the_hip_and_none_over_it()
    {
        Assert.Equal(1, HipWeights.Cap(-HipWeights.Below));
        Assert.Equal(0, HipWeights.Cap(HipWeights.Above));
        Assert.InRange(HipWeights.Cap(0), 0.1f, 0.9f);
        Assert.Equal(1, HipWeights.Cap(-3));
        Assert.Equal(0, HipWeights.Cap(3));
    }

    [Fact]
    public void Belly_weight_moves_from_the_thighs_to_the_pelvis_and_the_legs_keep_theirs()
    {
        var kenshi = Skeleton();
        ushort pelvis = kenshi.Handle("Bip01 Pelvis"), left = kenshi.Handle("Bip01 L Thigh"), spine = kenshi.Handle("Bip01 Spine");
        Vector3[] positions = [new(0, 12, 0.5f), new(1, 8, 0), new(0, 12, 0.5f)];
        Dictionary<ushort, float>[] weights =
        [
            new() { [left] = 0.6f, [spine] = 0.4f },
            new() { [left] = 1 },
            new() { [left] = 0.6f, [spine] = 0.4f },
        ];

        int changed = HipWeights.Apply(positions, weights, kenshi, [false, false, true]);

        Assert.Equal(1, changed);
        Assert.False(weights[0].ContainsKey(left));
        Assert.Equal(0.6f, weights[0][pelvis], 3);
        Assert.Equal(1, weights[0].Values.Sum(), 3);
        Assert.Equal(1, weights[1][left]);
        Assert.Equal(0.6f, weights[2][left]);
    }

    /// <summary>
    /// A pelvis at the game's hip height (about 10) with a spine and both thighs.
    /// </summary>
    static KenshiSkeleton Skeleton()
    {
        (string Name, int? Parent, Vector3 Position)[] bones =
        [
            ("Pelvis", null, new(0, 10, 0)), ("Spine", 0, new(0, 0.2f, 0)), ("L Thigh", 0, new(1, 0, 0)), ("R Thigh", 0, new(-1, 0, 0)),
        ];
        var skeleton = new OgreSkeleton();
        for (int i = 0; i < bones.Length; i++)
        {
            var (name, parent, position) = bones[i];
            skeleton.Bones.Add(new OgreBone { Name = "Bip01 " + name, Handle = (ushort)i, Parent = (ushort?)parent, Position = position });
        }

        return KenshiSkeleton.Read(skeleton);
    }
}
