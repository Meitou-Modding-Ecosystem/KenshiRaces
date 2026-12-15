namespace KenshiRaces.Tests;

/// <summary>
/// Subrace and character names are one lowercase word (docs/kenshi-races.md "Races"), so the console's <c>spawn</c> takes them without quotes,
/// and each body's files are named after a character that wears it.
/// </summary>
public sealed class RaceNameTests
{
    [Fact]
    public void Every_subrace_and_character_name_is_one_lowercase_word()
    {
        Assert.All(Races.All, s => Assert.Matches("^[a-z]+$", s.Name));
        Assert.All(Races.All.SelectMany(s => s.Characters), c => Assert.Matches("^[a-z]+$", c.Name));
    }

    [Fact]
    public void Every_body_stem_is_the_prefixed_name_of_a_character_wearing_it()
    {
        var wearers = Races.All
            .SelectMany(s => s.Characters.Select(c => (Body: s.Body(c.Female), c.Name)))
            .ToLookup(w => w.Body, w => "kenshiraces_" + w.Name);
        foreach (var subrace in Races.All)
        {
            foreach (var character in subrace.Characters)
                Assert.Contains(subrace.Body(character.Female).Stem, wearers[subrace.Body(character.Female)]);
        }
    }

    [Fact]
    public void Each_body_shared_by_two_subraces_is_one_and_the_same()
    {
        Assert.Same(Races.Bunny.Male, Races.ScorchBunny.Male);
        Assert.Same(Races.Bunny.Female, Races.ScorchBunny.Female);
    }
}
