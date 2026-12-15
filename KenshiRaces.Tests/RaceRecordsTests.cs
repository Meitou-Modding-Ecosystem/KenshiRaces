using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Data.Gameplay.Bodies;

namespace KenshiRaces.Tests;

/// <summary>
/// A subrace's records are the game's Greenlander and Drifter with the bodies' files, no kit and the recruit talk, built from a synthetic data
/// file standing in for the game.
/// </summary>
public sealed class RaceRecordsTests
{
    [Fact]
    public void A_subrace_is_a_playable_Greenlander_with_each_genders_body()
    {
        var race = new FcsRecord { StringId = Races.LeomaRace, RecordType = FcsRecordType.Race, Name = "leoma" };

        RaceRecords.FillRace(race, Game(), Races.Leoma);

        Assert.Equal(1.25f, race.Floats["walk speed"]);
        foreach (string gender in new[] { "male", "female" })
        {
            string stem = @".\mods\KenshiRacesLeoma\items\races\kenshiraces_leoma" + gender;
            Assert.Equal(stem + ".mesh", race.Filenames[$"{gender} mesh"]);
            Assert.Equal(stem + "_d.dds", race.Filenames[$"body texture {gender}"]);
            Assert.Equal(stem + "_n.dds", race.Filenames[$"nm {gender}"]);
            Assert.Equal(stem + "_parts.png", race.Filenames[$"part map {gender}"]);
            Assert.Empty(race.References[$"heads {gender}"]);
        }

        Assert.False(race.Bools["single gender"]);
        Assert.True(race.Bools["no shirts"]);
        Assert.True(race.Bools["playable"]);
        Assert.True(race.Bools[RaceRecords.OffspringField]);
        Assert.Equal(RaceRecords.BustEditorLimits, race.Filenames["editor limits"]);
        Assert.Empty(race.References["hairs"]);
        Assert.Empty(race.References["hair colors"]);
        Assert.Contains(race.References["animation files"], f => f.TargetStringId == AnimationRecords.File);
    }

    [Fact]
    public void A_subrace_wearing_the_human_head_keeps_the_Greenlanders_heads_hair_and_random_faces_with_the_face_sliders()
    {
        var race = new FcsRecord { StringId = Races.BatfolkRace, RecordType = FcsRecordType.Race, Name = "batfolk" };

        RaceRecords.FillRace(race, Game(), Races.Batfolk);

        Assert.Equal("1-heads.mod", Assert.Single(race.References["heads male"]).TargetStringId);
        Assert.Equal("2-heads.mod", Assert.Single(race.References["heads female"]).TargetStringId);
        Assert.Equal("3-hair.mod", Assert.Single(race.References["hairs"]).TargetStringId);
        Assert.Equal(5, race.Ints["morph num"]);
        Assert.Equal(RaceRecords.FaceEditorLimits, race.Filenames["editor limits"]);
        Assert.False(race.Bools["single gender"]);
    }

    [Fact]
    public void A_Scorchlander_subrace_keeps_the_Scorchlanders_fields_and_heads_with_its_bodies_masks_normal_variants_and_tiefling_editor_limits()
    {
        var race = new FcsRecord { StringId = Races.TieflingRace, RecordType = FcsRecordType.Race, Name = "tiefling" };

        RaceRecords.FillRace(race, Game(), Races.Tiefling);

        const string folder = @".\mods\KenshiRacesTiefling\items\races\";
        Assert.Equal(folder + "kenshiraces_tieflingmale.mesh", race.Filenames["male mesh"]);
        Assert.Equal(folder + "kenshiraces_tieflingmale_mask.dds", race.Filenames["body mask male"]);
        Assert.Equal(folder + "kenshiraces_tieflingfemale_mask.dds", race.Filenames["body mask female"]);
        Assert.Equal(folder + "kenshiraces_tieflingmale_n_skinny.dds", race.Filenames["nm male skinny"]);
        Assert.Equal(folder + "kenshiraces_tieflingfemale_n_strong.dds", race.Filenames["nm female strong"]);
        Assert.Equal(RaceRecords.TieflingEditorLimits, race.Filenames["editor limits"]);
        Assert.Equal(0.9f, race.Floats["strength"]);
        Assert.Equal("6-heads.mod", Assert.Single(race.References["heads male"]).TargetStringId);
        Assert.False(race.Bools["single gender"]);
    }

    [Fact]
    public void The_chibots_plates_take_the_skin_tone_with_their_mask_and_the_plate_editor_limits()
    {
        var race = new FcsRecord { StringId = Races.ChibotRace, RecordType = FcsRecordType.Race, Name = "chibot" };

        RaceRecords.FillRace(race, Game(), Races.Chibot);

        Assert.Equal(@".\mods\KenshiRacesChibot\items\races\kenshiraces_chibot_mask.dds", race.Filenames["body mask male"]);
        Assert.Equal(RaceRecords.PlateEditorLimits, race.Filenames["editor limits"]);
    }

    [Fact]
    public void The_chibots_only_hairstyle_and_hair_colour_are_her_braids()
    {
        var race = new FcsRecord { StringId = Races.ChibotRace, RecordType = FcsRecordType.Race, Name = "chibot" };

        RaceRecords.FillRace(race, Game(), Races.Chibot);

        Assert.Equal(Races.ChibotBraids, Assert.Single(race.References["hairs"]).TargetStringId);
        Assert.Equal(Races.ChibotBraidColour, Assert.Single(race.References["hair colors"]).TargetStringId);
        Assert.Empty(race.References["heads male"]);
    }

    [Fact]
    public void A_body_hairstyle_is_a_hair_slot_attachment_with_its_mesh_and_texture_and_no_head_texture()
    {
        var body = Races.Chibot.Male!;
        var hair = new FcsRecord { StringId = Races.ChibotBraids, RecordType = FcsRecordType.Attachment, Name = "chibot hair" };
        var colour = new FcsRecord { StringId = Races.ChibotBraidColour, RecordType = FcsRecordType.ColorData, Name = "chibot hair" };

        RaceRecords.FillHair(hair, body);
        RaceRecords.FillHairColour(colour, body.Hair!);

        Assert.Equal(2, hair.Ints["attach slot"]);
        Assert.True(hair.Bools["playable"]);
        Assert.Equal(@".\mods\KenshiRacesChibot\items\races\kenshiraces_chibot_hair.mesh", hair.Filenames["mesh"]);
        Assert.Equal(@".\mods\KenshiRacesChibot\items\races\kenshiraces_chibot_hair.dds", hair.Filenames["texture map"]);
        Assert.Equal(hair.Filenames["mesh"], hair.Filenames["mesh female"]);
        Assert.False(hair.Filenames.ContainsKey("head texture"));
        Assert.Equal(0xFFC191, colour.Ints["color 1"]);
    }

