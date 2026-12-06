using System.Globalization;
using System.Numerics;
using BCnEncoder.Shared;
using StructureImport;

namespace RaceImport;

/// <summary>
/// Bakes a tail rigged as a chain of joints (a .glb whose root joint is the tail's base) into rigid meshes a code mod hangs on a body's pelvis and
/// swaps to wag it (docs/race-import.md "Tails"): <see cref="TailOptions.Steps"/> poses from fully bent one way to fully bent the other, each a
/// static Ogre mesh <c>&lt;stem&gt;_&lt;i&gt;.mesh</c>, and its colour <c>&lt;stem&gt;_d.dds</c>. Each mesh's origin is the tail's base, in the
/// game's units and the body's axes (Y up, +Z forward, as the race import keeps the model's), so the base turned by nothing hangs the tail as
/// modelled.
/// </summary>
public static class TailBake
{
    /// <summary>
    /// The largest side of the colour texture.
    /// </summary>
    const int TextureSide = 1024;

    /// <summary>
    /// Bakes <paramref name="model"/> into <paramref name="outFolder"/> as <paramref name="stem"/>; the log line.
    /// </summary>
    public static string Bake(string model, string outFolder, string stem, TailOptions options)
    {
        var tail = SourceBody.Load(model);
        var chain = Chain(tail);
        int root = chain[0];
        var rootPosition = tail.JointPositions[root];
        float drop = rootPosition.Y - tail.Positions.Min(p => p.Y);
        if (drop <= 0) throw new InvalidDataException($"{model}: the tail does not hang below its root joint");

        float scale = options.Length / drop;
        var follows = Follows(tail, chain);
        Directory.CreateDirectory(outFolder);
        for (int step = 0; step < options.Steps; step++)
        {
            float bend = Bend(step, options.Steps) * options.BendDegrees * MathF.PI / 180;
            var skin = Skinning(tail, chain, bend);
            var mesh = Posed(tail, follows, skin, rootPosition, scale);
            OgreMeshWriter.Write(mesh, MeshMath.Tangents(mesh), Path.Combine(outFolder, $"{stem}_{step}.mesh"));
        }

        WriteTexture(tail, outFolder, stem);
        return string.Create(CultureInfo.InvariantCulture,
            $"Tail {stem}: {tail.Positions.Length} vertices, {tail.Indices.Length / 3} triangles, chain of {chain.Count} joints, scale {scale:0.00}, "
            + $"{options.Steps} poses bent up to {options.BendDegrees:0} degrees either way");
    }

    /// <summary>
    /// Step <paramref name="step"/>'s bend as a share of the largest, from -1 (the first) to 1 (the last).
    /// </summary>
    public static float Bend(int step, int steps) => steps < 2 ? 0 : -1 + 2f * step / (steps - 1);

    /// <summary>
    /// The chain from the root joint (the skin's first joint without a parent) to the tip: at each joint, the child with the most joints below it.
    /// </summary>
    public static List<int> Chain(SourceBody tail)
    {
        int root = Array.IndexOf(tail.JointParents, -1);
        if (root < 0) throw new InvalidDataException("the tail's skin has no root joint");

        var chain = new List<int> { root };
        while (Children(tail, chain[^1]).OrderByDescending(c => Below(tail, c)).FirstOrDefault(-1) is var next and >= 0) chain.Add(next);
        return chain;
    }

    /// <summary>
    /// The joints whose parent is <paramref name="joint"/>.
    /// </summary>
    static IEnumerable<int> Children(SourceBody tail, int joint) =>
        Enumerable.Range(0, tail.JointParents.Length).Where(j => tail.JointParents[j] == joint);

    /// <summary>
    /// How many joints hang below <paramref name="joint"/>.
    /// </summary>
    static int Below(SourceBody tail, int joint) => Children(tail, joint).Sum(c => 1 + Below(tail, c));

    /// <summary>
    /// For each joint, the chain joint whose transform it takes: itself on the chain, else its nearest ancestor on it (a helper joint off the
    /// chain, such as one at the base, rides that).
    /// </summary>
    static int[] Follows(SourceBody tail, List<int> chain)
    {
        var follows = new int[tail.JointNames.Length];
        for (int j = 0; j < follows.Length; j++)
        {
            int up = j;
            while (up >= 0 && !chain.Contains(up)) up = tail.JointParents[up];
            follows[j] = up < 0 ? chain[0] : up;
        }

        return follows;
    }

