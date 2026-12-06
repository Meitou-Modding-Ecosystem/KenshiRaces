using System.Numerics;
using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// <see cref="PartMap.AboveTop"/>: which fitted vertices stay shown above, or in a coat's open collar below, the human part's top
/// (docs/race-import.md "Part map").
/// </summary>
public sealed class PartMapTests
{
    const uint Chest = 0xFF0000;

    /// <summary>
    /// A human chest part whose top is 15 across the front.
    /// </summary>
    static readonly Vector3[] Human = [new(-0.4f, 15, 0.7f), new(0, 15, 0.7f), new(0.4f, 15, 0.7f), new(0, 14, 0.8f)];

    static readonly uint?[] Parts = [Chest, Chest, Chest, Chest];

    [Fact]
    public void A_point_just_above_the_top_is_shown()
    {
        Assert.True(PartMap.AboveTop(new Vector3(0, 15.2f, 0.7f), Chest, Parts, Human));
        Assert.False(PartMap.AboveTop(new Vector3(0, 15.05f, 0.7f), Chest, Parts, Human));
    }

    [Fact]
    public void Without_a_collar_V_the_chest_below_the_top_is_hidden()
    {
        Assert.False(PartMap.AboveTop(new Vector3(0, 14.5f, 0.8f), Chest, Parts, Human));
    }

    [Fact]
    public void A_collar_V_shows_the_front_middle_and_narrows_downward()
    {
        Assert.True(PartMap.AboveTop(new Vector3(0, 14.5f, 0.8f), Chest, Parts, Human, collarV: 1));
        Assert.True(PartMap.AboveTop(new Vector3(0.25f, 14.8f, 0.8f), Chest, Parts, Human, collarV: 1));
        Assert.False(PartMap.AboveTop(new Vector3(0.4f, 14.5f, 0.8f), Chest, Parts, Human, collarV: 1));
        Assert.False(PartMap.AboveTop(new Vector3(0, 13.9f, 0.8f), Chest, Parts, Human, collarV: 1));
    }

    [Fact]
    public void A_collar_V_leaves_the_back_hidden()
    {
        Assert.False(PartMap.AboveTop(new Vector3(0, 14.8f, -0.8f), Chest, Parts, Human, collarV: 1));
    }
}
