using System.Numerics;
using KenshiRaces.Introductions;
using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Data.World;

namespace KenshiRaces.Tests;

/// <summary>
/// The introducer's records (built from a synthetic data file standing in for the game) and the debug row's field.
/// </summary>
public sealed class IntroductionTests
{
    #region Records

    [Fact]
    public void The_introducer_is_a_Greenlander_in_armoured_rags_and_an_ashland_hat_with_his_talk()
    {
        var him = Records()[IntroducerData.Character];

        Assert.Equal(IntroducerData.Name, him.Name);
        Assert.Equal(RaceRecords.Greenlander, Assert.Single(him.References["race"]).TargetStringId);
        Assert.Equal([IntroducerData.ArmouredRags, IntroducerData.AshlandHat], him.References["clothing"].Select(r => r.TargetStringId));
        Assert.Equal(IntroducerData.Talk, Assert.Single(him.References["dialogue"]).TargetStringId);
        Assert.Equal(0, him.Ints["female chance"]);
        Assert.Empty(him.References["weapons"]);
    }

    [Fact]
    public void The_introducer_keeps_his_own_name_at_his_spawn() =>
        Assert.False(Records()[IntroducerData.Character].Bools["named"]);

    [Fact]
    public void Every_link_of_the_conversation_names_one_of_its_records()
    {
        var records = Records();
        var missing = records.Values
            .Where(r => r.RecordType is FcsRecordType.Dialogue or FcsRecordType.DialogueLine)
            .SelectMany(r => new[] { "lines", "conditions", "effects" }.SelectMany(list => r.References.GetValueOrDefault(list) ?? []))
            .Select(l => l.TargetStringId)
            .Where(id => !records.ContainsKey(id))
            .ToList();

        Assert.Empty(missing);
    }

    [Fact]
    public void Each_race_character_is_offered_for_the_price_only_while_none_is_on_its_way_and_its_subrace_is_loaded_and_pays_and_orders_it()
    {
        var records = Records();
        var picks = records.Values.Where(r => r.References.GetValueOrDefault("effects") is { Count: 2 }).ToList();

        foreach (var character in Races.All.SelectMany(s => s.Characters))
        {
            int number = IntroducerData.Number(character);
            var pick = Assert.Single(picks, p => p.References["effects"][1].Value0 == number);
            var conditions = pick.References["conditions"].Select(c => (records[c.TargetStringId].Ints["condition name"], c.Value0));
            Assert.Equal([(2, IntroducerData.Price), (IntroducerData.NoneOnTheWay, 1), (IntroducerData.RaceLoaded, 1)], conditions);
            var loaded = records[pick.References["conditions"][2].TargetStringId];
            var subrace = Races.All.Single(s => s.Characters.Contains(character));
            Assert.Equal(subrace.RaceId, IntroducerData.RaceOf(loaded.Ints["tag"]));
            Assert.Equal(8, records[pick.References["effects"][0].TargetStringId].Ints["action name"]);
            Assert.Equal(IntroducerData.Price, pick.References["effects"][0].Value0);
            Assert.Equal(IntroducerData.Introduce, records[pick.References["effects"][1].TargetStringId].Ints["action name"]);
        }
    }

    [Fact]
    public void Each_race_character_is_named_and_offered_in_words_never_by_its_spawn_name()
    {
        var unnamed = Races.All.SelectMany(s => s.Characters)
            .Where(c => !IntroducerData.Labels.ContainsKey(c.Id) || !IntroducerData.Characters.ContainsKey(c.Id))
            .Select(c => c.Name);

        Assert.Empty(unnamed);
    }

    [Fact]
    public void Each_race_is_offered_only_while_a_subrace_of_it_is_loaded()
    {
        var records = Records();
        var offer = records.Values.Single(r => r.Strings.GetValueOrDefault("text0")?.StartsWith("Ten thousand cats.") == true);
        var groupPicks = offer.References["lines"].Select(l => records[l.TargetStringId]).Where(l => l.References.ContainsKey("conditions")).ToList();

        Assert.Equal(Races.Groups.Count, groupPicks.Count);
        foreach (var (group, pick) in Races.Groups.Zip(groupPicks))
        {
            var link = Assert.Single(pick.References["conditions"]);
            var condition = records[link.TargetStringId];
            Assert.Equal(1, link.Value0);
            Assert.Equal(IntroducerData.GroupLoaded, condition.Ints["condition name"]);
            Assert.Same(group, Races.Groups[condition.Ints["tag"]]);
        }
    }

