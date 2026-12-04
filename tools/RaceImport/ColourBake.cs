using System.Numerics;
using SharpGLTF.Schema2;
using StructureImport;

namespace RaceImport;

/// <summary>
/// The colour of a model's high-poly twin baked onto it (<c>colour=&lt;high.glb&gt;</c>, docs/race-import.md "Colour bake"). Meshy's rigged low poly
/// carries only a normal map baked from its original; the original (unrigged, hundreds of thousands of triangles) has the base colour and
/// metallic-roughness maps. Each texel of the low poly's uv layout takes the colour of the nearest original surface point that faces its way.
/// </summary>
public static class ColourBake
{
    #region Bake

    /// <summary>
    /// Side of the baked textures in pixels.
    /// </summary>
    public const int Side = 2048;

    /// <summary>
    /// How far a texel's uv triangle reaches past its edges, in barycentric share, so seams take colour on both sides.
    /// </summary>
    const float EdgeReach = 0.02f;

    /// <summary>
    /// How much a facing normal counts against distance when choosing among nearby original vertices, in model units per unit of cosine.
    /// </summary>
    const float Facing = 0.01f;

    /// <summary>
    /// <paramref name="body"/> with base colour and metallic-roughness baked from the high poly at <paramref name="highPath"/>, brought into the
    /// body's frame by their bounds' centres; its own normal map is kept. Returns the body and the median gap to the high poly.
    /// </summary>
    public static (SourceBody Body, float Gap) Apply(SourceBody body, string highPath)
    {
        var high = HighPoly.Load(highPath);
        var offset = Centre(body.Positions) - Centre(high.Positions);
        var grid = new PointGrid([.. high.Positions.Select(p => p + offset)]);
        var (sources, covered, gaps) = Lookups(body, high, grid);

        var colour = Sampled(high.BaseColour, high.Uvs, sources, covered);
        var metalRough = high.MetallicRoughness is { } mr ? Sampled(mr, high.Uvs, sources, covered) : null;
        float gap = gaps.Length > 0 ? gaps.Order().ElementAt(gaps.Length / 2) : 0;
        return (Copy(body, PartMap.Png(colour), metalRough is null ? body.MetallicRoughnessImage : PartMap.Png(metalRough)), gap);
    }

    /// <summary>
    /// For each texel the low poly's uvs cover: the high-poly vertex it takes its colour from; the coverage; each covered texel's distance to it.
    /// </summary>
    static (int[] Sources, bool[] Covered, float[] Gaps) Lookups(SourceBody body, HighPoly high, PointGrid grid)
    {
        var (points, normals, covered) = Rasterised(body);
        var sources = new int[Side * Side];
        var gaps = new List<float>();
        for (int i = 0; i < sources.Length; i++)
        {
            if (!covered[i]) continue;

            var (vertex, distance) = grid.Nearest(points[i], v => -Facing * Vector3.Dot(high.Normals[v], normals[i]));
            sources[i] = vertex;
            gaps.Add(distance);
        }

        return (sources, covered, [.. gaps]);
    }

    /// <summary>
    /// The low poly's surface point and normal under each texel of its uv layout, and which texels a triangle covers.
    /// </summary>
    static (Vector3[] Points, Vector3[] Normals, bool[] Covered) Rasterised(SourceBody body)
    {
        var points = new Vector3[Side * Side];
        var normals = new Vector3[Side * Side];
        var covered = new bool[Side * Side];
        for (int t = 0; t < body.Indices.Length; t += 3)
        {
            int a = body.Indices[t], b = body.Indices[t + 1], c = body.Indices[t + 2];
            foreach (var (texel, weights) in Texels(body.Uvs[a], body.Uvs[b], body.Uvs[c]))
            {
                points[texel] = weights.X * body.Positions[a] + weights.Y * body.Positions[b] + weights.Z * body.Positions[c];
                normals[texel] = Vector3.Normalize(weights.X * body.Normals[a] + weights.Y * body.Normals[b] + weights.Z * body.Normals[c]);
                covered[texel] = true;
            }
        }

        return (points, normals, covered);
    }

