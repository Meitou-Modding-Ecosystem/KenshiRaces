using System.Numerics;
using BCnEncoder.Shared;
using StructureImport;

namespace RaceImport;

/// <summary>
/// The texture of a hairstyle split off a body (<see cref="HairSplit"/>, docs/race-import.md "Hair"). The game draws a hairstyle in one texture
/// channel times the hair colour, so the texture is the base colour's brightness along the hair's own colour (<see cref="Tint"/>), in every colour
/// channel with an opaque alpha; the hair colour at that tint gives back the model's look.
/// </summary>
public static class HairTexture
{
    /// <summary>
    /// Side of the texture in pixels.
    /// </summary>
    public const int Side = 1024;

    /// <summary>
    /// The hair's colour: the mean base colour under its vertices, scaled so its brightest channel is 1.
    /// </summary>
    public static Vector3 Tint(Rgba image, Vector2[] hairUvs)
    {
        var sum = hairUvs.Aggregate(Vector3.Zero, (total, uv) => total + Sample(image, uv));
        var mean = sum / Math.Max(hairUvs.Length, 1);
        float brightest = MathF.Max(mean.X, MathF.Max(mean.Y, mean.Z));
        return brightest > 0 ? mean / brightest : Vector3.One;
    }

    /// <summary>
    /// Writes <c>&lt;stem&gt;_hair.dds</c>: each texel's brightness along <paramref name="tint"/> (its projection onto it, at most 1).
    /// </summary>
    public static void Write(string folder, string stem, Rgba baseColour, Vector3 tint)
    {
        var colour = baseColour.Resized(Side, Side);
        var texture = new Rgba(Side, Side, (0, 0, 0, 255));
        for (int i = 0; i < Side * Side; i++)
        {
            byte value = Brightness(colour.Pixels, 4 * i, tint);
            (texture.Pixels[4 * i], texture.Pixels[4 * i + 1], texture.Pixels[4 * i + 2]) = (value, value, value);
        }

        DdsWriter.Write(texture, CompressionFormat.Bc1, Path.Combine(folder, stem + "_hair.dds"));
    }

    /// <summary>
    /// The brightness (0 to 255) of the texel at <paramref name="i"/> along <paramref name="tint"/>: its projection onto it, at most 1.
    /// </summary>
    public static byte Brightness(byte[] pixels, int i, Vector3 tint)
    {
        var texel = new Vector3(pixels[i], pixels[i + 1], pixels[i + 2]) / 255;
        return (byte)MathF.Round(255 * Math.Clamp(Vector3.Dot(texel, tint) / Vector3.Dot(tint, tint), 0, 1));
    }

    /// <summary>
    /// The colour <c>0xRRGGBB</c> of a tint, as a COLOR_DATA's <c>color 1</c> holds it.
    /// </summary>
    public static int Rgb(Vector3 tint) =>
        (int)MathF.Round(tint.X * 255) << 16 | (int)MathF.Round(tint.Y * 255) << 8 | (int)MathF.Round(tint.Z * 255);

    /// <summary>
    /// The image's colour at a uv (nearest texel, wrapped).
    /// </summary>
    static Vector3 Sample(Rgba image, Vector2 uv)
    {
        int x = ((int)MathF.Floor(uv.X * image.Width) % image.Width + image.Width) % image.Width;
        int y = ((int)MathF.Floor(uv.Y * image.Height) % image.Height + image.Height) % image.Height;
        int i = 4 * (y * image.Width + x);
        return new Vector3(image.Pixels[i], image.Pixels[i + 1], image.Pixels[i + 2]) / 255;
    }
}