    [Fact]
    public void A_subrace_without_a_skin_tone_has_no_body_mask()
    {
        var race = new FcsRecord { StringId = Races.BatfolkRace, RecordType = FcsRecordType.Race, Name = "batfolk" };

        RaceRecords.FillRace(race, Game(), Races.Batfolk);

        Assert.Equal("", race.Filenames["body mask male"]);
    }

    [Fact]
    public void A_subrace_with_its_own_head_has_no_heads_hair_or_random_faces()
    {
        var race = new FcsRecord { StringId = Races.LeomaRace, RecordType = FcsRecordType.Race, Name = "leoma" };

        RaceRecords.FillRace(race, Game(), Races.Leoma);

        Assert.Empty(race.References["heads male"]);
        Assert.Empty(race.References["heads female"]);
        Assert.Empty(race.References["hairs"]);
        Assert.Equal(0, race.Ints["morph num"]);
    }

    [Fact]
    public void A_single_gender_subrace_wears_its_one_body_for_both_and_names_no_normal_map_without_one()
    {
        var race = new FcsRecord { StringId = Races.CrabmanRace, RecordType = FcsRecordType.Race, Name = "crabman" };

        RaceRecords.FillRace(race, Game(), Races.Crabman);

        Assert.True(race.Bools["single gender"]);
        Assert.Equal(race.Filenames["male mesh"], race.Filenames["female mesh"]);
        Assert.Equal("", race.Filenames["nm male"]);
    }

    [Fact]
    public void A_subraces_traits_replace_the_Greenlanders_aptitudes_and_set_its_part_health_slots_and_fists()
    {
        var race = new FcsRecord { StringId = Races.CrabmanRace, RecordType = FcsRecordType.Race, Name = "crabman" };

        RaceRecords.FillRace(race, Game(), Races.Crabman);

        int[] good = [.. race.Ints.Where(p => p.Key.StartsWith("stats good")).Select(p => p.Value)];
        int[] bad = [.. race.Ints.Where(p => p.Key.StartsWith("stats bad")).Select(p => p.Value)];
        Assert.Equal([30, 21, 2, 19, 23, 3, 5], good);
        Assert.Equal(12, bad.Length);
        Assert.Equal(1.2f, race.Floats["strength"]);
        Assert.Equal([(80, 100), (40, 250), (140, 200), (80, 120)], race.References["combat anatomy"].Select(p => (p.Value0, p.Value1)));
        Assert.True(race.Bools["no hats"]);
        Assert.False(race.Bools["no shoes"]);
        Assert.Equal(Races.CrabFists, Assert.Single(race.References["fists lv1"]).TargetStringId);
        Assert.True(race.Bools[RaceRecords.NoWeaponsField]);
        Assert.Equal(0.8f, race.Floats[RaceRecords.DamageTakenField]);
    }

    [Theory]
    [InlineData("beepbot")]
    [InlineData("katlon")]
    [InlineData("chibot")]
    public void A_skeleton_subrace_copies_the_Skeletons_mechanics_with_its_own_body_and_gear_slots(string name)
    {
        var subrace = Races.All.Single(r => r.Name == name);
        var race = new FcsRecord { StringId = subrace.RaceId, RecordType = FcsRecordType.Race, Name = name };

        RaceRecords.FillRace(race, Game(), subrace);

        Assert.True(race.Bools["is robot"]);
        Assert.Equal(0, race.Floats["hunger rate"]);
        Assert.Equal(6, race.Ints["heal stat"]);
        Assert.Equal([28, 11], race.Ints.Where(p => p.Key.StartsWith("stats good")).Select(p => p.Value));
        Assert.Equal(200, Assert.Single(race.References["combat anatomy"]).Value1);
        Assert.Equal("robo-fists.mod", Assert.Single(race.References["fists lv1"]).TargetStringId);
        Assert.False(race.Bools["no hats"]);
        Assert.True(race.Bools["no shoes"]);
        Assert.Empty(race.References["heads male"]);
        Assert.Equal(subrace.Body(female: false).Mesh, race.Filenames["male mesh"]);
    }

    [Fact]
    public void The_beepbot_the_Kat_Lon_the_chibot_and_the_cat_lady_join_the_games_Skeleton_race_each_from_its_own_pack()
    {
        Assert.Equal([Races.Beepbot, Races.Katlon, Races.Chibot, Races.Catlady], Races.SkeletonRaces.Subraces);
        RaceGroup[] packs = [Races.BeepbotRaces, Races.KatlonRaces, Races.ChibotRaces, Races.CatladyRaces];
        Assert.All(packs, p => Assert.True(p.Existing && p.Id == Races.SkeletonGroup && p.Subraces.Count == 1));
        Assert.Equal("42903-rebirth.mod", Races.SkeletonRaces.Id);
        Assert.True(Races.SkeletonRaces.Existing);
        Assert.All(Races.Groups.Where(g => g != Races.SkeletonRaces && g != Races.ShekRaces), g => Assert.False(g.Existing));
        Assert.Same(Races.BeepbotTraits, Races.Katlon.Traits);
        Assert.Same(Races.BeepbotTraits, Races.Chibot.Traits);
        Assert.Same(Races.BeepbotTraits, Races.Catlady.Traits);
    }