    [Fact]
    public void Asking_for_a_friend_gets_the_offer_while_none_is_on_its_way_else_a_refusal()
    {
        var records = Records();
        var ask = records.Values.Single(r => r.Strings.GetValueOrDefault("text0") == "Introduce me to one of your friends.");

        var answers = ask.References["lines"].Select(l => Assert.Single(records[l.TargetStringId].References["conditions"]).Value0);

        Assert.Equal([1, 0], answers);
    }

    [Fact]
    public void Each_race_character_has_a_squad_of_its_own_that_it_leads()
    {
        var records = Races.Groups.SelectMany(g => IntroducerData.ArrivalSquads(Game(), g)).ToDictionary(r => r.StringId);

        foreach (var character in Races.All.SelectMany(s => s.Characters))
        {
            var squad = records[IntroducerData.ArrivalSquad(character)];
            Assert.Equal(FcsRecordType.SquadTemplate, squad.RecordType);
            Assert.Equal(character.Id, Assert.Single(squad.References["leader"]).TargetStringId);
            Assert.Equal(IntroducerData.Drifters, Assert.Single(squad.References["faction"]).TargetStringId);
            Assert.Same(character, IntroducerData.Of(IntroducerData.Number(character)));
        }
    }

    [Fact]
    public void The_records_take_no_id_twice_nor_one_of_the_races_or_the_animation_library()
    {
        var squads = Races.Groups.SelectMany(g => IntroducerData.ArrivalSquads(Game(), g));
        var ids = IntroducerData.Build(Game()).Concat(squads).Select(r => r.StringId).ToList();
        var races = Races.All.SelectMany(s => s.Characters.Select(c => c.Id).Append(s.RaceId)).ToHashSet();
        var techniques = RaceAnimations.All.Select(a => a.TechniqueId).ToHashSet();

        Assert.Equal(ids.Count, ids.Distinct().Count());
        Assert.DoesNotContain(ids, races.Contains);
        Assert.DoesNotContain(ids, techniques.Contains);
    }

    #endregion

    #region Debug row

    [Theory]
    [InlineData("crabman", Races.CrabmanCharacter, false)]
    [InlineData("leomafemale hostile", Races.LeomaFemaleCharacter, true)]
    [InlineData("Leoma Female", Races.LeomaFemaleCharacter, false)]
    [InlineData("hostile crevan", Races.CrevanMaleCharacter, true)]
    [InlineData("midnightcrevanfemale", Races.MidnightCrevanFemaleCharacter, false)]
    [InlineData("valkyricrevan hostile", Races.ValkyriCrevanMaleCharacter, true)]
    [InlineData("valkyricrevanfemale", Races.ValkyriCrevanFemaleCharacter, false)]
    [InlineData("tiefling join", Races.TieflingMaleCharacter, false)]
    [InlineData("tieflingfemale", Races.TieflingFemaleCharacter, false)]
    [InlineData("crabqueen female", Races.CrabQueenCharacter, false)]
    [InlineData("beepbot hostile", Races.BeepbotCharacter, true)]
    [InlineData("katlon", Races.KatlonCharacter, false)]
    [InlineData("chibot hostile", Races.ChibotCharacter, true)]
    [InlineData("catlady", Races.CatladyCharacter, false)]
    [InlineData("shekdom hostile", Races.ShekdomMaleCharacter, true)]
    [InlineData("shekdomfemale", Races.ShekdomFemaleCharacter, false)]
    [InlineData("vulpan hostile", Races.VulpanMaleCharacter, true)]
    [InlineData("vulpanfemale", Races.VulpanFemaleCharacter, false)]
    [InlineData("duskvulpanfemale", Races.DuskVulpanFemaleCharacter, false)]
    [InlineData("cheropon hostile", Races.CheroponMaleCharacter, true)]
    [InlineData("cheroponfemale", Races.CheroponFemaleCharacter, false)]
    [InlineData("leviathan hostile", Races.LeviathanMaleCharacter, true)]
    [InlineData("leviathanfemale", Races.LeviathanFemaleCharacter, false)]
    [InlineData("scavmen hostile", Races.ScavmenCharacter, true)]
    [InlineData("inkol", Races.InkolCharacter, false)]
    [InlineData("bunnyfemale", Races.BunnyFemaleCharacter, false)]
    [InlineData("scorchbunnymale", Races.ScorchBunnyMaleCharacter, false)]
    public void The_spawn_field_names_a_character_or_a_subrace_and_hostile_or_not(string field, string id, bool hostile)
    {
        var parsed = SpawnRaceRow.Parse(field);

        Assert.Equal((id, hostile), (parsed?.Character.Id, parsed?.Hostile));
    }