    /// <summary>
    /// Each chain joint's transform from the rest pose: every joint after the root turns its share of <paramref name="bend"/> (radians) about the
    /// forward axis through it, carrying the joints below, so the whole tail curls sideways by <paramref name="bend"/> at its tip. The root stays.
    /// </summary>
    public static Dictionary<int, Matrix4x4> Skinning(SourceBody tail, List<int> chain, float bend)
    {
        var skin = new Dictionary<int, Matrix4x4> { [chain[0]] = Matrix4x4.Identity };
        float share = chain.Count > 1 ? bend / (chain.Count - 1) : 0;
        for (int k = 1; k < chain.Count; k++)
        {
            var pivot = tail.JointPositions[chain[k]];
            var turn = Matrix4x4.CreateTranslation(-pivot) * Matrix4x4.CreateRotationZ(share) * Matrix4x4.CreateTranslation(pivot);
            skin[chain[k]] = turn * skin[chain[k - 1]];
        }

        return skin;
    }

    /// <summary>
    /// The tail skinned by <paramref name="skin"/>, moved so the root joint is the origin and scaled to the game's units.
    /// </summary>
    static SurfaceMesh Posed(SourceBody tail, int[] follows, Dictionary<int, Matrix4x4> skin, Vector3 root, float scale)
    {
        var mesh = new SurfaceMesh { Look = new SurfaceLook() };
        for (int v = 0; v < tail.Positions.Length; v++)
        {
            var blend = Blend(tail.Influences[v], follows, skin);
            var position = (Vector3.Transform(tail.Positions[v], blend) - root) * scale;
            var normal = Vector3.TransformNormal(tail.Normals[v], blend);
            normal = normal.LengthSquared() > 0 ? Vector3.Normalize(normal) : Vector3.UnitY;
            mesh.Vertices.Add(new MeshVertex(position, normal, tail.Uvs[v]));
        }

        mesh.Indices.AddRange(tail.Indices);
        return mesh;
    }

    /// <summary>
    /// The weighted sum of a vertex's joints' transforms (the root's for an unweighted vertex).
    /// </summary>
    static Matrix4x4 Blend((int Joint, float Weight)[] influences, int[] follows, Dictionary<int, Matrix4x4> skin)
    {
        if (influences.Length == 0) return Matrix4x4.Identity;

        var sum = new Matrix4x4();
        foreach (var (joint, weight) in influences) sum += skin[follows[joint]] * weight;
        return sum;
    }

    /// <summary>
    /// The model's base colour as <c>&lt;stem&gt;_d.dds</c> (BC1), square, a power of two at most <see cref="TextureSide"/> on a side.
    /// </summary>
    static void WriteTexture(SourceBody tail, string outFolder, string stem)
    {
        var image = Rgba.Decode(tail.BaseColourImage ?? throw new InvalidDataException("the tail has no base colour texture"));
        int side = Rgba.TextureSide(Math.Max(image.Width, image.Height), TextureSide);
        DdsWriter.Write(image.Resized(side, side), CompressionFormat.Bc1, Path.Combine(outFolder, stem + "_d.dds"));
    }
}

/// <summary>
/// How a tail is baked (docs/race-import.md "Tails"): how far it hangs below its base once placed (game units), how many poses, and how far the
/// most bent pose curls the tip sideways (degrees).
/// </summary>
public sealed record TailOptions(float Length = 6.5f, int Steps = 9, float BendDegrees = 30)
{
    /// <summary>
    /// The options from the command line's optional arguments: <c>length=&lt;units&gt;</c>, <c>steps=&lt;n&gt;</c>, <c>bend=&lt;degrees&gt;</c>;
    /// null for anything else.
    /// </summary>
    public static TailOptions? Parse(IEnumerable<string> arguments)
    {
        var options = new TailOptions();
        foreach (string argument in arguments)
        {
            if (argument.Split('=', 2) is not [var name, var text] || !float.TryParse(text, CultureInfo.InvariantCulture, out float value)) return null;

            options = name switch
            {
                "length" when value > 0 => options with { Length = value },
                "steps" when value >= 2 && value == MathF.Floor(value) => options with { Steps = (int)value },
                "bend" when value >= 0 => options with { BendDegrees = value },
                _ => null,
            };
            if (options is null) return null;
        }

        return options;
    }
}