    [Fact]
    public void The_subraces_keep_their_record_ids_so_saves_find_them()
    {
        Assert.Equal("16-KenshiRaces.mod", Races.BeepbotRace);
        Assert.Equal("20-KenshiRaces.mod", Races.BeepbotCharacter);
        Assert.Equal("47-KenshiRaces.mod", Races.KatlonRace);
        Assert.Equal("48-KenshiRaces.mod", Races.KatlonCharacter);
        Assert.Equal("49-KenshiRaces.mod", Races.ChibotRace);
        Assert.Equal("51-KenshiRaces.mod", Races.ChibotCharacter);
        Assert.Equal("52-KenshiRaces.mod", Races.CatladyRace);
        Assert.Equal("53-KenshiRaces.mod", Races.CatladyCharacter);
        Assert.Equal("56-KenshiRaces.mod", Races.ShekdomRace);
        Assert.Equal("57-KenshiRaces.mod", Races.ShekdomMaleCharacter);
        Assert.Equal("58-KenshiRaces.mod", Races.ShekdomFemaleCharacter);
        Assert.Equal("59-KenshiRaces.mod", Races.VulpanRace);
        Assert.Equal("60-KenshiRaces.mod", Races.VulpanGroup);
        Assert.Equal("61-KenshiRaces.mod", Races.VulpanMaleCharacter);
        Assert.Equal("62-KenshiRaces.mod", Races.VulpanFemaleCharacter);
        Assert.Equal("72-KenshiRaces.mod", Races.DuskVulpanRace);
        Assert.Equal("73-KenshiRaces.mod", Races.DuskVulpanMaleCharacter);
        Assert.Equal("74-KenshiRaces.mod", Races.DuskVulpanFemaleCharacter);
        Assert.Equal("64-KenshiRaces.mod", Races.CheroponRace);
        Assert.Equal("65-KenshiRaces.mod", Races.CheroponGroup);
        Assert.Equal("66-KenshiRaces.mod", Races.CheroponMaleCharacter);
        Assert.Equal("67-KenshiRaces.mod", Races.CheroponFemaleCharacter);
        Assert.Equal("68-KenshiRaces.mod", Races.LeviathanRace);
        Assert.Equal("69-KenshiRaces.mod", Races.LeviathanGroup);
        Assert.Equal("70-KenshiRaces.mod", Races.LeviathanMaleCharacter);
        Assert.Equal("71-KenshiRaces.mod", Races.LeviathanFemaleCharacter);
        Assert.Equal("75-KenshiRaces.mod", Races.MidnightCrevanRace);
        Assert.Equal("76-KenshiRaces.mod", Races.MidnightCrevanMaleCharacter);
        Assert.Equal("77-KenshiRaces.mod", Races.MidnightCrevanFemaleCharacter);
        Assert.Equal("78-KenshiRaces.mod", Races.ScavmenRace);
        Assert.Equal("79-KenshiRaces.mod", Races.ScavmenGroup);
        Assert.Equal("80-KenshiRaces.mod", Races.ScavmenCharacter);
        Assert.Equal("81-KenshiRaces.mod", Races.ValkyriCrevanRace);
        Assert.Equal("82-KenshiRaces.mod", Races.ValkyriCrevanMaleCharacter);
        Assert.Equal("83-KenshiRaces.mod", Races.ValkyriCrevanFemaleCharacter);
        Assert.Equal("88-KenshiRaces.mod", Races.InkolRace);
        Assert.Equal("89-KenshiRaces.mod", Races.InkolGroup);
        Assert.Equal("90-KenshiRaces.mod", Races.InkolCharacter);
        Assert.Equal("91-KenshiRaces.mod", Races.BunnyRace);
        Assert.Equal("92-KenshiRaces.mod", Races.BunnyGroup);
        Assert.Equal("93-KenshiRaces.mod", Races.BunnyMaleCharacter);
        Assert.Equal("94-KenshiRaces.mod", Races.BunnyFemaleCharacter);
        Assert.Equal("95-KenshiRaces.mod", Races.ScorchBunnyRace);
        Assert.Equal("96-KenshiRaces.mod", Races.ScorchBunnyMaleCharacter);
        Assert.Equal("97-KenshiRaces.mod", Races.ScorchBunnyFemaleCharacter);
    }

    [Fact]
    public void The_midnight_Crevan_are_a_Crevan_subrace_with_their_own_bodies_and_traits()
    {
        Assert.Equal([Races.Crevan, Races.MidnightCrevan, Races.ValkyriCrevan], Races.CrevanRaces.Subraces);
        Assert.False(Races.MidnightCrevan.SingleGender);
        Assert.Equal(Races.CrevanFolder, Races.MidnightCrevan.Male!.Folder);
        Assert.Equal(Races.CrevanFolder, Races.MidnightCrevan.Female!.Folder);
        Assert.NotEqual(Races.Crevan.Male!.Stem, Races.MidnightCrevan.Male.Stem);
        Assert.NotEqual(Races.Crevan.Female!.Stem, Races.MidnightCrevan.Female.Stem);
        Assert.Same(Races.MidnightCrevanTraits, Races.MidnightCrevan.Traits);
    }

    [Fact]
    public void The_Vulpan_are_a_race_of_the_editor_from_their_own_pack()
    {
        Assert.Equal([Races.Vulpan, Races.DuskVulpan], Races.VulpanRaces.Subraces);
        Assert.False(Races.VulpanRaces.Existing);
        Assert.Contains(Races.VulpanRaces, Races.Packs);
        Assert.Contains(Races.VulpanRaces, Races.Groups);
        Assert.Equal(Races.VulpanFolder, Races.Vulpan.Male!.Folder);
        Assert.False(Races.Vulpan.SingleGender);
        Assert.Equal(Races.VulpanFolder, Races.Vulpan.Female!.Folder);
    }

    [Fact]
    public void The_Vulpan_are_quick_at_thievery_slow_at_labour_and_smithing_and_barefoot()
    {
        var race = new FcsRecord { StringId = Races.VulpanRace, RecordType = FcsRecordType.Race, Name = "vulpan" };

        RaceRecords.FillRace(race, Game(), Races.Vulpan);

        int[] thievery = [.. new[] { StatsEnumerated.Stealth, StatsEnumerated.Lockpicking, StatsEnumerated.Thieving, StatsEnumerated.Assassination }
            .Select(s => (int)s)];
        int[] labour =
        [
            .. new[]
                {
                    StatsEnumerated.Labouring, StatsEnumerated.Farming, StatsEnumerated.SmithingWeapon, StatsEnumerated.SmithingArmour,
                    StatsEnumerated.SmithingBow,
                }
                .Select(s => (int)s),
        ];
        Assert.Equal(thievery, race.Ints.Where(p => p.Key.StartsWith("stats good")).Select(p => p.Value));
        Assert.Equal(labour, race.Ints.Where(p => p.Key.StartsWith("stats bad")).Select(p => p.Value));
        Assert.True(race.Bools["no shoes"]);
        Assert.False(race.Bools["no hats"]);
        Assert.False(race.Bools["single gender"]);
        foreach (string gender in new[] { "male", "female" })
            Assert.Equal(@".\mods\KenshiRacesVulpan\items\races\kenshiraces_vulpan" + gender + ".mesh", race.Filenames[$"{gender} mesh"]);
    }

