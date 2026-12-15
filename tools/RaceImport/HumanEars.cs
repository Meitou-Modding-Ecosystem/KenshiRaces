using System.Numerics;

namespace RaceImport;

/// <summary>
/// Takes the ears off the human head (docs/race-import.md "Earless"), for a race that wears ears of its own on the skull. The game's ears are
/// fused to the head's skin with no uv island or bone of their own, but are meshed far finer than the skull around them: each is the welded
/// vertices reached from the head's outermost vertex on its side through edges shorter than <see cref="EarEdge"/>. Their triangles go; the
/// ear's root loop is pulled in to the skull beside it and closed by a fan of new triangles of one skin uv, whose corners take the face poses'
/// offsets and the weights of the root vertices they sit on, so the sliders move the patch with the skin around it.
/// </summary>
public static class HumanEars
{
    /// <summary>
    /// The longest edge inside an ear, as a share of the head's height: the ear's edges are under 0.1 units, the skull's beside it 0.2 to 0.3
    /// (**Observed**, <c>human_male.mesh</c> and <c>human_female.mesh</c>: at 0.044 each ear is one patch of 84 (male) or 91 (female)
    /// triangles with one root loop; at 0.055 the male's takes in skull).
    /// </summary>
    const float EarEdge = 0.044f;

    /// <summary>
    /// The ears lie farther than this from the head's middle, as a share of its height, so the flood never reaches the face.
    /// </summary>
    const float SideShare = 0.2f;

    /// <summary>
    /// How far a root vertex may stand out of the skull beside it (the mean of its neighbours outside the ear), in game units: the ear's back
    /// meets the skull along long edges, so two of its root vertices stand 0.15 out (**Observed**, male) and would leave a ridge.
    /// </summary>
    const float RootReach = 0.02f;

    /// <summary>
    /// <paramref name="head"/> without its ears, and how many triangles each side lost. Throws when a side's ear has no single root loop.
    /// </summary>
    public static (HumanHead Head, int[] Removed) Remove(HumanHead head)
    {
        var positions = (Vector3[])head.Positions.Clone();
        var weld = Surface.Weld(positions);
        var neighbours = Surface.Neighbours(weld, head.Indices);
        var (centre, height) = Extent(positions);

        var dropped = new bool[head.Indices.Length / 3];
        var caps = new List<Cap>();
        var removed = new int[2];
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            var ear = Ear(positions, weld, neighbours, centre, height, sign);
            removed[side] = Drop(head.Indices, weld, ear, dropped);
            var loop = RootLoop(head.Indices, weld, dropped, ear);
            PullIn(positions, weld, neighbours, ear, loop, sign);
            caps.Add(new Cap(loop, sign));
        }

