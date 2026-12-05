namespace KenshiRaces.Tests;

/// <summary>
/// Subrace and character names are one lowercase word (docs/kenshi-races.md "Races"), so the console's <c>spawn</c> takes them without quotes,
/// and each body's files are named after a character wearing it (a body may be worn in two subraces: the dusk Vulpan man wears the Vulpan man's).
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
            .SelectMany(s => s.Characters.Select(c => (s.Body(c.Female).Stem, c.Name)))
            .ToLookup(w => w.Stem, w => "kenshiraces_" + w.Name);
        Assert.All(wearers, stem => Assert.Contains(stem.Key, stem));
        Assert.Same(Races.Vulpan.Male, Races.DuskVulpan.Male);
    }
}
