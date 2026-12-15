using System.Numerics;
using Meitou.Data.Characters;

namespace KenshiRaces.Tests;

/// <summary>
/// A body's colours (docs/kenshi-races.md "Colours"): a colour row on the HAIR tab, and a tint over the part's disk once the player sets it.
/// </summary>
public sealed class RaceColoursTests
{
    [Fact]
    public void The_bunny_ears_get_a_colour_row_on_the_hair_tab()
    {
        var row = Assert.Single(RaceColours.Rows(Races.Bunny.Female!.Colours));

        Assert.Equal((EditorTab.Hair, "ears", LookRowKind.Colour), (row.Tab, row.Key, row.Kind));
    }

    [Fact]
    public void A_set_colour_tints_the_ear_tile_and_an_unset_one_leaves_the_fur_as_modelled()
    {
        var colours = Races.Bunny.Male!.Colours;

        Assert.Null(RaceColours.Extras(colours, _ => null));
        var tint = Assert.Single(RaceColours.Extras(colours, _ => new Vector3(1, 0.5f, 0))!.Tints);
        Assert.Equal((LookArea.Body, new Vector3(1, 0.5f, 0)), (tint.Area, tint.Colour));
    }

    [Fact]
    public void The_ear_disk_holds_the_fur_and_misses_the_pink_lining_and_the_body()
    {
        var ears = Assert.Single(Races.Bunny.Male!.Colours);

        // The ear tile: x 2048..2560 and y 0..512 of the 2560 by 2048 texture; the fur's uvs lie in the tile's middle 0.3..0.7, the lining's in 0.02..0.12.
        static Vector2 Tile(float u, float v) => new((2048 + 512 * u) / 2560f, 512 * v / 2048f);
        float full = ears.Radius * (1 - 0.2f);
        foreach (var corner in new[] { Tile(0.3f, 0.3f), Tile(0.7f, 0.3f), Tile(0.3f, 0.7f), Tile(0.7f, 0.7f) })
            Assert.True(Vector2.Distance(corner, ears.Centre) < full, $"fur at {corner} is not fully tinted");

        Assert.True(Vector2.Distance(Tile(0.12f, 0.12f), ears.Centre) > ears.Radius);
        Assert.True(ears.Centre.X - ears.Radius > 0.8f);
        Assert.True(ears.Centre.Y + ears.Radius < 0.25f);
    }
}
