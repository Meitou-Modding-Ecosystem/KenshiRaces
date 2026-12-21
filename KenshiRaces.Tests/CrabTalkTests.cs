using KenshiRaces.Introductions;

namespace KenshiRaces.Tests;

/// <summary>
/// Marlo and the Beastmaster of Mourn (docs/kenshi-races.md "Marlo and the Beastmaster"): their walks' conversations, the lines each says about
/// the other, and when walks come.
/// </summary>
public sealed class CrabTalkTests
{
    [Fact]
    public void There_are_at_least_five_walk_conversations_and_both_speak_in_each_in_turn()
    {
        Assert.True(CrabTalk.Walks.Count >= 5);
        foreach (var walk in CrabTalk.Walks)
        {
            Assert.True(walk.Count >= 8);
            Assert.All(walk.Zip(walk.Skip(1)), pair => Assert.NotEqual(pair.First.Marlo, pair.Second.Marlo));
        }
    }

    [Fact]
    public void Every_walk_talks_about_crabs()
    {
        foreach (var walk in CrabTalk.Walks)
            Assert.Contains(walk, t => t.Text.Contains("crab", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void The_beastmaster_speaks_as_a_hiver_of_himself()
    {
        var hisLines = CrabTalk.Walks.SelectMany(w => w).Where(t => !t.Marlo).Select(t => t.Text).Concat(CrabTalk.BeastmasterAbout)
            .Concat(CrabTalk.BeastmasterNear);

        Assert.All(hisLines, line => Assert.DoesNotMatch(@"\b(I|I'm|I'd|I'll|me|my|mine)\b", line));
    }

    [Fact]
    public void No_line_holds_a_dash_or_a_semicolon()
    {
        var lines = CrabTalk.Walks.SelectMany(w => w).Select(t => t.Text)
            .Concat(CrabTalk.MarloAbout).Concat(CrabTalk.MarloNear).Concat(CrabTalk.BeastmasterAbout).Concat(CrabTalk.BeastmasterNear);

        Assert.All(lines, line => Assert.DoesNotMatch("[;\u2013\u2014]| - ", line));
    }

    [Fact]
    public void Each_speaker_has_lines_about_the_other_both_near_and_far()
    {
        Assert.NotEmpty(CrabTalk.MarloAbout);
        Assert.NotEmpty(CrabTalk.MarloNear);
        Assert.NotEmpty(CrabTalk.BeastmasterAbout);
        Assert.NotEmpty(CrabTalk.BeastmasterNear);
        Assert.All(CrabTalk.MarloAbout, line => Assert.Contains("Mourn", line));
    }

    [Fact]
    public void Walks_go_through_every_conversation_in_turn()
    {
        var seen = Enumerable.Range(0, CrabTalk.Walks.Count).Select(MournStroll.Conversation).ToList();

        Assert.Equal(CrabTalk.Walks, seen);
        Assert.Same(CrabTalk.Walks[0], MournStroll.Conversation(CrabTalk.Walks.Count));
    }

    [Fact]
    public void A_walk_comes_six_to_twelve_game_hours_after_the_last()
    {
        var waits = Enumerable.Range(0, 50).Select(MournStroll.Wait).ToList();

        Assert.All(waits, w => Assert.InRange(w, 6, 12));
        Assert.True(waits.Distinct().Count() > 1);
    }
}
