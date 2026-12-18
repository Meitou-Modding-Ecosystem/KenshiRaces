using System.Numerics;
using KenshiRaces.Introductions;
using Meitou.Simulation;

namespace KenshiRaces.Tests;

/// <summary>
/// Marlo's introductions in a shared game (docs/kenshi-races.md "Getting the races"): the friend goes to the asking faction's outpost, the
/// faction is saved with the introduction, and the debug spawn's editor opens only on the host's seat.
/// </summary>
public sealed class IntroductionMultiplayerTests
{
    [Fact]
    public void The_friend_goes_to_the_first_outpost_of_the_faction_that_asked()
    {
        var world = World();
        world.Buildings.AddTown(new Vector3(1, 0, 1), 3, "Host's");
        var clanFirst = world.Buildings.AddTown(new Vector3(2, 0, 2), 5, "Clan's");
        world.Buildings.AddTown(new Vector3(3, 0, 3), 5, "Clan's second");

        Assert.Same(clanFirst, IntroductionSystem.Outpost(world, 5));
        Assert.Equal("Host's", IntroductionSystem.Outpost(world, 3)!.Name);
        Assert.Null(IntroductionSystem.Outpost(world, 7));
        Assert.Null(IntroductionSystem.Outpost(world, -1));
    }

    [Fact]
    public void Speakers_no_human_plays_leave_the_introduction_to_the_host()
    {
        var world = World();

        Assert.Equal(world.Player.Faction, IntroductionSystem.Asker(world, CharacterId.None, CharacterId.None));
    }

    [Fact]
    public void The_asking_faction_is_saved_and_an_older_save_reads_as_the_hosts()
    {
        var system = Fresh();
        system.Read(V1(number: 12, due: 80));
        Assert.Equal(("", 12), (system.Pending!.Faction, system.Pending.Number));

        var bytes = new MemoryStream();
        system.Write(bytes);
        var again = Fresh();
        again.Read(new MemoryStream(bytes.ToArray()));
        Assert.Equal((12, 80.0, ""), (again.Pending!.Number, again.Pending.Due, again.Pending.Faction));
    }

    [Fact]
    public void Only_the_hosts_debug_spawn_opens_the_editor()
    {
        var command = new SpawnRaceCommand(1, false, Vector3.Zero, []) { Tick = 0 };

        Assert.True(IntroductionSystem.OffersEditor(command));
        Assert.False(IntroductionSystem.OffersEditor(command with { Seat = 2 }));
    }

    /// <summary>
    /// An empty world.
    /// </summary>
    static World World() => new(new WorldSettings { Seed = 1, PublishSnapshots = false }, new OpenGroundWalkability((_, _) => 0));

    /// <summary>
    /// A system without a population, which still saves and loads its introduction.
    /// </summary>
    static IntroductionSystem Fresh() => new(null, KenshiRacesMod.Id, _ => { }, new EditorQueue());

    /// <summary>
    /// A version 1 save of an introduction on its way (no faction).
    /// </summary>
    static MemoryStream V1(int number, double due)
    {
        var stream = new MemoryStream();
        using (var w = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            w.Write((byte)1);
            w.Write(true);
            w.Write(number);
            w.Write(due);
            w.Write(false);
            w.Write(false);
            w.Write(false);
        }

        stream.Position = 0;
        return stream;
    }
}