    /// <summary>
    /// The texels a uv triangle covers (with <see cref="EdgeReach"/>), each with its barycentric weights.
    /// </summary>
    static IEnumerable<(int Texel, Vector3 Weights)> Texels(Vector2 a, Vector2 b, Vector2 c)
    {
        var (pa, pb, pc) = (a * Side - new Vector2(0.5f), b * Side - new Vector2(0.5f), c * Side - new Vector2(0.5f));
        float det = (pb.X - pa.X) * (pc.Y - pa.Y) - (pc.X - pa.X) * (pb.Y - pa.Y);
        if (MathF.Abs(det) < 1e-9f) yield break;

        int x0 = Math.Max((int)MathF.Floor(MathF.Min(pa.X, MathF.Min(pb.X, pc.X))), 0);
        int x1 = Math.Min((int)MathF.Ceiling(MathF.Max(pa.X, MathF.Max(pb.X, pc.X))), Side - 1);
        int y0 = Math.Max((int)MathF.Floor(MathF.Min(pa.Y, MathF.Min(pb.Y, pc.Y))), 0);
        int y1 = Math.Min((int)MathF.Ceiling(MathF.Max(pa.Y, MathF.Max(pb.Y, pc.Y))), Side - 1);
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                float u = ((x - pa.X) * (pc.Y - pa.Y) - (pc.X - pa.X) * (y - pa.Y)) / det;
                float v = ((pb.X - pa.X) * (y - pa.Y) - (x - pa.X) * (pb.Y - pa.Y)) / det;
                if (u < -EdgeReach || v < -EdgeReach || 1 - u - v < -EdgeReach) continue;

                yield return (y * Side + x, new Vector3(1 - u - v, u, v));
            }
        }
    }

    /// <summary>
    /// The image at each covered texel's source vertex uv, the uncovered texels filled from the nearest covered one.
    /// </summary>
    static Rgba Sampled(Rgba image, Vector2[] uvs, int[] sources, bool[] covered)
    {
        var result = new Rgba(Side, Side, (0, 0, 0, 255));
        for (int i = 0; i < sources.Length; i++)
            if (covered[i]) Sample(image, uvs[sources[i]]).CopyTo(result.Pixels.AsSpan(4 * i, 4));

        Dilate(result.Pixels, covered);
        return result;
    }

    /// <summary>
    /// The image's pixel at a uv (nearest, wrapped).
    /// </summary>
    static ReadOnlySpan<byte> Sample(Rgba image, Vector2 uv)
    {
        int x = ((int)MathF.Floor(uv.X * image.Width) % image.Width + image.Width) % image.Width;
        int y = ((int)MathF.Floor(uv.Y * image.Height) % image.Height + image.Height) % image.Height;
        return image.Pixels.AsSpan(4 * (y * image.Width + x), 4);
    }

    /// <summary>
    /// Fills every uncovered texel from a covered neighbour, ring by ring, so mipmaps and filtering never reach black.
    /// </summary>
    static void Dilate(byte[] pixels, bool[] covered)
    {
        var filled = (bool[])covered.Clone();
        var frontier = Enumerable.Range(0, filled.Length).Where(i => filled[i]).ToList();
        while (frontier.Count > 0)
        {
            var next = new List<int>();
            foreach (int i in frontier)
            {
                foreach (int n in Neighbours(i))
                {
                    if (filled[n]) continue;

                    filled[n] = true;
                    pixels.AsSpan(4 * i, 4).CopyTo(pixels.AsSpan(4 * n, 4));
                    next.Add(n);
                }
            }

            frontier = next;
        }
    }

    /// <summary>
    /// A texel's four neighbours inside the image.
    /// </summary>
    static IEnumerable<int> Neighbours(int i)
    {
        int x = i % Side, y = i / Side;
        if (x > 0) yield return i - 1;
        if (x < Side - 1) yield return i + 1;
        if (y > 0) yield return i - Side;
        if (y < Side - 1) yield return i + Side;
    }

    /// <summary>
    /// The centre of the points' bounds.
    /// </summary>
    static Vector3 Centre(IReadOnlyCollection<Vector3> points) => (points.Aggregate(Vector3.Min) + points.Aggregate(Vector3.Max)) / 2;

    /// <summary>
    /// <paramref name="body"/> with new colour and metallic-roughness images.
    /// </summary>
    static SourceBody Copy(SourceBody body, byte[] colour, byte[]? metalRough) => new()
    {
        Positions = body.Positions,
        Normals = body.Normals,
        Uvs = body.Uvs,
        Indices = body.Indices,
        Influences = body.Influences,
        JointNames = body.JointNames,
        JointParents = body.JointParents,
        JointPositions = body.JointPositions,
        BaseColourImage = colour,
        MetallicRoughnessImage = metalRough,
        NormalImage = body.NormalImage,
    };

    #endregion

    #region High poly

    /// <summary>
    /// A high-poly model's vertices (in its file's frame) and its first material's colour images.
    /// </summary>
    sealed record HighPoly(Vector3[] Positions, Vector3[] Normals, Vector2[] Uvs, Rgba BaseColour, Rgba? MetallicRoughness)
    {
        /// <summary>
        /// Every triangle mesh's vertices of the file, placed by their nodes. Throws without a base colour texture.
        /// </summary>
        public static HighPoly Load(string path)
        {
            var model = ModelRoot.Load(path);
            var positions = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            Material? material = null;
            foreach (var node in model.LogicalNodes.Where(n => n.Mesh is not null))
            {
                foreach (var primitive in node.Mesh.Primitives.Where(p => p.DrawPrimitiveType == PrimitiveType.TRIANGLES))
                {
                    Add(primitive, node.WorldMatrix, positions, normals, uvs);
                    material ??= primitive.Material;
                }
            }

            var colour = SourceBody.Image(material?.FindChannel("BaseColor")) ?? throw new InvalidDataException($"{path}: no base colour texture");
            var metalRough = SourceBody.Image(material?.FindChannel("MetallicRoughness"));
            return new HighPoly([.. positions], [.. normals], [.. uvs], Rgba.Decode(colour), metalRough is null ? null : Rgba.Decode(metalRough));
        }

        /// <summary>
        /// Appends one primitive's vertices, placed by <paramref name="world"/>.
        /// </summary>
        static void Add(MeshPrimitive primitive, Matrix4x4 world, List<Vector3> positions, List<Vector3> normals, List<Vector2> uvs)
        {
            var p = primitive.GetVertexAccessor("POSITION").AsVector3Array();
            var n = primitive.GetVertexAccessor("NORMAL")?.AsVector3Array();
            var t = primitive.GetVertexAccessor("TEXCOORD_0")?.AsVector2Array();
            for (int i = 0; i < p.Count; i++)
            {
                positions.Add(Vector3.Transform(p[i], world));
                normals.Add(Vector3.Normalize(Vector3.TransformNormal(n?[i] ?? Vector3.UnitY, world)));
                uvs.Add(t?[i] ?? Vector2.Zero);
            }
        }
    }

    #endregion
}
