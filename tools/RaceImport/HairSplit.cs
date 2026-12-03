using System.Numerics;

namespace RaceImport;

/// <summary>
/// The model's own hair split off as a hairstyle (<c>hair</c>, docs/race-import.md "Hair"): the triangles carried wholly by the head that stand out
/// sideways from it (braids, buns, ribbons), grown into those behind the head they join, become a mesh of their own, and the openings they leave
/// in the head are closed. The game's hair colour sliders tint a hairstyle, never the body, so this is how a body's hair takes them.
/// </summary>
public static class HairSplit
{
    #region Selection

    /// <summary>
    /// How far sideways from the head joint a triangle's centre must sit to seed the hair, in head heights (the head joint to the model's top).
    /// <b>Observed</b> (chibot): the skull reaches 0.43 of its head height sideways, the braids' loops 1.07.
    /// </summary>
    public const float Seed = 0.5f;

    /// <summary>
    /// How far sideways a triangle the hair grows into must sit, in head heights; it must also lie <see cref="Behind"/> the head joint.
    /// </summary>
    public const float Grow = 0.35f;

    /// <summary>
    /// How far behind the head joint a triangle the hair grows into must sit, in head heights (the braids' roots, which the skull's sides
    /// in front of them do not reach).
    /// </summary>
    public const float Behind = 0.12f;

    /// <summary>
    /// Least share of a vertex's weight on the head for it to count as the head's.
    /// </summary>
    const float HeadShare = 0.5f;

    /// <summary>
    /// The model's hair triangles, by triangle index: seeded and grown along welded vertices as the constants say. None without a head joint.
    /// </summary>
    public static bool[] Select(SourceBody body)
    {
        int count = body.Indices.Length / 3;
        int headJoint = Array.IndexOf(body.JointNames, "Bip001 Head");
        if (headJoint < 0) return new bool[count];

        var head = body.JointPositions[headJoint];
        float unit = body.Positions.Max(p => p.Y) - head.Y;
        var centres = Centres(body.Positions, body.Indices);
        bool[] onHead = OnHead(body, headJoint);
        float Side(int t) => MathF.Abs(centres[t].X - head.X) / unit;
        bool Grows(int t) => onHead[t] && Side(t) > Grow && (head.Z - centres[t].Z) / unit > Behind;

        var seeds = Enumerable.Range(0, count).Where(t => onHead[t] && Side(t) > Seed);
        return Grown(body.Positions, body.Indices, seeds, Grows);
    }

    /// <summary>
    /// Each triangle's centre.
    /// </summary>
    static Vector3[] Centres(Vector3[] positions, int[] indices) =>
        [.. Enumerable.Range(0, indices.Length / 3)
            .Select(t => (positions[indices[3 * t]] + positions[indices[3 * t + 1]] + positions[indices[3 * t + 2]]) / 3)];

    /// <summary>
    /// Whether each triangle's three vertices carry at least <see cref="HeadShare"/> of their weight on the head joint.
    /// </summary>
    static bool[] OnHead(SourceBody body, int headJoint)
    {
        bool Vertex(int v) => body.Influences[v].Where(i => i.Joint == headJoint).Sum(i => i.Weight) >= HeadShare;
        bool[] vertices = [.. Enumerable.Range(0, body.Positions.Length).Select(Vertex)];
        return [.. Enumerable.Range(0, body.Indices.Length / 3).Select(t => Corners(body.Indices, t).All(v => vertices[v]))];
    }

    /// <summary>
    /// The <paramref name="seeds"/> and every triangle reached from them through welded vertices along triangles that <paramref name="grows"/>.
    /// </summary>
    static bool[] Grown(Vector3[] positions, int[] indices, IEnumerable<int> seeds, Func<int, bool> grows)
    {
        int[] weld = Weld(positions);
        var byWelded = new Dictionary<int, List<int>>();
        for (int t = 0; t < indices.Length / 3; t++)
            foreach (int v in Corners(indices, t))
                (byWelded.TryGetValue(weld[v], out var list) ? list : byWelded[weld[v]] = []).Add(t);

        var hair = new bool[indices.Length / 3];
        var queue = new Queue<int>(seeds);
        foreach (int t in queue) hair[t] = true;
        while (queue.TryDequeue(out int t))
        {
            foreach (int n in Corners(indices, t).SelectMany(v => byWelded[weld[v]]))
            {
                if (hair[n] || !grows(n)) continue;

                hair[n] = true;
                queue.Enqueue(n);
            }
        }

        return hair;
    }

    #endregion

    #region Split

