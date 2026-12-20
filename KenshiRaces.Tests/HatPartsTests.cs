using Meitou.Data;
using Meitou.Data.Characters;
using Meitou.Data.Fcs;

namespace KenshiRaces.Tests;

/// <summary>
/// Head parts under hats (docs/kenshi-races.md "Head parts under hats"): every hat hides the part map's yellow, and a race whose setting is off
/// draws its body with the part map without it and keeps its head gear limit.
/// </summary>
public sealed class HatPartsTests
{
    [Fact]
    public void Hats_gain_the_head_part_bit_and_other_gear_is_left()
    {
        var hat = RaceRecordsTests.Armour("h1-test.mod", "Straw Hat", 3);
        hat.Ints["hide parts"] = 2;
        var done = RaceRecordsTests.Armour("h2-test.mod", "Ashland Hat", 3);
        done.Ints["hide parts"] = HatParts.Bit;
        var shirt = RaceRecordsTests.Armour("s1-test.mod", "Shirt", 8);
        var db = RaceRecordsTests.Load([hat, done, shirt]);

        Assert.Equal([("h1-test.mod", 2 | HatParts.Bit)], HatParts.HatEdits(db));
    }

    [Fact]
    public void Hats_hide_teal_and_leave_the_editors_yellow_to_other_races()
    {
        Assert.Equal(0x200, HatParts.Bit);
        Assert.Equal(0, HatParts.HatEdits(RaceRecordsTests.Load([RaceRecordsTests.Armour("h1-test.mod", "Rattan Hat", 3)])).Single().HideParts & 0x10);
    }

    [Fact]
    public void Every_body_with_head_parts_has_a_setting()
    {
        var switched = HatParts.Switches().SelectMany(s => s.Group.Subraces).ToHashSet();

        foreach (var subrace in Races.All.Where(s => s.Male?.HeadParts == true || s.Female?.HeadParts == true))
            Assert.Contains(subrace, switched);
    }

    [Fact]
    public void A_race_switched_off_draws_the_bare_part_map_and_keeps_its_hat_limit()
    {
        var db = RaceRecordsTests.Load([Race(Races.Bunny), Race(Races.Wolfkin)]);
        var settings = new KenshiRacesSettings { HatsHideLagovieraEars = false };
        var table = HatParts.Table(settings, db.Find);
        var bunny = db.Find(Races.BunnyRace)!;

        var body = HatParts.Extras(table, Context(bunny, true))!.Body!;
        Assert.Equal(Races.Bunny.Female!.BarePartMap, body.PartMap);
        Assert.Equal(Races.Bunny.Female.Mesh, body.Mesh);
        Assert.Equal(Races.Bunny.Female.Texture, body.Texture);
        Assert.Null(HatParts.Extras(table, Context(db.Find(Races.WolfkinRace)!, false)));
        Assert.False(table[Races.BunnyRace].Hidden());

        settings.HatsHideLagovieraEars = true;
        Assert.Null(HatParts.Extras(table, Context(bunny, true)));
        Assert.True(table[Races.BunnyRace].Hidden());
        Assert.False(table.ContainsKey(Races.ScorchBunnyRace));
    }

    [Fact]
    public void A_lifted_hat_limit_lets_any_hat_on_and_keeps_the_footwear_limit()
    {
        const string race = "hat-lift-test-race", hat = "h1-test.mod", sandals = "b2-test.mod";
        var refused = new Dictionary<string, HashSet<string>> { [race] = [hat, sandals] };
        bool on = false;
        RaceRules.LiftHatLimit([race], () => on);

        Assert.False(RaceRules.Allows(refused, [], [hat], hat, race));
        on = true;
        Assert.True(RaceRules.Allows(refused, [], [hat], hat, race));
        Assert.False(RaceRules.Allows(refused, [], [hat], sandals, race));
    }

    /// <summary>
    /// A subrace's RACE with its bodies' files.
    /// </summary>
    static FcsRecord Race(Subrace subrace)
    {
        var race = new FcsRecord { StringId = subrace.RaceId, RecordType = FcsRecordType.Race, Name = subrace.Name };
        foreach (var (g, female) in new[] { ("male", false), ("female", true) })
        {
            var body = subrace.Body(female);
            race.Filenames[$"{g} mesh"] = body.Mesh;
            race.Filenames[$"body texture {g}"] = body.Texture;
            race.Filenames[$"part map {g}"] = body.PartMap;
        }

        return race;
    }

    /// <summary>
    /// The extras context of a look of <paramref name="race"/>.
    /// </summary>
    static LookExtrasContext Context(GameRecord race, bool female) => new(new FcsRecord(), race, female, null);
}
