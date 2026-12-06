using KenshiRaces.LoadCheck;
using Meitou.Data.Fcs;
using Meitou.Data.Save;
using Meitou.Data.Ui;
using Meitou.Game.Ui;

namespace KenshiRaces.Tests;

/// <summary>
/// The load check finds a save's characters whose record or race the data lacks, from the platoon files on disk, and names the mod each one
/// needs: a Kenshi Races record its pack's folder, any other record its data file.
/// </summary>
public sealed class LoadCheckTests
{
    [Fact]
    public void A_saved_character_whose_race_or_record_is_not_loaded_is_found_by_name()
    {
        string folder = SaveWith(
            ("Ruka", Races.Leoma.Characters[0].Id, Races.LeomaRace),
            ("Beep", "500-gamedata.base", Races.BeepbotRace),
            ("Hob", "500-gamedata.base", "17-gamedata.quack"));
        string[] loaded = ["500-gamedata.base", "17-gamedata.quack"];

        var missing = MissingRecords.Find(SaveFolder.Open(folder), loaded.Contains, p => Assert.Fail(p));

        Assert.Equal(
            [(Races.LeomaRace, "Ruka"), (Races.Leoma.Characters[0].Id, "Ruka"), (Races.BeepbotRace, "Beep")],
            missing.Select(m => (m.Id, Assert.Single(m.Characters))));
    }

    [Fact]
    public void The_warning_names_each_missing_records_pack_or_data_file_and_its_characters()
    {
        MissingRecord[] missing =
        [
            new(Races.LeomaRace, ["Ruka", "Mira"]),
            new(Races.Leoma.Characters[0].Id, ["Ruka"]),
            new(Races.CatladyRace, ["Nyx"]),
            new("12-Other.mod", ["A", "B", "C", "D", "E", "F", "G", "H"]),
        ];

        var lines = WarningText.ForSave(missing);

        Assert.Equal(WarningText.Opening, lines[0]);
        Assert.Equal("- KenshiRacesCatlady: Nyx", lines[1]);
        Assert.Equal("- KenshiRacesLeoma: Mira, Ruka", lines[2]);
        Assert.Equal("- Other.mod: A, B, C, D, E, F and 2 more", lines[3]);
        Assert.Equal(WarningText.Closing, lines[^1]);
    }

    [Fact]
    public void A_warning_with_only_other_mods_records_does_not_send_players_to_Kenshi_Races()
    {
        MissingRecord[] missing =
        [
            new("3-Bandit Variety.mod", ["Dust Bandit"]),
            new("41-Subspecies.mod", ["Hyena"]),
        ];

        var lines = WarningText.ForSave(missing);

        Assert.Equal(["- Bandit Variety.mod: Dust Bandit", "- Subspecies.mod: Hyena"], lines.Skip(1).Take(2));
        Assert.Equal(WarningText.ClosingOtherMods, lines[^1]);
        Assert.DoesNotContain("its packs", lines[^1], StringComparison.Ordinal);
    }

    [Fact]
    public void Every_subrace_record_is_owned_by_its_pack()
    {
        foreach (var subrace in Races.All)
        {
            string folder = (subrace.Male ?? subrace.Female)!.Folder;
            Assert.Equal(folder, WarningText.ModOf(subrace.RaceId));
            foreach (var character in subrace.Characters) Assert.Equal(folder, WarningText.ModOf(character.Id));
        }
    }

    [Fact]
    public void Wrapped_lines_fit_the_window_and_keep_every_word()
    {
        string text = "- " + string.Join(' ', Enumerable.Repeat("KenshiRacesLeoma, Ruka", 20));

        var rows = LoadWarning.Wrap(text).ToList();

        Assert.True(rows.Count > 1);
        Assert.All(rows, r => Assert.True(r.Length <= 86, r));
        Assert.All(rows.Skip(1), r => Assert.StartsWith("  ", r));
        Assert.Equal(text.Split(' '), rows.SelectMany(r => r.Split(' ', StringSplitOptions.RemoveEmptyEntries)));
    }