    /// <summary>
    /// Splits <paramref name="mesh"/> into the body without the hair, its openings closed, and the hair; a triangle is hair when its corners'
    /// source vertices (<paramref name="source"/>) make one of the model's <paramref name="hair"/> triangles. Both keep only the vertices they use;
    /// the body's source vertices come with it.
    /// </summary>
    public static (SkinnedMesh Body, SkinnedMesh Hair, int[] BodySource) Split(SkinnedMesh mesh, int[] source, int[] modelIndices, bool[] hair)
    {
        if (mesh.Poses.Length > 0) throw new InvalidOperationException("the hair splits off a body without face poses only");

        var hairTriangles = new HashSet<(int, int, int)>();
        for (int t = 0; t < hair.Length; t++)
            if (hair[t]) hairTriangles.Add(Sorted(modelIndices[3 * t], modelIndices[3 * t + 1], modelIndices[3 * t + 2]));

        var bodyIndices = new List<int>();
        var hairIndices = new List<int>();
        for (int t = 0; t < mesh.Indices.Length / 3; t++)
        {
            int[] corners = [.. Corners(mesh.Indices, t)];
            bool isHair = corners.All(v => source[v] >= 0) && hairTriangles.Contains(Sorted(source[corners[0]], source[corners[1]], source[corners[2]]));
            (isHair ? hairIndices : bodyIndices).AddRange(corners);
        }

        bodyIndices.AddRange(Caps(mesh.Positions, mesh.Indices, [.. bodyIndices]));
        var (body, bodyOld) = Kept(mesh, [.. bodyIndices]);
        var (hairMesh, _) = Kept(mesh, [.. hairIndices]);
        return (body, hairMesh, [.. bodyOld.Select(v => source[v])]);
    }

    /// <summary>
    /// Triangles closing each opening <paramref name="kept"/> has that <paramref name="all"/> did not (along welded vertices): a fan from the
    /// opening's first vertex, wound against the triangles around it.
    /// </summary>
    static IEnumerable<int> Caps(Vector3[] positions, int[] all, int[] kept)
    {
        int[] weld = Weld(positions);
        var before = OpenEdges(all, weld).Keys.ToHashSet();
        var next = OpenEdges(kept, weld)
            .Where(e => !before.Contains(e.Key))
            .ToDictionary(e => weld[e.Value.To], e => e.Value.From);
        var visited = new HashSet<int>();
        foreach (int start in next.Keys.ToArray())
        {
            if (!visited.Add(start)) continue;

            var loop = new List<int> { start };
            for (int v = next[start]; weld[v] != start && next.ContainsKey(weld[v]) && visited.Add(weld[v]); v = next[weld[v]]) loop.Add(v);
            for (int i = 1; i + 1 < loop.Count; i++)
            {
                yield return loop[0];
                yield return loop[i];
                yield return loop[i + 1];
            }
        }
    }

    /// <summary>
    /// The edges only one triangle has, by their welded ends, each with its two vertices in the triangle's winding order.
    /// </summary>
    static Dictionary<(int, int), (int From, int To)> OpenEdges(int[] indices, int[] weld)
    {
        var seen = new Dictionary<(int, int), (int From, int To)>();
        var shared = new HashSet<(int, int)>();
        for (int t = 0; t < indices.Length / 3; t++)
        {
            for (int k = 0; k < 3; k++)
            {
                int a = indices[3 * t + k], b = indices[3 * t + (k + 1) % 3];
                var key = weld[a] < weld[b] ? (weld[a], weld[b]) : (weld[b], weld[a]);
                if (!seen.TryAdd(key, (a, b))) shared.Add(key);
            }
        }

        foreach (var key in shared) seen.Remove(key);
        return seen;
    }

    /// <summary>
    /// The mesh with only the triangles <paramref name="indices"/> and the vertices they use, renumbered in their first use order, and each kept
    /// vertex's index before.
    /// </summary>
    static (SkinnedMesh Mesh, int[] Old) Kept(SkinnedMesh mesh, int[] indices)
    {
        var map = new Dictionary<int, int>();
        int[] renumbered = [.. indices.Select(v => map.TryGetValue(v, out int n) ? n : map[v] = map.Count)];
        int[] old = [.. map.OrderBy(p => p.Value).Select(p => p.Key)];
        var kept = new SkinnedMesh([.. old.Select(v => mesh.Positions[v])], [.. old.Select(v => mesh.Normals[v])], [.. old.Select(v => mesh.Uvs[v])],
            mesh.Tangents.Length > 0 ? [.. old.Select(v => mesh.Tangents[v])] : [], renumbered, [.. old.Select(v => mesh.Weights[v])]);
        return (kept, old);
    }

    #endregion

    #region Shared

    /// <summary>
    /// Each vertex's welded index: the first vertex at its position.
    /// </summary>
    static int[] Weld(Vector3[] positions)
    {
        var first = new Dictionary<Vector3, int>();
        return [.. positions.Select((p, v) => first.TryGetValue(p, out int w) ? w : first[p] = v)];
    }

    /// <summary>
    /// A triangle's three vertices.
    /// </summary>
    static IEnumerable<int> Corners(int[] indices, int t) => [indices[3 * t], indices[3 * t + 1], indices[3 * t + 2]];

    /// <summary>
    /// Three vertices in rising order.
    /// </summary>
    static (int, int, int) Sorted(int a, int b, int c)
    {
        int[] sorted = [a, b, c];
        Array.Sort(sorted);
        return (sorted[0], sorted[1], sorted[2]);
    }

    #endregion
}