    [Fact]
    public void The_Leoma_Crevan_Vulpan_Cheropon_and_Leviathan_offer_the_breast_size_slider()
    {
        Subrace[] bust = [Races.Leoma, Races.Crevan, Races.MidnightCrevan, Races.ValkyriCrevan, Races.Vulpan, Races.DuskVulpan, Races.Cheropon, Races.Leviathan];
        foreach (var subrace in bust)
        {
            var race = new FcsRecord { StringId = "1-test.mod", RecordType = FcsRecordType.Race, Name = subrace.Name };
            RaceRecords.FillRace(race, Game(), subrace);

            Assert.Equal(RaceRecords.BustEditorLimits, race.Filenames["editor limits"]);
        }

        Assert.DoesNotContain(Races.All.Where(s => !bust.Contains(s)), s => s.Female?.BustSlider == true);
    }

    [Fact]
    public void Each_Crevan_subrace_shows_its_own_Shadow_Creed_in_the_editor_and_the_others_keep_their_models_description()
    {
        foreach (var (subrace, lore) in new[] { (Races.Crevan, RaceLore.Crevan), (Races.MidnightCrevan, RaceLore.MidnightCrevan),
            (Races.ValkyriCrevan, RaceLore.ValkyriCrevan) })
        {
            var race = new FcsRecord { StringId = subrace.RaceId, RecordType = FcsRecordType.Race, Name = subrace.Name };
            RaceRecords.FillRace(race, Game(), subrace);

            Assert.Equal(lore, race.Strings["description"]);
            Assert.DoesNotContain(';', lore);
            Assert.DoesNotContain('-', lore);
        }

        var leoma = new FcsRecord { StringId = Races.LeomaRace, RecordType = FcsRecordType.Race, Name = "leoma" };
        RaceRecords.FillRace(leoma, Game(), Races.Leoma);
        Assert.NotEqual(RaceLore.Crevan, leoma.Strings.GetValueOrDefault("description"));
    }

    [Fact]
    public void The_midnight_Crevan_trade_the_thieving_skills_for_science_and_crafting_and_keep_the_Crevan_penalties()
    {
        StatsEnumerated[] thieving = [StatsEnumerated.Stealth, StatsEnumerated.Lockpicking, StatsEnumerated.Thieving, StatsEnumerated.Assassination];
        StatsEnumerated[] crafts = [StatsEnumerated.Science, StatsEnumerated.Engineering, StatsEnumerated.SmithingWeapon,
            StatsEnumerated.SmithingArmour, StatsEnumerated.SmithingBow];
        var traits = Races.MidnightCrevan.Traits!;

        Assert.All(thieving, s => Assert.DoesNotContain(s, traits.Good));
        Assert.All(crafts, s => Assert.Contains(s, traits.Good));
        Assert.Equal(Races.CrevanTraits.Bad, traits.Bad);
        Assert.Equal(Races.CrevanTraits.Health, traits.Health);
        Assert.Same(Races.CrevanTraits, Races.Crevan.Traits);
    }

    [Fact]
    public void The_valkyri_Crevan_fight_with_katanas_hackers_and_polearms_but_lack_toughness_science_and_thieving()
    {
        StatsEnumerated[] good = [StatsEnumerated.Katanas, StatsEnumerated.Hackers, StatsEnumerated.Polearms, StatsEnumerated.Strength,
            StatsEnumerated.Dexterity];
        StatsEnumerated[] bad = [StatsEnumerated.Toughness, StatsEnumerated.Science, StatsEnumerated.Stealth, StatsEnumerated.Lockpicking,
            StatsEnumerated.Thieving, StatsEnumerated.Assassination];
        var traits = Races.ValkyriCrevan.Traits!;

        Assert.All(good, s => Assert.Contains(s, traits.Good));
        Assert.All(bad, s => Assert.Contains(s, traits.Bad));
        Assert.Empty(traits.Good.Intersect(traits.Bad));
        Assert.Equal(Races.CrevanTraits.Health, traits.Health);
        Assert.Same(Races.ValkyriCrevanTraits, traits);
        Assert.Equal(Races.CrevanFolder, Races.ValkyriCrevan.Male!.Folder);
        Assert.True(Races.ValkyriCrevan.Female!.BustSlider);
    }

    [Fact]
    public void The_Vulpan_wear_only_head_gear_that_leaves_the_ears_free()
    {
        var race = new FcsRecord { StringId = Races.VulpanRace, RecordType = FcsRecordType.Race, Name = "vulpan" };
        RaceRecords.FillRace(race, Game(), Races.Vulpan);
        string[] free = ["Bandana", "Black Bandana", "Hachigane", "Paladin's Heavy Hachigane", "Square Goggles", "Ashlander Stormgoggles",
            "Armoured Face Plates", "Skeleton Mask"];
        string[] closed = ["Masked Helmet", "Ninja Zukin", "Straw Hat", "Ashland Hat", "Turban", "Mask 1"];
        var hats = free.Concat(closed).Select((name, i) => Armour($"h{i}-test.mod", name, 3));
        var db = Load([race, .. hats]);

        var refused = RaceRules.RefusedBy(db.Find(Races.VulpanRace)!, [.. db.OfType(FcsRecordType.Armour)], []);

        Assert.Equal(closed.Order(), db.OfType(FcsRecordType.Armour).Where(a => refused.Contains(a.StringId)).Select(a => a.Name).Order());
    }

    [Fact]
    public void The_Cheropon_are_a_race_of_the_editor_from_their_own_pack_with_wings_and_tails()
    {
        Assert.Equal([Races.Cheropon], Races.CheroponRaces.Subraces);
        Assert.False(Races.CheroponRaces.Existing);
        Assert.Contains(Races.CheroponRaces, Races.Packs);
        Assert.Contains(Races.CheroponRaces, Races.Groups);
        Assert.False(Races.Cheropon.SingleGender);
        Assert.Equal(Races.CheroponFolder, Races.Cheropon.Male!.Folder);
        Assert.Equal(Races.CheroponFolder, Races.Cheropon.Female!.Folder);
        Assert.Equal("kenshiraces_cheropontail", Races.Cheropon.Male.Tail!.Stem);
        Assert.Equal("kenshiraces_cheropontail", Races.Cheropon.Female.Tail!.Stem);
    }

