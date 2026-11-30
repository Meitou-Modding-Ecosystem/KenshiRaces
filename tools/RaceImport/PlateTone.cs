using BCnEncoder.Shared;
using StructureImport;

namespace RaceImport;

/// <summary>
/// The body mask of a body whose bright plates take the editor's skin tone (<c>platetone</c>, docs/race-import.md "Plate tone"): the base colour's
/// light, unsaturated texels (a robot's painted plates) white, its dark and rust-coloured ones black, blended between, so the tone multiplies the
/// plates and leaves the joints, rust and lights their own colour. Unlike <see cref="SkinTone"/> nothing is repainted.
/// </summary>
public static class PlateTone
{
    /// <summary>
    /// Side of the mask in pixels.
    /// </summary>
    public const int Side = 1024;

    /// <summary>
    /// A texel's score (luma less <see cref="RustWeight"/> times its saturation beyond <see cref="PlainSaturation"/>) at or below which it is not
    /// tinted, and at or above which it is fully.
    /// </summary>
    public const float Low = 0.32f, High = 0.46f;

    /// <summary>
    /// The saturation a plain plate reaches (<b>Observed</b>, chibot: the median plate texel 0.27, rust 0.48).
    /// </summary>
    public const float PlainSaturation = 0.25f;

    /// <summary>
    /// How much saturation beyond <see cref="PlainSaturation"/> lowers the score, so rust stays untinted.
    /// </summary>
    public const float RustWeight = 0.6f;

    /// <summary>
    /// Writes <c>&lt;stem&gt;_mask.dds</c> from the encoded base colour image; returns the share of the mask that is tinted at least half.
    /// </summary>
    public static float WriteMask(string folder, string stem, byte[] baseColour)
    {
        var colour = Rgba.Decode(baseColour).Resized(Side, Side);
        var mask = new Rgba(Side, Side, (0, 0, 0, 255));
        int tinted = 0;
        for (int i = 0; i < Side * Side; i++)
        {
            byte value = Weight(colour.Pixels, 4 * i);
            (mask.Pixels[4 * i], mask.Pixels[4 * i + 1], mask.Pixels[4 * i + 2]) = (value, value, value);
            if (value >= 128) tinted++;
        }

        DdsWriter.Write(mask, CompressionFormat.Bc1, Path.Combine(folder, stem + "_mask.dds"));
        return tinted / (float)(Side * Side);
    }

    /// <summary>
    /// The tint weight of the texel at <paramref name="i"/> (0 to 255): its score smoothstepped between <see cref="Low"/> and <see cref="High"/>.
    /// </summary>
    public static byte Weight(byte[] pixels, int i)
    {
        float r = pixels[i] / 255f, g = pixels[i + 1] / 255f, b = pixels[i + 2] / 255f;
        float max = MathF.Max(r, MathF.Max(g, b));
        float min = MathF.Min(r, MathF.Min(g, b));
        float saturation = max > 0 ? (max - min) / max : 0;
        float score = 0.299f * r + 0.587f * g + 0.114f * b - RustWeight * MathF.Max(saturation - PlainSaturation, 0);
        float t = Math.Clamp((score - Low) / (High - Low), 0, 1);
        return (byte)MathF.Round(255 * t * t * (3 - 2 * t));
    }
}
