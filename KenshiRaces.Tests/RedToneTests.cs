using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// The red tone mask (docs/race-import.md "Red tone") covers saturated red skin and leaves tan plates, cloth, greys and near-black alone.
/// </summary>
public sealed class RedToneTests
{
    [Theory]
    [InlineData(170, 50, 45, 255)]
    [InlineData(120, 30, 40, 255)]
    [InlineData(200, 60, 40, 255)]
    [InlineData(220, 190, 160, 0)]
    [InlineData(150, 110, 70, 0)]
    [InlineData(128, 128, 128, 0)]
    [InlineData(0, 0, 0, 0)]
    [InlineData(40, 120, 200, 0)]
    public void The_weight_is_full_on_red_skin_and_none_on_plates_cloth_and_greys(byte r, byte g, byte b, int weight)
    {
        Assert.Equal(weight, RedTone.Weight([r, g, b, 255], 0));
    }

    [Fact]
    public void The_weight_fades_from_red_to_orange()
    {
        int[] weights = [.. Enumerable.Range(0, 30).Select(h => (int)RedTone.Weight(Hued(h), 0))];

        Assert.Equal(weights.OrderDescending(), weights);
        Assert.Equal(255, weights[10]);
        Assert.Equal(0, weights[29]);
    }

    /// <summary>
    /// A saturated colour (saturation 0.8, value 0.8) of hue <paramref name="degrees"/> between red and yellow.
    /// </summary>
    static byte[] Hued(int degrees)
    {
        float max = 0.8f, min = 0.16f;
        float g = min + (max - min) * degrees / 60f;
        return [(byte)(max * 255), (byte)MathF.Round(g * 255), (byte)(min * 255), 255];
    }
}