    [Fact]
    public void A_short_warning_is_as_tall_as_its_lines_and_does_not_scroll()
    {
        var warning = new LoadWarning();
        warning.Show(["One line.", "Another line."]);

        var window = warning.Build();
        var screen = new UiRect(0, 0, 1280, 720);
        var box = window.Placement.Resolve(screen);
        var lines = Child(window, "lines");

        Assert.Equal(140, box.Y);
        Assert.Equal(2 * 22, lines.Placement.Resolve(box).Height);
        Assert.Equal(2, lines.Children.Count);
    }

    [Theory]
    [InlineData(540)]
    [InlineData(720)]
    [InlineData(1080)]
    public void A_long_warning_scrolls_its_lines_and_keeps_OK_on_screen(float height)
    {
        var warning = new LoadWarning();
        warning.Show([.. Enumerable.Range(0, 80).Select(i => $"- KenshiRacesPack{i}: Ruka")]);

        var window = warning.Build();
        var screen = new UiRect(0, 0, 1280, height);
        var box = window.Placement.Resolve(screen);
        var lines = Child(window, "lines");
        var view = lines.Placement.Resolve(box);
        var ok = Child(window, "ok").Placement.Resolve(box);

        Assert.Equal(UiNodeKind.ScrollView, lines.Kind);
        Assert.Equal(80, lines.Children.Count);
        Assert.True(box.Y >= 0 && box.Y + box.Height <= height, $"window {box}");
        Assert.True(ok.Y >= view.Y + view.Height && ok.Y + ok.Height <= box.Y + box.Height, $"OK {ok} below lines {view} in {box}");
    }

    [Fact]
    public void The_tallest_warning_placed_by_its_lines_fits_a_short_screen()
    {
        var warning = new LoadWarning();
        warning.Show([.. Enumerable.Range(0, 13).Select(i => $"Line {i}.")]);

        var window = warning.Build();
        var box = window.Placement.Resolve(new UiRect(0, 0, 960, 540));

        Assert.Equal(140, box.Y);
        Assert.True(box.Y + box.Height <= 540, $"window {box}");
        Assert.Equal(13 * 22, Child(window, "lines").Placement.Resolve(box).Height);
    }

    /// <summary>
    /// <paramref name="node"/>'s child <paramref name="id"/>.
    /// </summary>
    static UiNode Child(UiNode node, string id) => Assert.Single(node.Children, c => c.Id == id);

    /// <summary>
    /// A save folder with one platoon file holding <paramref name="characters"/> (name, CHARACTER id, race of the saved look).
    /// </summary>
    static string SaveWith(params (string Name, string Record, string Race)[] characters)
    {
        string folder = Directory.CreateTempSubdirectory("kenshiraces-save").FullName;
        Directory.CreateDirectory(Path.Combine(folder, SaveFolder.PlatoonDirectory));
        var file = new SaveFile();
        var collection = new FcsRecord { StringId = "1-platoon", RecordType = FcsRecordType.InstanceCollection, Name = "platoon" };
        collection.Ints["char count"] = characters.Length;
        file.Records.Add(collection);
        foreach (var (name, record, race) in characters) collection.Instances.Add(Character(file, name, record, race));

        file.WriteFile(Path.Combine(folder, SaveFolder.PlatoonDirectory, "squad.platoon"));
        return folder;
    }

    /// <summary>
    /// A character's instance, with its GAMESTATE_CHARACTER and CHARACTER_APPEARANCE added to <paramref name="file"/>.
    /// </summary>
    static FcsInstance Character(SaveFile file, string name, string record, string race)
    {
        var state = new FcsRecord { StringId = $"{name}-state", RecordType = FcsRecordType.GamestateCharacter, Name = name };
        state.Strings["name"] = name;
        var look = new FcsRecord { StringId = $"{name}-look", RecordType = FcsRecordType.CharacterAppearance, Name = name };
        look.References["race"] = [new FcsReference(race, 0, 0, 0)];
        file.Records.Add(state);
        file.Records.Add(look);

        var instance = new FcsInstance { Id = name, Target = record };
        instance.States.Add(state.StringId);
        instance.States.Add(look.StringId);
        return instance;
    }
}