        return (Rebuilt(head, positions, weld, dropped, caps), removed);
    }

    /// <summary>
    /// <paramref name="human"/> wearing <paramref name="head"/> in place of its own head (the vertices whose uv lies below 0), so a graft
    /// measured against it sinks the body's neck under the earless head's skin and not under an ear that is gone.
    /// </summary>
    public static HumanBody WithHead(HumanBody human, HumanHead head)
    {
        var kept = Enumerable.Range(0, human.Positions.Length).Where(v => human.Uvs[v].Y >= 0).ToArray();
        var index = kept.Select((v, i) => (v, i)).ToDictionary(p => p.v, p => p.i);
        var body = new List<int>();
        for (int t = 0; t + 2 < human.Indices.Length; t += 3)
            if (Corners(human.Indices, t / 3).All(index.ContainsKey)) body.AddRange(Corners(human.Indices, t / 3).Select(v => index[v]));

        var weights = kept.Select(v => human.Weights[v]).Concat(head.Weights).ToArray();
        return new HumanBody
        {
            Positions = [.. kept.Select(v => human.Positions[v]), .. head.Positions],
            Uvs = [.. kept.Select(v => human.Uvs[v]), .. head.Uvs],
            Bones = [.. weights.Select(w => w.MaxBy(p => p.Value).Key)],
            Weights = weights,
            Indices = [.. body, .. head.Indices.Select(v => v + kept.Length)],
        };
    }

    /// <summary>
    /// The game's whole human body (<see cref="GameBody"/>) wearing <paramref name="head"/> in place of its own head (the vertices whose uv lies
    /// below 0), for the <c>human</c> command: the body's vertices keep their normals, weights and pose offsets, the head's take the earless head's.
    /// No triangle of the game's bodies joins head and body vertices (**Verified**, <c>human_male.mesh</c> and <c>human_female.mesh</c>), so none
    /// is lost.
    /// </summary>
    public static SkinnedMesh WithHead(SkinnedMesh body, HumanHead head)
    {
        var kept = Enumerable.Range(0, body.Positions.Length).Where(v => body.Uvs[v].Y >= 0).ToArray();
        var index = kept.Select((v, i) => (v, i)).ToDictionary(p => p.v, p => p.i);
        var triangles = new List<int>();
        for (int t = 0; t + 2 < body.Indices.Length; t += 3)
            if (Corners(body.Indices, t / 3).All(index.ContainsKey)) triangles.AddRange(Corners(body.Indices, t / 3).Select(v => index[v]));

        return new SkinnedMesh(
            [.. kept.Select(v => body.Positions[v]), .. head.Positions],
            [.. kept.Select(v => body.Normals[v]), .. head.Normals],
            [.. kept.Select(v => body.Uvs[v]), .. head.Uvs],
            [],
            [.. triangles, .. head.Indices.Select(v => v + kept.Length)],
            [.. kept.Select(v => body.Weights[v]), .. head.Weights])
        {
            Poses = MergedPoses(body.Poses, head.Poses, index, kept.Length),
        };
    }

    /// <summary>
    /// Each pose's offsets on the kept body vertices (renumbered) and on the new head's vertices (after them), by name.
    /// </summary>
    static MeshPose[] MergedPoses(MeshPose[] body, MeshPose[] head, Dictionary<int, int> index, int headStart)
    {
        var names = body.Select(p => p.Name).Concat(head.Select(p => p.Name)).Distinct();
        return [.. names.Select(name => new MeshPose(name,
        [
            .. body.Where(p => p.Name == name).SelectMany(p => p.Offsets).Where(o => index.ContainsKey(o.Vertex)).Select(o => (index[o.Vertex], o.Offset)),
            .. head.Where(p => p.Name == name).SelectMany(p => p.Offsets).Select(o => (o.Vertex + headStart, o.Offset)),
        ]))];
    }

    #region Finding the ear

    /// <summary>
    /// The middle of the head across and its height.
    /// </summary>
    static (float Centre, float Height) Extent(Vector3[] positions)
    {
        float minX = positions.Min(p => p.X), maxX = positions.Max(p => p.X);
        float height = positions.Max(p => p.Y) - positions.Min(p => p.Y);
        return ((minX + maxX) / 2, height);
    }

    /// <summary>
    /// The welded vertices of one ear: reached from the outermost vertex on the side through short edges, staying out on that side.
    /// </summary>
    static HashSet<int> Ear(Vector3[] positions, int[] weld, HashSet<int>[] neighbours, float centre, float height, float sign)
    {
        var at = new Vector3[neighbours.Length];
        for (int v = 0; v < positions.Length; v++) at[weld[v]] = positions[v];

        int tip = Enumerable.Range(0, at.Length).MaxBy(w => sign * (at[w].X - centre));
        var ear = new HashSet<int> { tip };
        var open = new Stack<int>([tip]);
        while (open.TryPop(out int w))
            foreach (int n in neighbours[w])
            {
                if (ear.Contains(n) || Vector3.Distance(at[n], at[w]) > EarEdge * height) continue;
                if (sign * (at[n].X - centre) < SideShare * height) continue;

                ear.Add(n);
                open.Push(n);
            }

        return ear;
    }

    /// <summary>
    /// Marks the triangles whose three corners are on the ear; returns how many.
    /// </summary>
    static int Drop(int[] indices, int[] weld, HashSet<int> ear, bool[] dropped)
    {
        int count = 0;
        for (int t = 0; t < dropped.Length; t++)
        {
            if (!Corners(indices, t).All(v => ear.Contains(weld[v]))) continue;

            dropped[t] = true;
            count++;
        }

        return count;
    }

    /// <summary>
    /// The welded vertices around the hole the ear leaves, in order: the edges of exactly one dropped ear triangle.
    /// </summary>
    static List<int> RootLoop(int[] indices, int[] weld, bool[] dropped, HashSet<int> ear)
    {
        var uses = new Dictionary<(int, int), int>();
        for (int t = 0; t < dropped.Length; t++)
        {
            if (!dropped[t] || !ear.Contains(weld[indices[3 * t]])) continue;

            for (int k = 0; k < 3; k++)
            {
                var edge = Edge(weld[indices[3 * t + k]], weld[indices[3 * t + (k + 1) % 3]]);
                uses[edge] = uses.GetValueOrDefault(edge) + 1;
            }
        }

        var next = new Dictionary<int, List<int>>();
        foreach (var ((a, b), _) in uses.Where(u => u.Value == 1))
        {
            next.TryAdd(a, []);
            next.TryAdd(b, []);
            next[a].Add(b);
            next[b].Add(a);
        }

        return Walk(next);
    }

    /// <summary>
    /// The one loop the edges make. Throws when they make anything else.
    /// </summary>
    static List<int> Walk(Dictionary<int, List<int>> next)
    {
        if (next.Count < 3 || next.Values.Any(n => n.Count != 2)) throw new InvalidDataException("the human ear has no single root loop");

        int start = next.Keys.First();
        var loop = new List<int> { start };
        int previous = -1;
        while (true)
        {
            int last = loop[^1];
            int step = next[last][0] == previous ? next[last][1] : next[last][0];
            if (step == start) break;

            previous = last;
            loop.Add(step);
        }

        if (loop.Count != next.Count) throw new InvalidDataException("the human ear's root is more than one loop");

        return loop;
    }

    #endregion

    #region Closing the hole

    /// <summary>
    /// One side's root loop, closed by a fan.
    /// </summary>
    sealed record Cap(List<int> Loop, float Sign);

    /// <summary>
    /// Pulls each root vertex that stands out of the skull beside it in to <see cref="RootReach"/> outside it.
    /// </summary>
    static void PullIn(Vector3[] positions, int[] weld, HashSet<int>[] neighbours, HashSet<int> ear, List<int> loop, float sign)
    {
        var at = new Dictionary<int, Vector3>();
        for (int v = 0; v < positions.Length; v++) at[weld[v]] = positions[v];

        foreach (int w in loop)
        {
            var outside = neighbours[w].Where(n => !ear.Contains(n)).ToList();
            if (outside.Count == 0) continue;

            float limit = outside.Average(n => sign * at[n].X) + RootReach;
            if (sign * at[w].X <= limit) continue;

            for (int v = 0; v < positions.Length; v++)
                if (weld[v] == w) positions[v].X = sign * limit;
        }
    }

    /// <summary>
    /// The head with the dropped triangles gone, unused vertices left out and the caps added, the poses' offsets carried over.
    /// </summary>
    static HumanHead Rebuilt(HumanHead head, Vector3[] positions, int[] weld, bool[] dropped, List<Cap> caps)
    {
        var builder = new HeadBuilder(head, positions);
        for (int t = 0; t < dropped.Length; t++)
            if (!dropped[t])
                foreach (int v in Corners(head.Indices, t)) builder.Keep(v);

        var corner = Enumerable.Range(0, positions.Length).GroupBy(v => weld[v]).ToDictionary(g => g.Key, g => g.First());
        var skin = SkinUv(head, positions, caps, corner);
        foreach (var cap in caps) AddFan(builder, positions, cap, corner, skin);

        return builder.Build();
    }

    /// <summary>
    /// The uv the caps take: the head's below the lowest root vertex of either ear (bare skin under the lobe, where heads paint no hair).
    /// </summary>
    static Vector2 SkinUv(HumanHead head, Vector3[] positions, List<Cap> caps, Dictionary<int, int> corner)
    {
        int lowest = caps.SelectMany(c => c.Loop).Select(w => corner[w]).MinBy(v => positions[v].Y);
        return head.Uvs[lowest];
    }

    /// <summary>
    /// Adds the fan closing one root loop: a triangle from each loop edge to the loop's middle, wound to face out of the head.
    /// </summary>
    static void AddFan(HeadBuilder builder, Vector3[] positions, Cap cap, Dictionary<int, int> corner, Vector2 skin)
    {
        var loop = cap.Loop.Select(w => corner[w]).ToList();
        var middle = loop.Aggregate(Vector3.Zero, (s, v) => s + positions[v]) / loop.Count;
        var outward = new Vector3(cap.Sign, 0, 0);
        int centre = builder.AddMiddle(loop, middle, skin);

        for (int i = 0; i < loop.Count; i++)
        {
            int a = loop[i], b = loop[(i + 1) % loop.Count];
            var normal = Vector3.Cross(positions[b] - positions[a], middle - positions[a]);
            if (Vector3.Dot(normal, outward) < 0) (a, b) = (b, a);

            builder.AddTriangle(builder.AddCopy(a, skin), builder.AddCopy(b, skin), centre);
        }
    }

    #endregion

    /// <summary>
    /// A triangle's three vertex indices.
    /// </summary>
    static IEnumerable<int> Corners(int[] indices, int t) => [indices[3 * t], indices[3 * t + 1], indices[3 * t + 2]];

    /// <summary>
    /// An edge with its ends in rising order.
    /// </summary>
    static (int, int) Edge(int a, int b) => a < b ? (a, b) : (b, a);
}
