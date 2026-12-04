using System.Numerics;
using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// The colour bake's nearest-point grid (docs/race-import.md "Colour bake") finds what a search of every point finds.
/// </summary>
public sealed class PointGridTests
{
    [Fact]
    public void The_grid_finds_the_point_a_full_search_finds_with_its_bias()
    {
        var random = new Random(7);
        var points = Enumerable.Range(0, 5000).Select(_ => Sphere(random)).ToArray();
        var grid = new PointGrid(points);
        Func<int, float> bias = i => 0.001f * (i % 5);

        for (int q = 0; q < 200; q++)
        {
            var at = Sphere(random) * (0.8f + 0.4f * random.NextSingle());
            int expected = Enumerable.Range(0, points.Length).MinBy(i => Vector3.Distance(points[i], at) + bias(i));

            var (index, distance) = grid.Nearest(at, bias);

            Assert.Equal(expected, index);
            Assert.Equal(Vector3.Distance(points[index], at), distance);
        }
    }

    /// <summary>
    /// A random point on the unit sphere, standing in for a model's surface.
    /// </summary>
    static Vector3 Sphere(Random random)
    {
        var v = new Vector3(random.NextSingle() - 0.5f, random.NextSingle() - 0.5f, random.NextSingle() - 0.5f);
        return v.LengthSquared() < 1e-6f ? Vector3.UnitX : Vector3.Normalize(v);
    }
}
