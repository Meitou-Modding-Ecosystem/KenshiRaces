using System.Numerics;
using System.Runtime.CompilerServices;
using GutenStructure.Localisation;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Construction;
using Meitou.Simulation.Factions;
using Meitou.Simulation.Population;

namespace KenshiRaces.Introductions;

/// <summary>
/// The race character the introducer has sent for (docs/kenshi-races.md "Getting the races"): its record number, when it sets out (game hours),
/// the faction that asked for it, and how far it has got.
/// </summary>
sealed class Introduction(int number, double due, string faction = "")
{
    /// <summary>
    /// The race character's record number (<see cref="IntroducerData.Of"/>).
    /// </summary>
    public int Number { get; } = number;

    /// <summary>
    /// When the friend sets out for the player's outpost, in game hours.
    /// </summary>
    public double Due { get; } = due;

    /// <summary>
    /// The FACTION record id of the human faction that asked (in a shared game a clan's, not only the host's): the friend goes to its outpost
    /// and its messages go to it. Empty: the host's (an introduction saved before factions were kept).
    /// </summary>
    public string Faction { get; } = faction;

    /// <summary>
    /// Whether the friend's platoon is in the world.
    /// </summary>
    public bool Spawned { get; set; }

    /// <summary>
    /// Whether the player was told the friend waits for an outpost.
    /// </summary>
    public bool ToldWaiting { get; set; }

    /// <summary>
    /// Whether the player was told the friend is at the outpost.
    /// </summary>
    public bool ToldArrived { get; set; }
}

/// <summary>
/// Kenshi Races' world system (docs/kenshi-races.md "Getting the races"): keeps the introducer in Black Scratch's bar (<see cref="Introducer"/>),
/// runs the introduction he sells (dialogue effect and condition <see cref="IntroducerData.Introduce"/>: three days after the deal the friend sets
/// out for the asking faction's outpost, waiting until there is one, walks up to it and offers to join with the recruit talk; one at a time), and
/// the debug menu's race spawns (<see cref="SpawnRaceCommand"/>, the host's only: the command is not networked, being a cheat a mod can't check
/// an admin for). Serial steps only.
/// </summary>
sealed class IntroductionSystem : ITickSystem, IStateHashed, IModSaveData
{
    /// <summary>
    /// Made for each world, with the world's population (null in a world without one: then it does nothing).
    /// </summary>
    public IntroductionSystem(PopulationSystem? population, string modId, Action<string> log, EditorQueue editor)
    {
        _population = population;
        _editor = editor;
        _modId = modId;
        _introducer = population is null ? null : new Introducer(population, modId, log);
    }

    #region Ticking

    /// <summary>
    /// The system of each running world, for the dialogue handlers (which get the world, not the system).
    /// </summary>
    static readonly ConditionalWeakTable<World, IntroductionSystem> ByWorld = [];

    /// <summary>
    /// Ticks between checks.
    /// </summary>
    const int CheckTicks = 20;

    /// <summary>
    /// The world's population.
    /// </summary>
    readonly PopulationSystem? _population;

    /// <summary>
    /// The mod's id, the owner of its holds and tags.
    /// </summary>
    readonly string _modId;

    /// <summary>
    /// The introducer's keeper.
    /// </summary>
    readonly Introducer? _introducer;

    /// <summary>
    /// The introducer's keeper; null without a population.
    /// </summary>
    internal Introducer? Introducer => _introducer;

    /// <summary>
    /// What Marlo and the Beastmaster say about each other.
    /// </summary>
    readonly Chatter _chatter = new();

    /// <summary>
    /// Whether Husbandry is loaded; null until the first check.
    /// </summary>
    bool? _husbandry;

    /// <summary>
    /// The system of a world; null when it has none (Kenshi Races not running in it, or before its first tick).
    /// </summary>
    public static IntroductionSystem? For(World world) => ByWorld.TryGetValue(world, out var system) ? system : null;

