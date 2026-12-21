using System.Numerics;
using GutenStructure.Localisation;
using Meitou.Data.Gameplay;
using Meitou.Data.World;
using Meitou.Simulation;
using Meitou.Simulation.Factions;
using Meitou.Simulation.Population;

namespace KenshiRaces.Introductions;

/// <summary>
/// Where the introducer lives (saved): Black Scratch's bar, else Mourn's town square.
/// </summary>
enum IntroducerHome : byte
{
    /// <summary>
    /// The bar of Black Scratch.
    /// </summary>
    BlackScratch,

    /// <summary>
    /// The town square of Mourn: Black Scratch is gone from the data, holds no bar (a world state's override, ruins), or has no bar with doors
    /// once loaded.
    /// </summary>
    Mourn,
}

/// <summary>
/// Keeps the introducer (<see cref="IntroducerData"/>) at home (<see cref="IntroducerHome"/>): in the bar of Black Scratch, the Tech Hunters'
/// town, else in Mourn's town square. Once the home's zone is loaded the mod adds his platoon there and holds it in its name (saved, so he is
/// added once), walks him back to his spot whenever he stands idle away from it, and puts him back when he is lost far from it. In Mourn he takes
/// Husbandry's Beastmaster for walks (<see cref="MournStroll"/>). Serial steps only.
/// </summary>
sealed class Introducer(PopulationSystem population, string modId, Action<string> log)
{
    #region Home

    /// <summary>
    /// Black Scratch's TOWN record, the SQUAD_TEMPLATE of its bar's residents ("Adventurer Waystation Bar"), whose home is the bar, and that
    /// template's leader, the barman. A mod may give the town other bar residents with the same barman (Universal Wasteland Expansion swaps in
    /// "Adventurer Waystation Bar (BS)", <c>5030376-Universal Wasteland Expansion.mod</c>).
    /// </summary>
    public const string Town = "55656-rebirth.mod", BarResidents = "44856-rebirth.mod", Barman = "44860-rebirth.mod";

    /// <summary>
    /// Mourn's TOWN record (editor name "Capital").
    /// </summary>
    public const string Mourn = "963-gamedata.base";

    /// <summary>
    /// The editor's BuildingDesignation BD_BAR on a SQUAD_TEMPLATE.
    /// </summary>
    const int DesignationBar = 3;

    /// <summary>
    /// Game hours a loaded Black Scratch may show no bar with doors before he moves to Mourn.
    /// </summary>
    const double NoBarHours = 1;

    /// <summary>
    /// Where he lives; saved by <see cref="IntroductionSystem"/>.
    /// </summary>
    public IntroducerHome Home { get; set; }

    /// <summary>
    /// When a loaded Black Scratch was first seen without a bar with doors, in game hours; null while it has one or is not loaded.
    /// </summary>
    double? _noBarSince;

    /// <summary>
    /// Moves him to Mourn when Black Scratch can no longer have him: gone from the data, no bar residents in its town record now (its override's
    /// included), ruins, or loaded for <see cref="NoBarHours"/> without a bar with doors. He never moves back.
    /// </summary>
    void CheckHome(World world)
    {
        if (Home != IntroducerHome.BlackScratch || !BlackScratchGone(world)) return;

        Home = IntroducerHome.Mourn;
        _spot = null;
        _site = null;
        log("kenshi races: Black Scratch has no bar for the introducer; he lives in Mourn's town square");
    }

    /// <summary>
    /// Whether Black Scratch can no longer have him (see <see cref="CheckHome"/>).
    /// </summary>
    bool BlackScratchGone(World world)
    {
        if (Site(Town) is not { } site || !HasBarResidents(site)) return true;
        if (_spot is not null || !Loaded(world, site) || Bar(world, site) is not null)
        {
            _noBarSince = null;
            return false;
        }

        _noBarSince ??= world.GameHours;
        return world.GameHours - _noBarSince >= NoBarHours;
    }

    /// <summary>
    /// Whether the town as it is now (its override's residents, with the placement's own unless the override replaces them) houses bar residents
    /// (<see cref="Rank"/> 0 to 2) and is no ruins.
    /// </summary>
    bool HasBarResidents(TownSite site)
    {
        if (site.Town.Type == TownType.Ruins) return false;

        var residents = site.Replacement is not null && !site.Town.ResidentsOverride
            ? site.Town.Residents.Concat(site.Record.Residents)
            : site.Town.Residents;
        return residents.Any(r => BarRank(r.Id, false) is >= 0 and <= 2);
    }