    [Fact]
    public void The_Cheropon_go_barefoot_and_keep_their_ears_free()
    {
        var race = new FcsRecord { StringId = Races.CheroponRace, RecordType = FcsRecordType.Race, Name = "cheropon" };

        RaceRecords.FillRace(race, Game(), Races.Cheropon);

        Assert.True(race.Bools["no shoes"]);
        Assert.False(race.Bools["single gender"]);
        Assert.Equal(Races.VulpanTraits.HatsOnly, Races.CheroponTraits.HatsOnly);
        foreach (string gender in new[] { "male", "female" })
            Assert.Equal(@".\mods\KenshiRacesCheropon\items\races\kenshiraces_cheropon" + gender + ".mesh", race.Filenames[$"{gender} mesh"]);
    }

    [Fact]
    public void The_Leviathan_are_a_race_of_the_editor_from_their_own_pack()
    {
        Assert.Equal([Races.Leviathan], Races.LeviathanRaces.Subraces);
        Assert.False(Races.LeviathanRaces.Existing);
        Assert.Contains(Races.LeviathanRaces, Races.Packs);
        Assert.Contains(Races.LeviathanRaces, Races.Groups);
        Assert.False(Races.Leviathan.SingleGender);
        Assert.Equal(Races.LeviathanFolder, Races.Leviathan.Male!.Folder);
        Assert.Equal(Races.LeviathanFolder, Races.Leviathan.Female!.Folder);
        Assert.True(Races.Leviathan.Female.BustSlider);
    }

    [Fact]
    public void The_Scavmen_are_a_single_gender_race_of_the_editor_from_their_own_pack()
    {
        Assert.Equal([Races.Scavmen], Races.ScavmenRaces.Subraces);
        Assert.False(Races.ScavmenRaces.Existing);
        Assert.Contains(Races.ScavmenRaces, Races.Packs);
        Assert.Contains(Races.ScavmenRaces, Races.Groups);
        Assert.True(Races.Scavmen.SingleGender);
        Assert.Equal(Races.ScavmenFolder, Races.Scavmen.Male!.Folder);
        Assert.Equal(Races.ScavmenCharacter, Races.Scavmen.Characters.Single().Id);
    }

    [Fact]
    public void The_Scavmen_shoot_craft_and_heal_well_fight_poorly_and_keep_the_Greenlanders_health()
    {
        StatsEnumerated[] good = [StatsEnumerated.Dexterity, StatsEnumerated.SmithingWeapon, StatsEnumerated.SmithingArmour,
            StatsEnumerated.SmithingBow, StatsEnumerated.Robotics, StatsEnumerated.Medic, StatsEnumerated.Crossbows, StatsEnumerated.Turrets,
            StatsEnumerated.FriendlyFire];
        StatsEnumerated[] bad = [StatsEnumerated.Strength, StatsEnumerated.Toughness, StatsEnumerated.MeleeAttack, StatsEnumerated.MeleeDefence,
            StatsEnumerated.Dodge, StatsEnumerated.MartialArts, StatsEnumerated.Katanas, StatsEnumerated.Sabres, StatsEnumerated.Hackers,
            StatsEnumerated.HeavyWeapons, StatsEnumerated.Blunt, StatsEnumerated.Polearms];
        var race = new FcsRecord { StringId = Races.ScavmenRace, RecordType = FcsRecordType.Race, Name = "scavmen" };

        RaceRecords.FillRace(race, Game(), Races.Scavmen);

        Assert.Equal(good, Races.ScavmenTraits.Good);
        Assert.Equal(bad, Races.ScavmenTraits.Bad);
        Assert.Null(Races.ScavmenTraits.Health);
        Assert.Equal(RaceModel.Greenlander, Races.ScavmenTraits.Model);
        Assert.True(race.Bools["single gender"]);
        Assert.True(race.Bools["no hats"]);
        Assert.True(race.Bools["no shoes"]);
        Assert.Equal(@".\mods\KenshiRacesScavmen\items\races\kenshiraces_scavmen.mesh", race.Filenames["male mesh"]);
        Assert.Equal(RaceLore.Scavmen, race.Strings["description"]);
        Assert.Contains("Shun", RaceLore.Scavmen);
        Assert.Contains("spiders", RaceLore.Scavmen);
        Assert.DoesNotContain(';', RaceLore.Scavmen);
        Assert.DoesNotContain('-', RaceLore.Scavmen);
    }

    [Fact]
    public void The_Inkol_are_a_single_gender_race_of_the_editor_from_their_own_pack_and_wear_no_hats()
    {
        var race = new FcsRecord { StringId = Races.InkolRace, RecordType = FcsRecordType.Race, Name = "inkol" };

        RaceRecords.FillRace(race, Game(), Races.Inkol);

        Assert.Equal([Races.Inkol], Races.InkolRaces.Subraces);
        Assert.False(Races.InkolRaces.Existing);
        Assert.Contains(Races.InkolRaces, Races.Packs);
        Assert.Contains(Races.InkolRaces, Races.Groups);
        Assert.Equal(Races.InkolCharacter, Races.Inkol.Characters.Single().Id);
        Assert.True(race.Bools["single gender"]);
        Assert.True(race.Bools["no hats"]);
        Assert.Equal(@".\mods\KenshiRacesInkol\items\races\kenshiraces_inkol.mesh", race.Filenames["male mesh"]);
    }

    [Fact]
    public void The_Inkol_swim_tinker_and_pick_locks_fumble_human_weapons_have_soft_limbs_and_eat_little()
    {
        var race = new FcsRecord { StringId = Races.InkolRace, RecordType = FcsRecordType.Race, Name = "inkol" };

        RaceRecords.FillRace(race, Game(), Races.Inkol);

        Assert.Contains((int)StatsEnumerated.Swimming, Values(race, "stats good"));
        Assert.Contains((int)StatsEnumerated.Lockpicking, Values(race, "stats good"));
        Assert.Contains((int)StatsEnumerated.Turrets, Values(race, "stats good"));
        Assert.Contains((int)StatsEnumerated.Crossbows, Values(race, "stats bad"));
        Assert.Contains((int)StatsEnumerated.Athletics, Values(race, "stats bad"));
        Assert.Equal(1, race.Floats["strength"]);
        Assert.Equal([100, 80, 120, 80], race.References["combat anatomy"].Select(r => r.Value1));
        Assert.Equal(1.4f, race.Floats["hunger rate"], 4);
        Assert.Equal(RaceLore.Inkol, race.Strings["description"]);
        Assert.Contains("Leviathan", RaceLore.Inkol);
        Assert.DoesNotContain(';', RaceLore.Inkol);
        Assert.DoesNotContain('-', RaceLore.Inkol);
    }