    [Theory]
    [InlineData("")]
    [InlineData("hostile")]
    [InlineData("shek")]
    public void A_field_naming_no_race_spawns_nothing(string field) => Assert.Null(SpawnRaceRow.Parse(field));

    #endregion

    #region Bar

    [Fact]
    public void The_waystation_bar_comes_first_then_a_mods_bar_with_its_barman_then_other_bars()
    {
        int waystation = Introducer.Rank(Introducer.BarResidents, Introducer.Barman, 3, true);
        int replaced = Introducer.Rank("5030376-Universal Wasteland Expansion.mod", Introducer.Barman, 3, true);
        int otherBar = Introducer.Rank("1534422-rebirth.mod", "9-test.mod", 3, false);
        int counterOnly = Introducer.Rank("9-test.mod", null, 0, true);

        Assert.Equal([0, 1, 2, 3], [waystation, replaced, otherBar, counterOnly]);
    }

    [Theory]
    [InlineData("", null, 0)]
    [InlineData("2759027-Minor Factions Expansion.mod", "9-test.mod", 7)]
    public void A_building_without_a_bar_is_never_his_bar(string template, string? leader, int designation) =>
        Assert.Equal(-1, Introducer.Rank(template, leader, designation, false));

    [Fact]
    public void In_a_bar_with_no_general_or_bar_node_he_takes_another_node_before_a_bed_and_never_the_doorway()
    {
        var bed = new HomeSpot(HomeSpotKind.Bed, new Vector3(1, 0, 0), 0);
        var chair = new HomeSpot(HomeSpotKind.Chair, new Vector3(2, 0, 0), 0);
        var general = new HomeSpot(HomeSpotKind.General, new Vector3(3, 0, 0), 0);

        Assert.Equal(general.Position, Introducer.Inside(Bar([bed, chair, general])));
        Assert.Equal(chair.Position, Introducer.Inside(Bar([bed, chair])));
        Assert.Equal(bed.Position, Introducer.Inside(Bar([bed])));
        Assert.Null(Introducer.Inside(Bar([])));
    }

    static TownBuilding Bar(HomeSpot[] spots) => new("1-test", "2-test", "Bar", new Vector3(9, 0, 9), 0, false, true, spots);

    #endregion

    #region Game

    [Fact]
    public void The_spawn_rows_help_lists_only_the_races_whose_pack_is_loaded()
    {
        var vulpan = Races.Vulpan.Characters[0];
        var loaded = Game(new FcsRecord { StringId = vulpan.Id, RecordType = FcsRecordType.Character, Name = vulpan.Name });

        string usage = SpawnRaceRow.Usage(loaded);

        Assert.Contains("vulpanmale", usage);
        Assert.DoesNotContain("leomamale", usage);
        Assert.StartsWith("No race pack", SpawnRaceRow.Usage(Game()));
    }

    /// <summary>
    /// The introducer's records by id.
    /// </summary>
    static Dictionary<string, FcsRecord> Records() => IntroducerData.Build(Game()).ToDictionary(r => r.StringId);

    /// <summary>
    /// A data file with what the records copy and name: the Drifter, the Greenlander, the Drifters, Armoured Rags and an Ashland Hat.
    /// </summary>
    static GameDatabase Game(params FcsRecord[] extra)
    {
        var drifter = new FcsRecord { StringId = RaceRecords.Drifter, RecordType = FcsRecordType.Character, Name = RaceRecords.DrifterName };
        drifter.Ints["female chance"] = 50;
        drifter.References["weapons"] = [new FcsReference("9-test.mod", 1, 0, 0)];
        FcsRecord[] records =
        [
            drifter,
            new() { StringId = RaceRecords.Greenlander, RecordType = FcsRecordType.Race, Name = "Greenlander" },
            new() { StringId = IntroducerData.Drifters, RecordType = FcsRecordType.Faction, Name = "Drifters" },
            new() { StringId = IntroducerData.ArmouredRags, RecordType = FcsRecordType.Armour, Name = "Armoured Rags" },
            new() { StringId = IntroducerData.AshlandHat, RecordType = FcsRecordType.Armour, Name = "Ashland Hat" },
            new() { StringId = "9-test.mod", RecordType = FcsRecordType.Weapon, Name = "Sword" },
            .. extra,
        ];

        string path = Path.Combine(Directory.CreateTempSubdirectory("kenshiraces").FullName, "test.mod");
        var file = new FcsFile();
        file.Records.AddRange(records);
        FcsWriter.WriteFile(file, path);
        var order = new LoadOrder();
        order.Entries.Add(new LoadOrderEntry("test.mod", path));
        return GameDatabase.Load(order);
    }

    #endregion
}
