using RaceImport;

namespace KenshiRaces.Tests;

/// <summary>
/// The plate tone mask (docs/race-import.md "Plate tone") tints a robot's light painted plates and leaves its dark joints and rust alone.
/// </summary>
public sealed class PlateToneTests
{
    [Theory]
    [InlineData(217, 199, 166, 255)]
    [InlineData(198, 173, 146, 255)]
    [InlineData(150, 80, 40, 0)]
    [InlineData(60, 60, 64, 0)]
    [InlineData(20, 20, 20, 0)]
    public void A_texel_is_tinted_by_how_light_and_plain_it_is(byte r, byte g, byte b, byte weight)
    {
        Assert.Equal(weight, PlateTone.Weight([r, g, b, 255], 0));
    }

    [Fact]
    public void The_weight_rises_smoothly_between_dark_and_light()
    {
        int[] weights = [.. Enumerable.Range(80, 60).Select(v => (int)PlateTone.Weight([(byte)v, (byte)v, (byte)v, 255], 0))];

        Assert.Equal(weights.Order(), weights);
        Assert.Contains(weights, w => w is > 0 and < 255);
    }
}