    [Fact]
    public void The_Lagoviera_are_strong_farmers_with_heavy_weapons_and_crossbows_and_outcasts_from_their_forests()
    {
        var race = new FcsRecord { StringId = Races.ScorchBunnyRace, RecordType = FcsRecordType.Race, Name = "scorchlagoviera" };

        RaceRecords.FillRace(race, Game(), Races.ScorchBunny);

        Assert.Equal(1.2f, race.Floats["strength"]);
        Assert.Contains((int)StatsEnumerated.HeavyWeapons, Values(race, "stats good"));
        Assert.Contains((int)StatsEnumerated.Farming, Values(race, "stats good"));
        Assert.Contains((int)StatsEnumerated.Katanas, Values(race, "stats bad"));
        Assert.Contains((int)StatsEnumerated.Swimming, Values(race, "stats bad"));
        Assert.Equal(2, race.Floats.GetValueOrDefault("hunger rate", 2));
        Assert.Equal("Lagoviera", Races.BunnyRaces.Name);
        Assert.Equal(RaceLore.Lagoviera, race.Strings["description"]);
        Assert.Contains("United Cities", RaceLore.Lagoviera);
        Assert.DoesNotContain(';', RaceLore.Lagoviera);
        Assert.DoesNotContain('-', RaceLore.Lagoviera);
    }

    /// <summary>
    /// The stat numbers of a RACE's <c>stats good&lt;N&gt;</c> or <c>stats bad&lt;N&gt;</c>.
    /// </summary>
    static IEnumerable<int> Values(FcsRecord race, string prefix) =>
        race.Ints.Where(p => p.Key.StartsWith(prefix, StringComparison.Ordinal)).Select(p => p.Value);

    [Fact]
    public void The_Lagoviera_share_their_bodies_between_a_Greenlander_and_a_Scorchlander_subrace_from_their_own_pack()
    {
        var bunny = new FcsRecord { StringId = Races.BunnyRace, RecordType = FcsRecordType.Race, Name = "lagoviera" };
        var scorch = new FcsRecord { StringId = Races.ScorchBunnyRace, RecordType = FcsRecordType.Race, Name = "scorchlagoviera" };

        RaceRecords.FillRace(bunny, Game(), Races.Bunny);
        RaceRecords.FillRace(scorch, Game(), Races.ScorchBunny);

        Assert.Equal([Races.Bunny, Races.ScorchBunny], Races.BunnyRaces.Subraces);
        Assert.False(Races.BunnyRaces.Existing);
        Assert.Contains(Races.BunnyRaces, Races.Packs);
        Assert.Contains(Races.BunnyRaces, Races.Groups);
        const string folder = @".\mods\KenshiRacesBunny\items\races\";
        foreach (var race in new[] { bunny, scorch })
        {
            Assert.Equal(folder + "kenshiraces_bunnymale.mesh", race.Filenames["male mesh"]);
            Assert.Equal(folder + "kenshiraces_bunnyfemale_mask.dds", race.Filenames["body mask female"]);
            Assert.Equal(folder + "kenshiraces_bunnyfemale_n_strong.dds", race.Filenames["nm female strong"]);
            Assert.False(race.Bools["single gender"]);
        }

        Assert.Equal("1-heads.mod", Assert.Single(bunny.References["heads male"]).TargetStringId);
        Assert.Equal("6-heads.mod", Assert.Single(scorch.References["heads male"]).TargetStringId);
        Assert.Equal(Races.VulpanTraits.HatsOnly, Races.BunnyTraits.HatsOnly);
        Assert.Equal(Races.Bunny.Male!.Colours, Races.ScorchBunny.Female!.Colours);
    }

    [Fact]
    public void The_Leviathan_wear_no_hats_round_their_shark_heads()
    {
        var race = new FcsRecord { StringId = Races.LeviathanRace, RecordType = FcsRecordType.Race, Name = "leviathan" };

        RaceRecords.FillRace(race, Game(), Races.Leviathan);

        Assert.True(race.Bools["no hats"]);
        Assert.False(race.Bools["single gender"]);
        foreach (string gender in new[] { "male", "female" })
            Assert.Equal(@".\mods\KenshiRacesLeviathan\items\races\kenshiraces_leviathan" + gender + ".mesh", race.Filenames[$"{gender} mesh"]);
    }

    [Fact]
    public void The_Leviathan_are_strong_tough_swimmers_with_spears_but_no_crafters_and_show_their_own_lore()
    {
        StatsEnumerated[] good = [StatsEnumerated.Strength, StatsEnumerated.Dexterity, StatsEnumerated.Toughness, StatsEnumerated.Swimming,
            StatsEnumerated.Polearms];
        StatsEnumerated[] bad = [StatsEnumerated.Science, StatsEnumerated.Engineering, StatsEnumerated.Robotics, StatsEnumerated.SmithingWeapon,
            StatsEnumerated.SmithingArmour, StatsEnumerated.SmithingBow, StatsEnumerated.Cooking];
        var race = new FcsRecord { StringId = Races.LeviathanRace, RecordType = FcsRecordType.Race, Name = "leviathan" };

        RaceRecords.FillRace(race, Game(), Races.Leviathan);

        Assert.Equal(good, Races.LeviathanTraits.Good);
        Assert.Equal(bad, Races.LeviathanTraits.Bad);
        Assert.Null(Races.LeviathanTraits.Health);
        Assert.Equal(RaceLore.Leviathan, race.Strings["description"]);
        Assert.Contains("northeast coast", RaceLore.Leviathan);
        Assert.Contains("United Cities", RaceLore.Leviathan);
        Assert.DoesNotContain(';', RaceLore.Leviathan);
        Assert.DoesNotContain('-', RaceLore.Leviathan);
    }

    [Fact]
    public void The_Shekdom_joins_the_games_Shek_race_from_its_own_pack()
    {
        Assert.Equal([Races.Shekdom], Races.ShekRaces.Subraces);
        Assert.Equal("42902-rebirth.mod", Races.ShekRaces.Id);
        Assert.True(Races.ShekRaces.Existing);
        Assert.Contains(Races.ShekRaces, Races.Packs);
        Assert.Equal(Races.ShekdomFolder, Races.Shekdom.Male!.Folder);
        Assert.False(Races.Shekdom.SingleGender);
        Assert.Equal(Races.ShekdomFolder, Races.Shekdom.Female!.Folder);
    }

