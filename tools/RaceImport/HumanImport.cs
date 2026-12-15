using BCnEncoder.Shared;
using Meitou.Data.Textures;
using StructureImport;

namespace RaceImport;

/// <summary>
/// The <c>human</c> command (docs/race-import.md "Human body"): the game's own human body of a rig, untouched, with parts merged into it, for a
/// race that keeps the human body (the tieflings: a Scorchlander's with horns). The mesh, its face poses and its weights are the game's; the parts
/// sit in a strip of tiles at the right of the game's textures (<see cref="AtlasLayout.Strip"/>), and an option's parts fold away by their poses.
/// </summary>
public static class HumanImport
{
    /// <summary>
    /// Fill of a tile without a normal map in the game's character normal layout: X (alpha) and Y (green) at the middle.
    /// </summary>
    static readonly (byte, byte, byte, byte) FlatNormal = (0, 128, 0, 128);

    /// <summary>
    /// Writes <c>&lt;stem&gt;.mesh</c>, <c>_d</c>, <c>_n</c>, <c>_n_skinny</c>, <c>_n_strong</c> and <c>_mask</c> <c>.dds</c> and <c>_parts.png</c> in
    /// <paramref name="outFolder"/>: the rig's human body (<paramref name="options"/>' rig) with its attached parts; returns a line for the log.
    /// </summary>
    public static string Import(string kenshiFolder, string outFolder, string stem, ImportOptions options)
    {
        var rig = options.Rig;
        var kenshi = KenshiSkeleton.Load(kenshiFolder, rig);
        var body = GameBody.Load(kenshiFolder, rig);
        if (options.Earless) body = HumanEars.WithHead(body, HumanEars.Remove(HumanHead.Load(kenshiFolder, rig)).Head);
        var parts = options.Attach.Select(Attachment.Load).ToArray();
        var (mesh, _) = Attachments.Apply(body, [.. Enumerable.Range(0, body.Positions.Length)], parts, kenshi, AtlasLayout.Strip);
        mesh = mesh with { Tangents = BodyImporter.Tangents(mesh.Positions, mesh.Normals, mesh.Uvs, mesh.Indices) };

        Directory.CreateDirectory(outFolder);
        SkinnedMeshWriter.Write(Path.Combine(outFolder, stem + ".mesh"), mesh, stem, rig.Skeleton);
        int side = WriteTextures(kenshiFolder, rig, parts, outFolder, stem);
        WritePartMap(kenshiFolder, rig, Path.Combine(outFolder, stem + "_parts.png"), parts);

        var folds = mesh.Poses.Where(p => p.Name.EndsWith("_off", StringComparison.Ordinal)).Select(p => p.Name);
        return $"Human body {stem} ({rig.Body}): {mesh.Positions.Length} vertices, {mesh.Indices.Length / 3} triangles, {parts.Length} parts attached, " +
            $"{mesh.Poses.Length} poses ({string.Join(", ", folds)} fold the options), textures {(int)(side * AtlasLayout.Strip.WidthPerSide)} x {side}";
    }

    /// <summary>
    /// The game's body textures of the rig, each widened by the parts' strip: colour with gloss (the parts' from their own images), the normal
    /// map and its skinny and strong variants (the parts' from their normal maps, else flat) and the skin-tone mask (no skin on the parts); returns
    /// the textures' height.
    /// </summary>
    static int WriteTextures(string kenshiFolder, HumanRig rig, Attachment[] parts, string outFolder, string stem)
    {
        string game = Path.GetFileNameWithoutExtension(rig.Body);
        var layout = AtlasLayout.Strip;
        var colour = GameTexture(kenshiFolder, game + "_body_diffuse.dds");
        int side = colour.Height;
        var partColour = parts.Select(p => (Rgba?)BodyTextures.Diffuse(Decode(p.BaseColourImage), OptionalDecode(p.MetallicRoughnessImage)));
        Write(BodyTextures.Atlas(layout, side, colour, partColour, default), outFolder, stem + "_d.dds");

        var partNormals = parts.Select(p => p.NormalImage is { } n ? (Rgba?)BodyTextures.Normal(Decode(n)) : null).ToArray();
        foreach (var (file, suffix) in new[] { ("_body_normal", "_n"), ("_body_normal_skinny", "_n_skinny"), ("_body_normal_muscular", "_n_strong") })
            Write(BodyTextures.Atlas(layout, side, GameTexture(kenshiFolder, game + file + ".dds"), partNormals, FlatNormal), outFolder, stem + suffix + ".dds");

        var mask = GameTexture(kenshiFolder, game + "_body_mask_HI.dds");
        DdsWriter.Write(BodyTextures.Atlas(layout, side, mask, parts.Select(_ => (Rgba?)null), (0, 0, 0, 255)), CompressionFormat.Bc1,
            Path.Combine(outFolder, stem + "_mask.dds"));
        return side;
    }

    /// <summary>
    /// The game's part map of the rig widened by the strip: the tiles of parts worn on the head (ears, horns) in <see cref="PartMap.HatPart"/>,
    /// which hats hide, the rest in no part. With any such part, the map without them goes to <see cref="PartMap.BarePath"/> too.
    /// </summary>
    static void WritePartMap(string kenshiFolder, HumanRig rig, string path, IReadOnlyList<Attachment> parts)
    {
        var human = Rgba.Decode(File.ReadAllBytes(KenshiSkeleton.GameFile(kenshiFolder, rig.Mask)));
        var hat = new Rgba(1, 1, (0xFF, 0xFF, 0x00, 0xFF));
        var tiles = parts.Select(p => p.Spec.Bones.Contains("Bip01 Head") ? hat : null).ToList();
        if (tiles.Any(t => t is not null))
            File.WriteAllBytes(PartMap.BarePath(path), PartMap.Png(BodyTextures.Atlas(AtlasLayout.Strip, human.Height, human, [], default)));

        File.WriteAllBytes(path, PartMap.Png(BodyTextures.Atlas(AtlasLayout.Strip, human.Height, human, tiles, default)));
    }

    /// <summary>
    /// A DDS texture of the game, decoded.
    /// </summary>
    static Rgba GameTexture(string kenshiFolder, string name)
    {
        var image = DdsDecoder.Decode(DdsReader.Read(File.ReadAllBytes(KenshiSkeleton.GameFile(kenshiFolder, name))));
        var rgba = new Rgba(image.Width, image.Height);
        image.Pixels.CopyTo(rgba.Pixels, 0);
        return rgba;
    }

    /// <summary>
    /// An encoded image (PNG or JPEG), decoded.
    /// </summary>
    static Rgba Decode(byte[] image) => Rgba.Decode(image);

    /// <summary>
    /// An encoded image decoded, null for none.
    /// </summary>
    static Rgba? OptionalDecode(byte[]? image) => image is null ? null : Rgba.Decode(image);

    /// <summary>
    /// Writes a texture as BC3 with mips.
    /// </summary>
    static void Write(Rgba image, string folder, string name) => DdsWriter.Write(image, CompressionFormat.Bc3, Path.Combine(folder, name));
}
