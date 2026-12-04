using System.Numerics;

namespace RaceImport;

/// <summary>
/// Cuts the fluff a tail's root spreads over the flanks (docs/race-import.md "Tail trim", <c>tailtrim=&lt;half width&gt;</c>): the triangles touching
/// a tail vertex within <see cref="Reach"/> of the human body and further than the half width from the centre line. Those lie where clothing
/// sits, and the clothing, which follows the thighs, uncovers them as the legs swing; the pelvis-carried tail does not follow.
/// </summary>
public static class TailTrim
{
    /// <summary>
    /// How near the human body (game units) a tail vertex lies to count as under clothing.
    /// </summary>
    public const float Reach = 2.4f;

    /// <summary>
    /// <paramref name="indices"/> without the triangles touching a trimmed tail vertex, and how many were cut.
    /// </summary>
    public static (int[] Indices, int Cut) Apply(Vector3[] positions, int[] indices, bool[] tail, HumanBody human, float halfWidth)
    {
        var trimmed = Trimmed(positions, tail, human, halfWidth);
        var kept = new List<int>(indices.Length);
        for (int t = 0; t < indices.Length; t += 3)
        {
            if (trimmed[indices[t]] || trimmed[indices[t + 1]] || trimmed[indices[t + 2]]) continue;

            kept.AddRange([indices[t], indices[t + 1], indices[t + 2]]);
        }

        return ([.. kept], (indices.Length - kept.Count) / 3);
    }

    /// <summary>
    /// The tail vertices off the centre line further than <paramref name="halfWidth"/> and within <see cref="Reach"/> of the human body.
    /// </summary>
    static bool[] Trimmed(Vector3[] positions, bool[] tail, HumanBody human, float halfWidth)
    {
        var grid = new PointGrid(human.Positions);
        return [.. positions.Select((p, v) => tail[v] && MathF.Abs(p.X) > halfWidth && grid.Nearest(p, _ => 0).Distance < Reach)];
    }
}
