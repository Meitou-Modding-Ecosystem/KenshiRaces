using System.Numerics;

namespace RaceImport;

/// <summary>
/// Points sorted into a uniform grid of cubes, for nearest-point searches over a few hundred thousand points.
/// </summary>
public sealed class PointGrid
{
    /// <summary>
    /// About how many points one cell holds on average along a surface.
    /// </summary>
    const float PointsPerCell = 8;

    /// <summary>
    /// The points.
    /// </summary>
    readonly Vector3[] _points;

    /// <summary>
    /// The points of each occupied cell, by cell.
    /// </summary>
    readonly Dictionary<(int, int, int), List<int>> _cells = [];

    /// <summary>
    /// A cell's side.
    /// </summary>
    readonly float _side;

    /// <summary>
    /// Sorts <paramref name="points"/> (at least one) into cells sized so a surface's cell holds about <see cref="PointsPerCell"/>.
    /// </summary>
    public PointGrid(Vector3[] points)
    {
        _points = points;
        var size = points.Aggregate(Vector3.Max) - points.Aggregate(Vector3.Min);
        float area = 2 * (size.X * size.Y + size.Y * size.Z + size.Z * size.X);
        _side = MathF.Max(MathF.Sqrt(area * PointsPerCell / points.Length), 1e-6f);
        for (int i = 0; i < points.Length; i++)
        {
            var key = Cell(points[i]);
            if (!_cells.TryGetValue(key, out var list)) _cells[key] = list = [];
            list.Add(i);
        }
    }

    /// <summary>
    /// The point minimising its distance to <paramref name="at"/> plus <paramref name="bias"/> (whose size stays below a cell's side), and that
    /// point's distance. Searches growing shells of cells until no closer point can lie further out.
    /// </summary>
    public (int Index, float Distance) Nearest(Vector3 at, Func<int, float> bias)
    {
        var (cx, cy, cz) = Cell(at);
        int best = -1;
        float bestScore = float.MaxValue, bestDistance = 0;
        for (int ring = 0; ring < 4096; ring++)
        {
            foreach (var key in Shell(cx, cy, cz, ring))
            {
                if (!_cells.TryGetValue(key, out var list)) continue;

                foreach (int i in list)
                {
                    float distance = Vector3.Distance(_points[i], at);
                    float score = distance + bias(i);
                    if (score >= bestScore) continue;

                    (best, bestScore, bestDistance) = (i, score, distance);
                }
            }

            if (best >= 0 && (ring - 1) * _side > bestScore + _side) break;
        }

        return (best, bestDistance);
    }

    /// <summary>
    /// The cell holding a point.
    /// </summary>
    (int, int, int) Cell(Vector3 p) => ((int)MathF.Floor(p.X / _side), (int)MathF.Floor(p.Y / _side), (int)MathF.Floor(p.Z / _side));

    /// <summary>
    /// The cells at Chebyshev distance <paramref name="ring"/> from a cell.
    /// </summary>
    static IEnumerable<(int, int, int)> Shell(int cx, int cy, int cz, int ring)
    {
        for (int x = -ring; x <= ring; x++)
        {
            for (int y = -ring; y <= ring; y++)
            {
                for (int z = -ring; z <= ring; z++)
                {
                    if (Math.Max(Math.Abs(x), Math.Max(Math.Abs(y), Math.Abs(z))) != ring) continue;

                    yield return (cx + x, cy + y, cz + z);
                }
            }
        }
    }
}