    /// <summary>
    /// Binds the system to its world and runs the debug spawns.
    /// </summary>
    public void Inputs(World world, IReadOnlyList<SimCommand> commands)
    {
        ByWorld.AddOrUpdate(world, this);
        foreach (var command in commands.OfType<SpawnRaceCommand>()) Spawn(world, command);
    }

    /// <summary>
    /// One check now and then: the introducer, then the introduction.
    /// </summary>
    public void SlowWorld(World world)
    {
        if (_population is null || world.Tick % CheckTicks != 0) return;

        _introducer!.Run(world);
        bool mourn = _introducer.Home == IntroducerHome.Mourn, walking = _introducer.Stroll.Now != MournStroll.Phase.None;
        _chatter.Run(world, _introducer.Him, mourn, _husbandry ??= HusbandryLink.Loaded(_population.Data.Db), walking);
        if (Pending is { } introduction) Advance(world, introduction);
    }

    #endregion

    #region Introduction

    /// <summary>
    /// Game hours from the deal until the friend sets out: three days.
    /// </summary>
    public const double DelayHours = 72;

    /// <summary>
    /// The tag that finds the friend's platoon again after a load.
    /// </summary>
    public const string Tag = "introduction";

    /// <summary>
    /// How far from the outpost the friend is added, in game units (it walks the rest).
    /// </summary>
    const float ArriveFrom = 300, ArriveTo = 500;

    /// <summary>
    /// How near the outpost's centre the friend counts as there.
    /// </summary>
    const float OutpostReach = 120;

    /// <summary>
    /// The introduction on its way; null when none.
    /// </summary>
    public Introduction? Pending { get; private set; }

    /// <summary>
    /// The friend while its squad is loaded, to tell a join from a death once it has left the squad (not saved: a load before it leaves just
    /// ends the introduction quietly).
    /// </summary>
    CharacterId _friend = CharacterId.None;

    /// <summary>
    /// When the next try to add the friend may run, in game hours.
    /// </summary>
    double _nextTry;

    /// <summary>
    /// The dialogue condition: whether no introduction is on its way.
    /// </summary>
    public static bool NoneOnTheWay(DialogueCheck check) => check.Matches(For(check.World)?.Pending is null);

    /// <summary>
    /// The dialogue effect: orders the introduction of the race character whose record number is the value, unless one is on its way.
    /// </summary>
    public static void Introduce(DialogueAct act)
    {
        if (For(act.World) is not { Pending: null } system || IntroducerData.Of(act.Effect.Value) is not { } character) return;

        var world = act.World;
        int faction = Asker(world, act.Speaker, act.Target);
        string id = faction == world.Player.Faction ? "" : system._population?.Data.FactionId(faction) ?? "";
        system.Pending = new Introduction(act.Effect.Value, world.GameHours + DelayHours, id);
        system._nextTry = 0;
        world.PostAbout(faction, ModText.Format(
            "{1} will send word to a friend of his: a {2}. Expect them at your outpost in three days.",
            ModText.Get(IntroducerData.Name),
            Label(character)));
    }

    /// <summary>
    /// The friend's way: added near the player's outpost once due, walked up to it, and done once it joined, died or left the world.
    /// </summary>
    void Advance(World world, Introduction introduction)
    {
        if (!introduction.Spawned)
        {
            if (world.GameHours >= introduction.Due && world.GameHours >= _nextTry) SetOut(world, introduction);
            return;
        }

        if (world.Platoons.FindByTag(_modId, Tag) is not { } platoon)
        {
            End(world, introduction, null);
            return;
        }

        if (platoon.SquadId < 0 || world.Squads.Find(platoon.SquadId) is not { } squad) return;

        if (Placing.Member(world, squad) is { } friend) Approach(world, introduction, friend);
        else End(world, introduction, platoon);
    }