    /// <summary>
    /// The placed town of TOWN record <paramref name="id"/>; null when the data has none.
    /// </summary>
    TownSite? Site(string id) => population.Data.Sites.FirstOrDefault(s => s.Record.Id == id);

    /// <summary>
    /// Whether a town's zone is loaded: one of its buildings has its doors registered.
    /// </summary>
    static bool Loaded(World world, TownSite site) => site.Buildings.Any(b => world.Fixtures.DoorsByBuilding[b.Key].Any());

    #endregion

    #region Keeping

    /// <summary>
    /// The tag that finds his platoon again after a load (<see cref="Platoon.ModTags"/>).
    /// </summary>
    public const string Tag = "introducer";

    /// <summary>
    /// How near his spot counts as there, and how far from it he is put straight back instead of walked, in game units.
    /// </summary>
    const float SpotReach = 20, LostReach = 150;

    /// <summary>
    /// How far above or below his spot he is put straight back (a roof or a cellar over or under it), in game units.
    /// </summary>
    const float LostHeight = 30;

    /// <summary>
    /// How far round his spot his platoon may be added.
    /// </summary>
    const float SpawnSpread = 10;

    /// <summary>
    /// Game hours between tries to place him when a try fails.
    /// </summary>
    const double RetryHours = 1;

    /// <summary>
    /// His spot at home, found once while it is loaded.
    /// </summary>
    Vector3? _spot;

    /// <summary>
    /// His home town's site.
    /// </summary>
    TownSite? _site;

    /// <summary>
    /// When the next try to place him may run, in game hours.
    /// </summary>
    double _nextTry;

    /// <summary>
    /// Whether a failed try was logged (once).
    /// </summary>
    bool _toldFailed;

    /// <summary>
    /// Whether finding no bar in a loaded Black Scratch was logged (once).
    /// </summary>
    bool _toldNoBar;

    /// <summary>
    /// His walks with the Beastmaster in Mourn.
    /// </summary>
    readonly MournStroll _stroll = new(modId);

    /// <summary>
    /// His walks with the Beastmaster, for the state hash and the chatter.
    /// </summary>
    public MournStroll Stroll => _stroll;

    /// <summary>
    /// Him, loaded at home, as of the last check; null when he is not.
    /// </summary>
    public int? Him { get; private set; }

    /// <summary>
    /// One check: picks his home, places him while it is loaded and his platoon is not in the world yet, and keeps his loaded self at his spot (also
    /// after a load, when his platoon is found by its tag) or out walking with the Beastmaster. A platoon left in Black Scratch when he moved is taken
    /// away while off screen and added again in Mourn.
    /// </summary>
    public void Run(World world)
    {
        Him = null;
        CheckHome(world);
        var platoon = world.Platoons.FindByTag(modId, Tag);
        if (platoon is not null && LeftBehind(platoon))
        {
            world.Platoons.Remove(platoon.Id);
            platoon = null;
        }

        var spot = Spot(world);
        if (platoon is null && spot is { } free) platoon = Spawn(world, free);
        if (platoon is null || spot is not { } at) return;

        PopulationSystem.HoldPlatoon(world, platoon.Id, modId, true);
        if (platoon.SquadId < 0 || world.Squads.Find(platoon.SquadId) is not { } squad || Placing.Member(world, squad) is not { } him) return;

        Him = him;
        KeepName(world, him);
        if (_stroll.Run(world, him, at, Home == IntroducerHome.Mourn)) return;

        KeepAtSpot(world, him, at);
    }

    /// <summary>
    /// How far from Mourn's centre his off-screen platoon may be before it counts as left in Black Scratch.
    /// </summary>
    const float MovedReach = 3000;

    /// <summary>
    /// Whether his platoon is off screen far from Mourn while he lives there: left in Black Scratch when he moved, to be taken away and added
    /// again in Mourn.
    /// </summary>
    bool LeftBehind(Platoon platoon) =>
        Home == IntroducerHome.Mourn && platoon.SquadId < 0 && Site(Mourn) is { } mourn
        && Vector2.Distance(platoon.Position, new Vector2(mourn.Position.X, mourn.Position.Z)) > MovedReach;