    [Fact]
    public void The_Shekdom_copies_the_Sheks_race_with_their_own_bodies_no_head_and_the_red_skin_tone()
    {
        var race = new FcsRecord { StringId = Races.ShekdomRace, RecordType = FcsRecordType.Race, Name = "shekdom" };

        RaceRecords.FillRace(race, Game(), Races.Shekdom);

        Assert.Equal(1.1f, race.Floats["strength"]);
        Assert.Equal([2, 21], race.Ints.Where(p => p.Key.StartsWith("stats good")).Select(p => p.Value));
        Assert.Equal([10, 16], race.Ints.Where(p => p.Key.StartsWith("stats bad")).Select(p => p.Value));
        Assert.Empty(race.References["heads male"]);
        Assert.Equal(0, race.Ints["morph num"]);
        Assert.False(race.Bools["single gender"]);
        foreach (string gender in new[] { "male", "female" })
        {
            string stem = @".\mods\KenshiRacesShekdom\items\races\kenshiraces_shekdom" + gender;
            Assert.Equal(stem + ".mesh", race.Filenames[$"{gender} mesh"]);
            Assert.Equal(stem + "_mask.dds", race.Filenames[$"body mask {gender}"]);
        }

        Assert.Equal(RaceRecords.RedEditorLimits, race.Filenames["editor limits"]);
        Assert.Contains(race.References["animation files"], f => f.TargetStringId == AnimationRecords.File);
    }

    [Fact]
    public void Gear_limits_refuse_head_gear_off_the_list_named_footwear_and_weapons()
    {
        var db = Gear();
        var armour = db.OfType(FcsRecordType.Armour).ToList();
        string[] weapons = ["9-test.mod"];

        var crevan = RaceRules.RefusedBy(db.Find(Races.CrevanRace)!, armour, [.. weapons]);
        var crab = RaceRules.RefusedBy(db.Find(Races.CrabmanRace)!, armour, [.. weapons]);
        var leoma = RaceRules.RefusedBy(db.Find(Races.LeomaRace)!, armour, [.. weapons]);

        Assert.Equal(["h2-test.mod"], crevan.Order());
        Assert.Equal(["9-test.mod", "b2-test.mod"], crab.Order());
        Assert.Empty(leoma);
    }

    [Fact]
    public void A_lifted_weapon_ban_lets_weapons_on_while_the_switch_is_on_and_keeps_the_other_limits()
    {
        const string race = "lift-test-race", weapon = "9-test.mod", sandals = "b2-test.mod";
        var refused = new Dictionary<string, HashSet<string>> { [race] = [weapon, sandals] };
        HashSet<string> weapons = [weapon];
        bool on = false;

        Assert.False(RaceRules.Allows(refused, weapons, [], weapon, race));
        RaceRules.LiftWeaponBan([race], () => on);
        Assert.False(RaceRules.Allows(refused, weapons, [], weapon, race));

        on = true;
        Assert.True(RaceRules.Allows(refused, weapons, [], weapon, race));
        Assert.False(RaceRules.Allows(refused, weapons, [], sandals, race));
        Assert.True(RaceRules.Allows(refused, weapons, [], sandals, "other-race"));

        on = false;
        Assert.False(RaceRules.Allows(refused, weapons, [], weapon, race));
    }

    [Fact]
    public void The_Crabfolk_keep_to_their_claws_until_the_player_turns_weapons_on()
    {
        Assert.False(new KenshiRacesCrabfolk.CrabfolkSettings().HoldWeapons);
    }

    [Fact]
    public void Armed_Crabfolk_learn_martial_arts_at_the_human_rate_and_other_races_keep_theirs()
    {
        var crabs = Races.Crabfolk.Subraces.Select(s => s.RaceId).ToHashSet(StringComparer.Ordinal);

        Assert.Equal(1f, KenshiRacesCrabfolk.ClawTraining.Scaled(KenshiRacesCrabfolk.ClawTraining.GoodRate, Races.CrabmanRace, crabs), 5);
        Assert.Equal(1f, KenshiRacesCrabfolk.ClawTraining.Scaled(1, Races.LeomaRace, crabs));
        Assert.Equal(1f, KenshiRacesCrabfolk.ClawTraining.Scaled(1, null, crabs));
        Assert.Contains(StatsEnumerated.MartialArts, Races.CrabfolkTraits.Good);
    }

    [Fact]
    public void A_character_is_a_kitless_Drifter_of_its_gender_and_subrace_with_the_recruit_talk()
    {
        var female = Races.Leoma.Characters.Single(c => c.Female);
        var character = new FcsRecord { StringId = female.Id, RecordType = FcsRecordType.Character, Name = female.Name };

        RaceRecords.FillCharacter(character, Game(), Races.Leoma, female);

        Assert.Equal(7, character.Ints["strength"]);
        Assert.Equal(100, character.Ints["female chance"]);
        Assert.Empty(character.References["weapons"]);
        Assert.Equal(Races.LeomaRace, Assert.Single(character.References["race"]).TargetStringId);
        Assert.Equal(Races.Recruit, Assert.Single(character.References["dialogue"]).TargetStringId);
    }

    [Fact]
    public void Without_Kenshi_Animations_a_race_keeps_only_its_models_animations()
    {
        var race = new FcsRecord { StringId = Races.LeomaRace, RecordType = FcsRecordType.Race, Name = "leoma" };

        RaceRecords.FillRace(race, Game(animations: false), Races.Leoma);

        Assert.DoesNotContain(race.References.GetValueOrDefault("animation files") ?? [], f => f.TargetStringId == AnimationRecords.File);
        Assert.True(race.Bools["playable"]);
    }

    [Fact]
    public void Kenshi_Races_names_Kenshi_Animations_file_by_its_id()
    {
        Assert.Equal(AnimationRecords.File, RaceRecords.AnimationFile);
    }

    [Fact]
    public void Ids_are_unique()
    {
        string[] ids =
        [
            Races.Recruit,
            .. Races.Groups.Select(g => g.Id),
            .. Races.All.Select(s => s.RaceId),
            .. Races.All.SelectMany(s => s.Characters).Select(c => c.Id),
            AnimationRecords.File,
            Races.CrabFists,
            .. RaceAnimations.All.Select(a => a.TechniqueId),
        ];

        Assert.Equal(ids.Length, ids.Distinct().Count());
    }