    /// <summary>
    /// Adds the friend's platoon near the player's outpost and sends it there; when the player has none, tells them once and waits.
    /// </summary>
    void SetOut(World world, Introduction introduction)
    {
        var character = IntroducerData.Of(introduction.Number)!;
        int faction = FactionOf(world, introduction);
        if (Outpost(world, faction) is not { } outpost)
        {
            if (!introduction.ToldWaiting)
                world.PostAbout(faction, ModText.Format("Marlo's friend, the {1}, is waiting for word of your outpost. Build one and they will come.", Label(character)));
            introduction.ToldWaiting = true;
            return;
        }

        var at = new Vector2(outpost.Position.X, outpost.Position.Z);
        int id = Add(world, IntroducerData.Drifters, IntroducerData.ArrivalSquad(character), at, ArriveFrom, ArriveTo);
        if (id < 0)
        {
            _nextTry = world.GameHours + 1;
            return;
        }

        world.Platoons.Find(id)!.ModTags[_modId] = Tag;
        PopulationSystem.SendPlatoon(world, id, _modId, at);
        introduction.Spawned = true;
        world.PostAbout(faction, ModText.Format("Marlo's friend, the {1}, is on the road to {2}.", Label(character), outpost.Name));
    }

    /// <summary>
    /// Walks the loaded friend up to the outpost when it stands idle away from it, and tells the player once it is there.
    /// </summary>
    void Approach(World world, Introduction introduction, int friend)
    {
        _friend = world.Characters.IdOf(friend);
        int faction = FactionOf(world, introduction);
        if (Outpost(world, faction) is not { } outpost || !Placing.Idle(world, friend, world.Characters.Cold(friend)!)) return;

        if (Placing.Flat(world.Characters.Next[friend].Position, outpost.Position) > OutpostReach)
        {
            Placing.Walk(world, friend, outpost.Position);
            return;
        }

        if (introduction.ToldArrived) return;

        introduction.ToldArrived = true;
        world.PostAbout(faction, ModText.Format("Marlo's friend, the {1}, has reached {2}. Talk to them.", Label(IntroducerData.Of(introduction.Number)!), outpost.Name));
    }

    /// <summary>
    /// Ends the introduction (its friend joined, died or left the world), releases the platoon and frees the introducer for another.
    /// </summary>
    void End(World world, Introduction introduction, Platoon? platoon)
    {
        if (platoon is not null) PopulationSystem.HoldPlatoon(world, platoon.Id, _modId, false);

        var table = world.Characters;
        bool joined = table.TryResolveNext(_friend, out int s) && table.Cold(s) is { IsPlayer: true };
        string name = Label(IntroducerData.Of(introduction.Number)!);
        world.PostAbout(FactionOf(world, introduction), joined
            ? ModText.Format("The {1} Marlo sent has joined you.", name)
            : ModText.Format("The {1} Marlo sent will not be joining you. Marlo can send another.", name));
        Pending = null;
        _friend = CharacterId.None;
    }

    /// <summary>
    /// The first outpost of the faction at <paramref name="faction"/>; null when it has none (or no faction).
    /// </summary>
    internal static PlayerTown? Outpost(World world, int faction) =>
        faction >= 0 ? world.Buildings.Towns.Where(t => t.Owner == faction).MinBy(t => t.Number) : null;

    /// <summary>
    /// The faction an introduction is for, as a position in the faction list: the host's for an empty id, else the asking faction's (-1 when its
    /// record is gone).
    /// </summary>
    int FactionOf(World world, Introduction introduction) =>
        introduction.Faction.Length == 0 ? world.Player.Faction : _population?.Data.FactionIndex(introduction.Faction) ?? -1;

    /// <summary>
    /// The human faction that asked Marlo: the played faction of whichever of the two speakers a human plays (the first one's when both are),
    /// else the host's.
    /// </summary>
    internal static int Asker(World world, CharacterId a, CharacterId b) =>
        PlayedFaction(world, a) is >= 0 and var f ? f : PlayedFaction(world, b) is >= 0 and var g ? g : world.Player.Faction;

    /// <summary>
    /// The faction of a character a human plays (the host's or a clan's), else -1.
    /// </summary>
    static int PlayedFaction(World world, CharacterId character) =>
        world.Characters.TryResolveNext(character, out int slot) && world.Characters.Cold(slot) is { } c && world.Players.Of(c.Faction) is not null
            ? c.Faction
            : -1;

