using System.Numerics;

namespace RaceImport;

/// <summary>
/// With <c>tailtrim</c> (docs/race-import.md "Tail trim"): drops the fur of a tail riding the pelvis (a tail chain rigged under the hips) that
/// hugs the flanks beside the hips, which pokes through coats and skirts there: every triangle with a tail vertex more than
/// <see cref="Side"/> from the middle line, above <see cref="Below"/> under the pelvis joint and within <see cref="Reach"/> of a body vertex.
/// The tail behind the spine and hanging below the seat stays.
/// </summary>
public static class TailTrim
{
    /// <summary>
    /// How far from the middle line a tail vertex starts to count as on the flank (game units).
    /// </summary>
    const float Side = 0.5f;

    /// <summary>
    /// How far below the pelvis joint the flanks reach (to about the bottom of the seat).
    /// </summary>
    const float Below = 2.9f;

    /// <summary>
    /// How near a body vertex a tail vertex must be to hug the body.
    /// </summary>
    const float Reach = 0.6f;

    /// <summary>
    /// <paramref name="indices"/> without the triangles of the tail's (<paramref name="tail"/>) fur on the flanks, given the fitted
    /// <paramref name="positions"/> and the pelvis joint; and how many triangles were dropped.
    /// </summary>
    public static (int[] Indices, int Dropped) Apply(Vector3[] positions, int[] indices, bool[] tail, Vector3 pelvis) =>
        Drop(indices, Flank(positions, tail, pelvis));

    /// <summary>
    /// The tail's (<paramref name="tail"/>) vertices on the flanks, given the <paramref name="positions"/> and the pelvis joint. The import finds
    /// them before the skin conform, which then no longer spares the hips round them (docs/race-import.md "Tail trim").
    /// </summary>
    public static bool[] Flank(Vector3[] positions, bool[] tail, Vector3 pelvis)
    {
        var body = positions.Where((_, v) => !tail[v]).ToArray();
        var flank = new bool[positions.Length];
        for (int v = 0; v < positions.Length; v++)
        {
            var p = positions[v];
            if (!tail[v] || MathF.Abs(p.X) <= Side || p.Y <= pelvis.Y - Below) continue;

            flank[v] = body.Any(b => Vector3.DistanceSquared(b, p) < Reach * Reach);
        }

        return flank;
    }

    /// <summary>
    /// <paramref name="indices"/> without the triangles touching a <paramref name="flank"/> vertex, and how many were dropped.
    /// </summary>
    public static (int[] Indices, int Dropped) Drop(int[] indices, bool[] flank)
    {
        var kept = new List<int>(indices.Length);
        for (int i = 0; i < indices.Length; i += 3)
        {
            if (flank[indices[i]] || flank[indices[i + 1]] || flank[indices[i + 2]]) continue;

            kept.Add(indices[i]);
            kept.Add(indices[i + 1]);
            kept.Add(indices[i + 2]);
        }

        return ([.. kept], (indices.Length - kept.Count) / 3);
    }
}