    /// <summary>
    /// A database holding a Greenlander, a Skeleton, a Shek, a Scorchlander and a Drifter (with a sword in its kit), from a data file written to a temporary folder.
    /// </summary>
    static GameDatabase Game(bool animations = true)
    {
        var greenlander = new FcsRecord { StringId = RaceRecords.Greenlander, RecordType = FcsRecordType.Race, Name = "Greenlander" };
        greenlander.Floats["walk speed"] = 1.25f;
        greenlander.Floats["hunger rate"] = 2;
        greenlander.Filenames["male mesh"] = "human_male.mesh";
        greenlander.Ints["morph num"] = 5;
        greenlander.References["heads male"] = [new("1-heads.mod", 100, 0, 0)];
        greenlander.References["heads female"] = [new("2-heads.mod", 100, 0, 0)];
        greenlander.References["hairs"] = [new("3-hair.mod", 100, 0, 0)];
        greenlander.Ints["stats good0"] = 4;
        greenlander.Ints["stats good1"] = 12;
        greenlander.Ints["stats bad0"] = 0;
        greenlander.References["combat anatomy"] =
            [new("32-test.mod", 80, 100, 0), new("29-test.mod", 40, 100, 0), new("101-test.mod", 140, 100, 0), new("31-test.mod", 80, 100, 0)];
        FcsRecord[] parts =
        [
            Part("32-test.mod", "Head"), Part("29-test.mod", "Right Arm"), Part("101-test.mod", "Chest"), Part("31-test.mod", "Right Leg"),
        ];
        var skeleton = new FcsRecord { StringId = RaceModel.Skeleton.Id, RecordType = FcsRecordType.Race, Name = "Skeleton" };
        skeleton.Bools["is robot"] = true;
        skeleton.Bools["no hats"] = true;
        skeleton.Bools["no shoes"] = true;
        skeleton.Floats["hunger rate"] = 0;
        skeleton.Ints["heal stat"] = 6;
        skeleton.Ints["stats good0"] = 28;
        skeleton.Ints["stats good1"] = 11;
        skeleton.References["combat anatomy"] = [new("32-test.mod", 80, 200, 0)];
        skeleton.References["heads male"] = [new("4-heads.mod", 100, 0, 0)];
        skeleton.References["fists lv1"] = [new("robo-fists.mod", 0, 0, 0)];
        var shek = new FcsRecord { StringId = RaceModel.Shek.Id, RecordType = FcsRecordType.Race, Name = "Shek" };
        shek.Floats["strength"] = 1.1f;
        shek.Ints["stats good0"] = 2;
        shek.Ints["stats good1"] = 21;
        shek.Ints["stats bad0"] = 10;
        shek.Ints["stats bad1"] = 16;
        shek.Ints["morph num"] = 4;
        shek.Filenames["body mask male"] = "bone_male_body_mask_HI.dds";
        shek.References["heads male"] = [new("5-heads.mod", 100, 0, 0)];
        var scorchlander = new FcsRecord { StringId = RaceModel.Scorchlander.Id, RecordType = FcsRecordType.Race, Name = "Scorchlander" };
        scorchlander.Floats["strength"] = 0.9f;
        scorchlander.Floats["vision range mult"] = 1.25f;
        scorchlander.Filenames["editor limits"] = "editor_data_sundemon.xml";
        scorchlander.Ints["morph num"] = 5;
        scorchlander.References["heads male"] = [new("6-heads.mod", 100, 0, 0)];
        var drifter = new FcsRecord { StringId = RaceRecords.Drifter, RecordType = FcsRecordType.Character, Name = "Drifter" };
        drifter.Ints["strength"] = 7;
        drifter.Ints["female chance"] = 50;
        drifter.References["weapons"] = [new FcsReference("9-test.mod", 1, 0, 0)];
        var sword = new FcsRecord { StringId = "9-test.mod", RecordType = FcsRecordType.Weapon, Name = "Sword" };

        string path = Path.Combine(Directory.CreateTempSubdirectory("kenshiraces").FullName, "test.mod");
        var library = new FcsRecord { StringId = AnimationRecords.File, RecordType = FcsRecordType.AnimationFile, Name = "Kenshi Animations" };
        FcsRecord[] optional = animations ? [library] : [];
        return Load([greenlander, skeleton, shek, scorchlander, drifter, sword, .. parts, .. optional]);
    }

    /// <summary>
    /// The game of <see cref="Game"/> with the Crevan, Crabman and Leoma races and two hats (one an Ashland one) and two pairs of footwear (one
    /// sandals).
    /// </summary>
    static GameDatabase Gear()
    {
        var game = Game();
        var records = new List<FcsRecord>();
        foreach (var subrace in new[] { Races.Crevan, Races.Crabman, Races.Leoma })
        {
            var race = new FcsRecord { StringId = subrace.RaceId, RecordType = FcsRecordType.Race, Name = subrace.Name };
            RaceRecords.FillRace(race, game, subrace);
            records.Add(race);
        }

        records.Add(Armour("h1-test.mod", "Ashland Hat", 3));
        records.Add(Armour("h2-test.mod", "Straw Hat", 3));
        records.Add(Armour("b1-test.mod", "Samurai Boots", 9));
        records.Add(Armour("b2-test.mod", "Wooden Sandals", 9));
        return Load(records);
    }

    /// <summary>
    /// A LOCATIONAL_DAMAGE record.
    /// </summary>
    static FcsRecord Part(string id, string name) => new() { StringId = id, RecordType = FcsRecordType.LocationalDamage, Name = name };

    /// <summary>
    /// An ARMOUR record of an FCS slot.
    /// </summary>
    internal static FcsRecord Armour(string id, string name, int slot)
    {
        var record = new FcsRecord { StringId = id, RecordType = FcsRecordType.Armour, Name = name };
        record.Ints["slot"] = slot;
        return record;
    }

    /// <summary>
    /// A database of <paramref name="records"/>, from a data file written to a temporary folder.
    /// </summary>
    internal static GameDatabase Load(IEnumerable<FcsRecord> records)
    {
        string path = Path.Combine(Directory.CreateTempSubdirectory("kenshiraces").FullName, "test.mod");
        var file = new FcsFile();
        file.Records.AddRange(records);
        FcsWriter.WriteFile(file, path);
        var order = new LoadOrder();
        order.Entries.Add(new LoadOrderEntry("test.mod", path));
        return GameDatabase.Load(order);
    }
}