    /// <summary>
    /// A race character as the player reads it: "crab queen", "Leoma woman".
    /// </summary>
    static string Label(RaceCharacter character) => IntroducerData.Label(character);

    #endregion

    #region Debug spawns

    /// <summary>
    /// The faction a hostile debug spawn joins: the Dust Bandits.
    /// </summary>
    public const string Hostile = "200-gamedata.base";

    /// <summary>
    /// How far round the camera target a debug spawn is put.
    /// </summary>
    const float SpawnSpread = 30;

    /// <summary>
    /// The tag of hostile debug spawns.
    /// </summary>
    const string HostileTag = "debug spawn";

    /// <summary>
    /// A debug spawn: into a player squad (the selected character's, else the first), or as a held Dust Bandit squad of one, at the camera target.
    /// </summary>
    void Spawn(World world, SpawnRaceCommand command)
    {
        if (_population is null || IntroducerData.Of(command.Number) is not { } character) return;

        var at = new Vector2(command.At.X, command.At.Z);
        bool done = command.Hostile ? SpawnHostile(world, character, at) : SpawnToEdit(world, character, at, command);
        if (!done) world.Post(ModText.Format("Kenshi Races: could not spawn a {1} there (pick a walkable spot near your squad).", Label(character)));
    }

    /// <summary>
    /// A race character joining a player squad, given a <see cref="SpawnCoat"/> and handed to the character editor of the seat that asked when
    /// that is the host's (<see cref="OffersEditor"/>); false when it could not be placed.
    /// </summary>
    bool SpawnToEdit(World world, RaceCharacter character, Vector2 at, SpawnRaceCommand command)
    {
        var id = SpawnRecruit(world, character, at, command.Selected);
        if (id.IsNone) return false;

        world.Commands.Enqueue(Coat(world, id));
        if (OffersEditor(command)) _editor.Offer([id]);
        return true;
    }

    /// <summary>
    /// Whether a debug spawn opens the editor here: only for the host's seat (0), whose screen the frame's interface is; another seat's editor
    /// can't be opened from the host.
    /// </summary>
    internal static bool OffersEditor(SimCommand command) => command.Seat == 0;

    /// <summary>
    /// A race character in a player squad.
    /// </summary>
    CharacterId SpawnRecruit(World world, RaceCharacter character, Vector2 at, IReadOnlyList<CharacterId> selected)
    {
        var table = world.Characters;
        int squad = selected
            .Select(id => table.TryResolveNext(id, out int s) ? table.Cold(s) : null)
            .FirstOrDefault(c => c is { IsPlayer: true } && c.Faction == world.Player.Faction)?.SquadId
            ?? SquadManagement.PlayerSquads(world).FirstOrDefault()?.Id
            ?? -1;
        return _population!.SpawnIntoPlayerSquad(world, squad, character.Id, at);
    }

    /// <summary>
    /// The character the editor opens on next (a joining debug spawn, <see cref="Spawn"/>).
    /// </summary>
    readonly EditorQueue _editor;

    /// <summary>
    /// What a joining debug spawn wears, so the clothing's fit can be judged on its race: the Dustcoat
    /// (<c>3061-gamedata.base</c>) at quality 40, Standard, the debug items window's Medium band.
    /// </summary>
    const string SpawnCoat = "3061-gamedata.base";

    /// <summary>
    /// The quality of <see cref="SpawnCoat"/> (armour grades 5 / 20 / 40 / 60 / 80 / 95, Prototype to Masterwork).
    /// </summary>
    const int SpawnCoatQuality = 40;

    /// <summary>
    /// The order that puts on <paramref name="id"/>'s <see cref="SpawnCoat"/> the next tick, in place of anything worn there.
    /// </summary>
    internal static DebugGiveItem Coat(World world, CharacterId id) =>
        new(id, SpawnCoat, 1, SpawnCoatQuality) { Tick = world.Tick + 1, Equip = true };