    /// <summary>
    /// His spot at home: in Black Scratch the bar's first general node, else its first bar node, else its origin; in Mourn the town square
    /// (<see cref="Square"/>). Null while the home or its bar is not in the world.
    /// </summary>
    Vector3? Spot(World world)
    {
        if (_spot is not null) return _spot;

        var spot = Home == IntroducerHome.Mourn ? MournSpot(world) : BarSpot(world);
        if (spot is null) return null;

        _site = Site(Home == IntroducerHome.Mourn ? Mourn : Town);
        _spot = spot;
        return _spot;
    }

    /// <summary>
    /// His spot in Black Scratch's bar; null while Black Scratch or a bar with doors is not in the world.
    /// </summary>
    Vector3? BarSpot(World world)
    {
        if (Site(Town) is not { } site || site.Buildings.Count == 0) return null;
        if (Bar(world, site) is not { } bar)
        {
            if (Loaded(world, site) && !_toldNoBar) log("kenshi races: Black Scratch has no bar with doors for the introducer yet; looking again while it is loaded");
            _toldNoBar |= Loaded(world, site);
            return null;
        }

        return Inside(bar) ?? bar.Position;
    }

    /// <summary>
    /// His spot inside a bar: its first general node, else its first bar node, else its first other node that is no bed, else its first furniture,
    /// else its first bed; null when its layout has none (a mod's bar may have no general or bar node).
    /// </summary>
    internal static Vector3? Inside(TownBuilding bar) =>
        bar.Of(HomeSpotKind.General)
            .Concat(bar.Of(HomeSpotKind.Bar))
            .Concat(bar.Spots.Where(s => s.Kind != HomeSpotKind.Bed))
            .Concat(bar.Furniture)
            .Concat(bar.Spots)
            .Select(s => (Vector3?)s.Position)
            .FirstOrDefault();

    /// <summary>
    /// His spot in Mourn's town square; null while Mourn is not loaded.
    /// </summary>
    Vector3? MournSpot(World world) => Site(Mourn) is { } site && Loaded(world, site) ? Square(world, site) : null;

    /// <summary>
    /// The town square: the open ground nearest the town's centre on its street level (the median of its buildings' lowest doors; Mourn lies in a
    /// pit whose roofs are level with the terrain round it), searched in rings of <see cref="SquareStep"/> out to <see cref="SquareReach"/>;
    /// null while the ground there is not loaded, the centre when none is open.
    /// </summary>
    static Vector3? Square(World world, TownSite site)
    {
        float floor = StreetLevel(world, site);
        var walk = world.Walkability;
        var centre = new Vector2(site.Position.X, site.Position.Z);
        foreach (var p in Rings(centre))
        {
            if (walk.AwaitsMesh(p.X, p.Y)) return null;
            if (!walk.IsWalkable(p.X, p.Y, floor)) continue;

            float y = walk.GroundHeight(p.X, p.Y, floor);
            if (MathF.Abs(y - floor) <= StreetSlack) return new Vector3(p.X, y, p.Y);
        }

        return new Vector3(centre.X, floor, centre.Y);
    }

    /// <summary>
    /// The ring search's step and reach, and how far the square's ground may lie off the street level, in game units.
    /// </summary>
    const float SquareStep = 20, SquareReach = 400, StreetSlack = 15;

    /// <summary>
    /// The points round <paramref name="centre"/>: the centre, then rings <see cref="SquareStep"/> apart, 16 points each.
    /// </summary>
    static IEnumerable<Vector2> Rings(Vector2 centre)
    {
        yield return centre;
        for (float r = SquareStep; r <= SquareReach; r += SquareStep)
        {
            for (int i = 0; i < 16; i++)
            {
                float a = i * MathF.Tau / 16;
                yield return centre + r * new Vector2(MathF.Cos(a), MathF.Sin(a));
            }
        }
    }

