namespace KenshiRaces.Tests;

/// <summary>
/// A body's options (docs/kenshi-races.md "Options"): the chosen part shows, every other one folds away by its pose.
/// </summary>
public sealed class RaceOptionsTests
{
    static readonly RaceOption Horns = new("horns", "Horns", ["None", "Ram horns", "Short horns"]);

    [Fact]
    public void The_chosen_part_stays_and_every_other_part_folds_away()
    {
        var extras = RaceOptions.Extras([Horns], _ => 2);

        Assert.NotNull(extras);
        Assert.Equal(new Dictionary<string, float> { ["horns_1_off"] = 1, ["horns_2_off"] = 0 }, extras.PoseWeights);
    }

    [Fact]
    public void None_folds_every_part_and_a_choice_out_of_range_is_clamped()
    {
        Assert.All(RaceOptions.Extras([Horns], _ => 0)!.PoseWeights!.Values, w => Assert.Equal(1, w));
        Assert.Equal(0, RaceOptions.Extras([Horns], _ => 9)!.PoseWeights!["horns_2_off"]);
    }

    [Fact]
    public void A_body_without_options_has_no_extras_and_the_tiefling_offers_its_horns()
    {
        Assert.Null(RaceOptions.Extras([], _ => 1));
        Assert.Equal(["None", "Ram horns", "Short horns"], Assert.Single(Races.Tiefling.Male!.Options).Choices);
        Assert.Equal(Races.Tiefling.Male!.Options, Races.Tiefling.Female!.Options);
    }
}
