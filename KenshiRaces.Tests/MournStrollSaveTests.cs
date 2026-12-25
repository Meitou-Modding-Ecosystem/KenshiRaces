using KenshiRaces.Introductions;
using Meitou.Data;
using Meitou.Simulation;
using Meitou.Simulation.Population;

namespace KenshiRaces.Tests;

/// <summary>
/// Marlo's walks with the Beastmaster through a save (docs/kenshi-races.md "Marlo and the Beastmaster"): the walks made, which pick the next
/// talk, and when the next walk may start come back after a load, so the talks go on where they were and the loaded world hashes as the saved one.
/// </summary>
public sealed class MournStrollSaveTests
{
    [Fact]
    public void The_walks_made_and_the_next_walk_come_back_after_a_load()
    {
        var saved = WithPopulation();
        Set(saved.Introducer!.Stroll, walks: 3, next: 40.5);

        var loaded = WithPopulation();
        loaded.Read(Saved(saved));

        Assert.Equal((3, 40.5), (loaded.Introducer!.Stroll.Walks, loaded.Introducer.Stroll.Next));
        Assert.Equal(Hash(saved), Hash(loaded));
    }

    [Fact]
    public void A_save_without_a_population_still_reads_the_introduction_after_the_walks()
    {
        var saved = WithPopulation();
        Set(saved.Introducer!.Stroll, walks: 2, next: 12);
        var bytes = Saved(saved);

        var plain = new IntroductionSystem(null, KenshiRacesMod.Id, _ => { }, new EditorQueue());
        plain.Read(bytes);
        var again = WithPopulation();
        again.Read(Saved(plain));

        Assert.Null(plain.Pending);
        Assert.Equal(0, again.Introducer!.Stroll.Walks);
    }

    /// <summary>
    /// A system with an empty population, so it has an introducer and his walks.
    /// </summary>
    static IntroductionSystem WithPopulation() =>
        new(new PopulationSystem(PopulationData.Create(new GameDatabase(), [])), KenshiRacesMod.Id, _ => { }, new EditorQueue());

    /// <summary>
    /// What the system saves.
    /// </summary>
    static MemoryStream Saved(IntroductionSystem system)
    {
        var bytes = new MemoryStream();
        system.Write(bytes);
        return new MemoryStream(bytes.ToArray());
    }

    /// <summary>
    /// The system's part of the state hash.
    /// </summary>
    static ulong Hash(IntroductionSystem system)
    {
        var hasher = new StateHasher();
        system.Hash(ref hasher);
        return hasher.Value;
    }

    /// <summary>
    /// Puts the walks as a run of the world would leave them.
    /// </summary>
    static void Set(MournStroll stroll, int walks, double next)
    {
        typeof(MournStroll).GetProperty(nameof(MournStroll.Walks))!.SetValue(stroll, walks);
        typeof(MournStroll).GetProperty(nameof(MournStroll.Next))!.SetValue(stroll, next);
    }
}
