using KenshiRaces.Introductions;
using Meitou.Data.Fcs;

namespace KenshiRaces.Tests;

/// <summary>
/// The Holy Nation attacks the races on sight like Skeletons (docs/kenshi-races.md "Holy Nation"), through a line under the game's
/// <c>Holy Nation spots skeleton</c>.
/// </summary>
public sealed class HolyNationHatredTests
{
    [Fact]
    public void Every_race_but_the_robots_is_a_target()
    {
        var targets = HolyNationHatred.Targets(Races.All).Select(r => r.TargetStringId).ToList();

        Assert.Contains(Races.VulpanRace, targets);
        Assert.Contains(Races.ShekdomRace, targets);
        Assert.Contains(Races.LeomaRace, targets);
        Assert.DoesNotContain(Races.BeepbotRace, targets);
        Assert.DoesNotContain(Races.ChibotRace, targets);
        Assert.Equal(Races.All.Count - Races.SkeletonRaces.Subraces.Count, targets.Count);
    }

    [Fact]
    public void The_line_attacks_its_targets_and_goes_on_to_the_battle_cry()
    {
        var line = HolyNationHatred.NewLine(HolyNationHatred.Targets(Races.VulpanRaces.Subraces));

        Assert.Equal(FcsRecordType.DialogueLine, line.RecordType);
        Assert.Equal(Races.VulpanRace, Assert.Single(line.References["target race"]).TargetStringId);
        Assert.Equal(HolyNationHatred.Attack, Assert.Single(line.References["effects"]).TargetStringId);
        Assert.Equal(HolyNationHatred.BattleCry, Assert.Single(line.References["lines"]).TargetStringId);
        Assert.Equal(0, line.Ints["speaker"]);
        Assert.False(string.IsNullOrEmpty(line.Strings["text0"]));
    }

    /// <summary>
    /// The game's insult line for Shek and hivers under the same root scores 6 with the race bonus (two conditions, a target race), and a
    /// Shekdom matches it through the Shek group; the attack line must score more (docs/game/dialogue.md "Score").
    /// </summary>
    [Fact]
    public void The_line_outscores_the_insult_line_a_Shek_subrace_also_matches()
    {
        var line = HolyNationHatred.NewLine(HolyNationHatred.Targets([Races.Shekdom]));

        int score = line.Ints["score bonus"] + 2 + 2;

        Assert.True(score > 6, $"score {score}");
    }

    [Fact]
    public void The_spawn_row_names_the_pack_a_race_needs()
    {
        var vulpan = Races.Vulpan.Characters[0];

        Assert.Contains(Races.VulpanFolder, SpawnRaceRow.NotLoaded(vulpan));
    }
}