    /// <summary>
    /// A town's street level: the median of its buildings' lowest door heights.
    /// </summary>
    static float StreetLevel(World world, TownSite site)
    {
        var lowest = site.Buildings
            .Select(b => world.Fixtures.DoorsByBuilding[b.Key].Select(d => d.Position.Y).DefaultIfEmpty(float.NaN).Min())
            .Where(y => !float.IsNaN(y))
            .Order()
            .ToList();
        return lowest.Count == 0 ? site.Position.Y : lowest[lowest.Count / 2];
    }

    /// <summary>
    /// The town's bar with doors that best fits (<see cref="BarRank"/>), the first in the town's order among equals; null when none fits.
    /// </summary>
    TownBuilding? Bar(World world, TownSite site) =>
        site.Buildings
            .Select(b => (Building: b, Rank: BarRank(world.Fixtures.ResidentsTemplate(b), b.IsBar)))
            .Where(x => x.Rank >= 0 && world.Fixtures.DoorsByBuilding[x.Building.Key].Any())
            .OrderBy(x => x.Rank)
            .Select(x => (TownBuilding?)x.Building)
            .FirstOrDefault();

    /// <summary>
    /// How well a building whose residents are <paramref name="template"/> fits as his bar, from the data: see <see cref="Rank"/>.
    /// </summary>
    int BarRank(string template, bool isBar)
    {
        var record = template.Length == 0 ? null : population.Data.Db.Find(template);
        var squad = record is null ? null : SquadTemplate.From(record);
        return Rank(template, squad?.Leader?.Id, squad?.BuildingDesignation ?? 0, isBar);
    }

    /// <summary>
    /// How well a building fits as his bar, lower first: 0 the waystation bar's residents, 1 other residents led by its barman (a mod's
    /// replacement), 2 other bar residents (BuildingDesignation BD_BAR), 3 any other building with a bar; -1 not a bar.
    /// </summary>
    internal static int Rank(string template, string? leader, int designation, bool isBar) =>
        template == BarResidents ? 0
        : leader == Barman ? 1
        : designation == DesignationBar ? 2
        : isBar ? 3
        : -1;

    /// <summary>
    /// Adds his platoon at his spot, tagged; null when that fails, tried again an hour later.
    /// </summary>
    Platoon? Spawn(World world, Vector3 spot)
    {
        if (world.GameHours < _nextTry) return null;

        int faction = population.Data.FactionIndex(IntroducerData.Drifters);
        var around = new Vector2(spot.X, spot.Z);
        int id = faction < 0 ? -1 : population.SpawnPlatoon(world, faction, IntroducerData.Squad, _site!.Index, around, 0, SpawnSpread);
        if (world.Platoons.Find(id) is not { } platoon)
        {
            _nextTry = world.GameHours + RetryHours;
            if (!_toldFailed) log("kenshi races: could not place the introducer (are the records loaded?); trying hourly");
            _toldFailed = true;
            return null;
        }

        platoon.ModTags[modId] = Tag;
        string where = Home == IntroducerHome.Mourn ? "Mourn's town square" : "Black Scratch's bar";
        log($"kenshi races: {IntroducerData.Name} takes his place in {where} at {spot.X:0}, {spot.Z:0}");
        return platoon;
    }

    /// <summary>
    /// Gives him his own name back: the mod's records before 0.24.25 left him <c>named</c>, so a Marlo saved then has a random name.
    /// </summary>
    static void KeepName(World world, int him)
    {
        string name = ModText.Get(IntroducerData.Name);
        if (world.Characters.Cold(him) is { } cold && cold.Name != name) cold.Name = name;
    }

    /// <summary>
    /// Walks him back to his spot whenever he stands idle away from it, and puts him there when he is far from it, or on another floor, out of a
    /// fight.
    /// </summary>
    static void KeepAtSpot(World world, int him, Vector3 spot)
    {
        var cold = world.Characters.Cold(him)!;
        var at = world.Characters.Next[him].Position;
        float away = Placing.Flat(at, spot);
        bool lost = away > LostReach || (away <= SpotReach && MathF.Abs(at.Y - spot.Y) > LostHeight);
        if (lost && Placing.Idle(world, him, cold))
        {
            Placing.PutAt(world, him, spot);
            return;
        }

        if (away <= SpotReach || !Placing.Idle(world, him, cold)) return;

        Placing.Walk(world, him, spot);
    }

    #endregion
}
