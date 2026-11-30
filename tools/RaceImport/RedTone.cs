using BCnEncoder.Shared;
using StructureImport;

namespace RaceImport;

/// <summary>
/// The body mask of a body whose red skin takes the editor's skin tone (<c>redtone</c>, docs/race-import.md "Red tone"): the base colour's
/// saturated red texels white, its tan plates, cloth and dark texels black, blended between, so the tone multiplies the red skin (head included)
/// down through darker reds to black and leaves the plates their own colour. Like <see cref="PlateTone"/> nothing is repainted.
/// </summary>
public static class RedTone
{
    /// <summary>
    /// The hue distance from pure red (degrees) within which a texel is fully red, and beyond which it is not red at all (<b>Observed</b>,
    /// Shekdom: the skin 0 to 15°, the plates and shorts 25 to 35°).
    /// </summary>
    public const float RedHue = 15, NotRedHue = 25;

    /// <summary>
    /// The saturation at or below which a texel is not tinted, and at or above which it is fully (<b>Observed</b>, Shekdom: the skin's median
    /// 0.79, the plates' 0.49 at their reddest).
    /// </summary>
    public const float Low = 0.3f, High = 0.45f;

    /// <summary>
    /// Writes <c>&lt;stem&gt;_mask.dds</c> from the encoded base colour image; returns the share of the mask that is tinted at least half.
    /// </summary>
    public static float WriteMask(string folder, string stem, byte[] baseColour)
    {
        var colour = Rgba.Decode(baseColour).Resized(PlateTone.Side, PlateTone.Side);
        var mask = new Rgba(PlateTone.Side, PlateTone.Side, (0, 0, 0, 255));
        int tinted = 0;
        for (int i = 0; i < PlateTone.Side * PlateTone.Side; i++)
        {
            byte value = Weight(colour.Pixels, 4 * i);
            (mask.Pixels[4 * i], mask.Pixels[4 * i + 1], mask.Pixels[4 * i + 2]) = (value, value, value);
            if (value >= 128) tinted++;
        }

        DdsWriter.Write(mask, CompressionFormat.Bc1, Path.Combine(folder, stem + "_mask.dds"));
        return tinted / (float)(PlateTone.Side * PlateTone.Side);
    }

    /// <summary>
    /// The tint weight of the texel at <paramref name="i"/> (0 to 255): how red its hue is times how saturated it is, each smoothstepped.
    /// </summary>
    public static byte Weight(byte[] pixels, int i)
    {
        float r = pixels[i] / 255f, g = pixels[i + 1] / 255f, b = pixels[i + 2] / 255f;
        float max = MathF.Max(r, MathF.Max(g, b));
        float min = MathF.Min(r, MathF.Min(g, b));
        if (max <= 0 || max == min) return 0;

        float saturation = (max - min) / max;
        float hue = Hue(r, g, b, max, max - min);
        float distance = MathF.Min(hue, 360 - hue);
        float red = Smooth((NotRedHue - distance) / (NotRedHue - RedHue));
        float strong = Smooth((saturation - Low) / (High - Low));
        return (byte)MathF.Round(255 * red * strong);
    }

    /// <summary>
    /// The hue in degrees (0 to 360) of a colour whose largest channel is <paramref name="max"/> and spread <paramref name="spread"/>.
    /// </summary>
    static float Hue(float r, float g, float b, float max, float spread)
    {
        float sector = max == r ? (g - b) / spread
            : max == g ? (b - r) / spread + 2
            : (r - g) / spread + 4;
        return (sector * 60 + 360) % 360;
    }

    /// <summary>
    /// Smoothstep of <paramref name="t"/> clamped to 0..1.
    /// </summary>
    static float Smooth(float t)
    {
        t = Math.Clamp(t, 0, 1);
        return t * t * (3 - 2 * t);
    }
}