    /// <summary>
    /// A race character alone in a Dust Bandit squad held where it stands, which fights the player's on sight.
    /// </summary>
    bool SpawnHostile(World world, RaceCharacter character, Vector2 at)
    {
        int id = Add(world, Hostile, IntroducerData.ArrivalSquad(character), at, 0, SpawnSpread);
        if (id < 0) return false;

        world.Platoons.Find(id)!.ModTags[_modId] = HostileTag;
        return true;
    }

    /// <summary>
    /// Adds a platoon of a template and faction round a point, homed at the nearest town, and holds it in the mod's name; -1 when that fails.
    /// </summary>
    int Add(World world, string faction, string template, Vector2 at, float minRadius, float maxRadius)
    {
        var data = _population!.Data;
        int index = data.FactionIndex(faction);
        var site = data.Sites.MinBy(s => Vector2.DistanceSquared(new Vector2(s.Position.X, s.Position.Z), at));
        int id = index < 0 || site is null ? -1 : _population.SpawnPlatoon(world, index, template, site.Index, at, minRadius, maxRadius);
        if (id >= 0) PopulationSystem.HoldPlatoon(world, id, _modId, true);

        return id;
    }

    #endregion

    #region Saving

    /// <summary>
    /// The save format's version.
    /// </summary>
    const byte Version = 4;

    /// <summary>
    /// Writes where the introducer lives, his walks with the Beastmaster and the introduction on its way.
    /// </summary>
    public void Write(Stream stream)
    {
        using var w = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true);
        w.Write(Version);
        w.Write((byte)(_introducer?.Home ?? IntroducerHome.BlackScratch));
        (_introducer?.Stroll ?? new MournStroll(_modId)).Write(w);
        w.Write(Pending is not null);
        if (Pending is not { } p) return;

        w.Write(p.Number);
        w.Write(p.Due);
        w.Write(p.Spawned);
        w.Write(p.ToldWaiting);
        w.Write(p.ToldArrived);
        w.Write(p.Faction);
    }

    /// <summary>
    /// Reads where the introducer lives, his walks and the introduction on its way: version 1 has no faction (the host's), versions 1 and 2 no
    /// home (Black Scratch), versions 1 to 3 no walks (none made); a newer version's data is ignored.
    /// </summary>
    public void Read(Stream stream)
    {
        using var r = new BinaryReader(stream, System.Text.Encoding.UTF8, leaveOpen: true);
        byte version = r.ReadByte();
        if (version is < 1 or > Version) return;

        var home = version >= 3 ? (IntroducerHome)r.ReadByte() : IntroducerHome.BlackScratch;
        if (_introducer is not null) _introducer.Home = home;
        if (version >= 4) (_introducer?.Stroll ?? new MournStroll(_modId)).Read(r);
        if (!r.ReadBoolean()) return;

        int number = r.ReadInt32();
        double due = r.ReadDouble();
        bool spawned = r.ReadBoolean(), toldWaiting = r.ReadBoolean(), toldArrived = r.ReadBoolean();
        string faction = version >= 2 ? r.ReadString() : "";
        Pending = new Introduction(number, due, faction) { Spawned = spawned, ToldWaiting = toldWaiting, ToldArrived = toldArrived };
    }

    /// <summary>
    /// Adds where the introducer lives, his walk and the introduction on its way to the state hash.
    /// </summary>
    public void Hash(ref StateHasher hasher)
    {
        if (_introducer is { } introducer)
        {
            hasher.Add((int)introducer.Home);
            hasher.Add((int)introducer.Stroll.Now);
            hasher.Add(introducer.Stroll.Walks);
        }

        hasher.Add(Pending is not null);
        if (Pending is not { } p) return;

        hasher.Add(p.Number);
        hasher.Add(p.Due);
        hasher.Add(p.Spawned);
        hasher.Add(p.ToldWaiting);
        hasher.Add(p.ToldArrived);
        hasher.Add(Rng.StableHash(p.Faction));
    }

    #endregion
}
