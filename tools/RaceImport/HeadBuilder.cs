using System.Numerics;

namespace RaceImport;

/// <summary>
/// Builds a <see cref="HumanHead"/> from another's vertices: the ones kept, copies of them with another uv, and new ones blended from several,
/// each new vertex taking its sources' normal, weights and face pose offsets (<see cref="HumanEars"/>).
/// </summary>
sealed class HeadBuilder(HumanHead source, Vector3[] positions)
{
    /// <summary>
    /// For each source vertex kept as itself, its new index.
    /// </summary>
    readonly Dictionary<int, int> _kept = [];

    /// <summary>
    /// The new vertices, each the source vertices it blends (equal shares) with its own position and uv.
    /// </summary>
    readonly List<(int[] Sources, Vector3 Position, Vector2 Uv)> _vertices = [];

    /// <summary>
    /// The new triangles, three new indices each.
    /// </summary>
    readonly List<int> _indices = [];

    /// <summary>
    /// Keeps a source vertex's corner of a kept triangle (once per vertex) and the triangle's corner with it, in order.
    /// </summary>
    public void Keep(int vertex)
    {
        if (!_kept.TryGetValue(vertex, out int index))
        {
            index = _vertices.Count;
            _kept[vertex] = index;
            _vertices.Add(([vertex], positions[vertex], source.Uvs[vertex]));
        }

        _indices.Add(index);
    }

    /// <summary>
    /// A new vertex at a source vertex with another uv; returns its index.
    /// </summary>
    public int AddCopy(int vertex, Vector2 uv)
    {
        _vertices.Add(([vertex], positions[vertex], uv));
        return _vertices.Count - 1;
    }

    /// <summary>
    /// A new vertex at <paramref name="position"/> blending <paramref name="sources"/> equally; returns its index.
    /// </summary>
    public int AddMiddle(IReadOnlyList<int> sources, Vector3 position, Vector2 uv)
    {
        _vertices.Add(([.. sources], position, uv));
        return _vertices.Count - 1;
    }

    /// <summary>
    /// A triangle of three new vertices.
    /// </summary>
    public void AddTriangle(int a, int b, int c) => _indices.AddRange([a, b, c]);

    /// <summary>
    /// The head built.
    /// </summary>
    public HumanHead Build() => new()
    {
        Positions = [.. _vertices.Select(v => v.Position)],
        Normals = [.. _vertices.Select(v => Vector3.Normalize(v.Sources.Aggregate(Vector3.Zero, (s, i) => s + source.Normals[i])))],
        Uvs = [.. _vertices.Select(v => v.Uv)],
        Weights = [.. _vertices.Select(v => Weights(v.Sources))],
        Indices = [.. _indices],
        Poses = [.. source.Poses.Select(Pose)],
    };

    /// <summary>
    /// The equal blend of the sources' weights by bone.
    /// </summary>
    Dictionary<ushort, float> Weights(int[] sources)
    {
        var weights = new Dictionary<ushort, float>();
        foreach (int s in sources)
            foreach (var (bone, weight) in source.Weights[s])
                weights[bone] = weights.GetValueOrDefault(bone) + weight / sources.Length;

        return weights;
    }

    /// <summary>
    /// A face pose on the new vertices: each vertex's offset the mean of its sources' (none for a source the pose leaves still).
    /// </summary>
    MeshPose Pose(MeshPose pose)
    {
        var offsets = pose.Offsets.ToDictionary(o => o.Vertex, o => o.Offset);
        var moved = new List<(int, Vector3)>();
        for (int v = 0; v < _vertices.Count; v++)
        {
            var sources = _vertices[v].Sources;
            var sum = sources.Aggregate(Vector3.Zero, (s, i) => s + offsets.GetValueOrDefault(i));
            if (sources.Any(offsets.ContainsKey)) moved.Add((v, sum / sources.Length));
        }

        return pose with { Offsets = [.. moved] };
    }
}
