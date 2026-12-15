using System.Text.Json;
using Meitou.Modding;

namespace KenshiRaces.Tests;

/// <summary>
/// Each manifest and its code agree: the loader refuses a mod whose entry is missing or whose id differs from what its code registers under. The
/// packages load in one order (docs/kenshi-races.md "Packages"): Kenshi Animations, then Kenshi Races depending on it, then each race pack
/// depending on Kenshi Races, within its current minor.
/// </summary>
public sealed class ManifestTests
{
    /// <summary>
    /// A package: its folder, its entry type, its manifest id and the id it depends on (null for none).
    /// </summary>
    public sealed record Package(string Folder, Type Entry, string Id, string? Dependency);

    /// <summary>
    /// Every package, in load order.
    /// </summary>
    static readonly Package[] All =
    [
        new(KenshiAnimationsMod.Folder, typeof(KenshiAnimationsMod), KenshiAnimationsMod.Id, null),
        new(Races.Folder, typeof(KenshiRacesMod), KenshiRacesMod.Id, KenshiAnimationsMod.Id),
        new(Races.LeomaFolder, typeof(KenshiRacesLeoma.LeomaPack), KenshiRacesLeoma.LeomaPack.Id, KenshiRacesMod.Id),
        new(Races.CrevanFolder, typeof(KenshiRacesCrevan.CrevanPack), KenshiRacesCrevan.CrevanPack.Id, KenshiRacesMod.Id),
        new(Races.CrabfolkFolder, typeof(KenshiRacesCrabfolk.CrabfolkPack), KenshiRacesCrabfolk.CrabfolkPack.Id, KenshiRacesMod.Id),
        new(Races.TieflingFolder, typeof(KenshiRacesTiefling.TieflingPack), KenshiRacesTiefling.TieflingPack.Id, KenshiRacesMod.Id),
        new(Races.BatfolkFolder, typeof(KenshiRacesBatfolk.BatfolkPack), KenshiRacesBatfolk.BatfolkPack.Id, KenshiRacesMod.Id),
        new(Races.WolfkinFolder, typeof(KenshiRacesWolfkin.WolfkinPack), KenshiRacesWolfkin.WolfkinPack.Id, KenshiRacesMod.Id),
        new(Races.BeepbotFolder, typeof(KenshiRacesBeepbot.BeepbotPack), KenshiRacesBeepbot.BeepbotPack.Id, KenshiRacesMod.Id),
        new(Races.KatlonFolder, typeof(KenshiRacesKatlon.KatlonPack), KenshiRacesKatlon.KatlonPack.Id, KenshiRacesMod.Id),
        new(Races.ChibotFolder, typeof(KenshiRacesChibot.ChibotPack), KenshiRacesChibot.ChibotPack.Id, KenshiRacesMod.Id),
        new(Races.CatladyFolder, typeof(KenshiRacesCatlady.CatladyPack), KenshiRacesCatlady.CatladyPack.Id, KenshiRacesMod.Id),
        new(Races.OwlkindFolder, typeof(KenshiRacesOwlkind.OwlkindPack), KenshiRacesOwlkind.OwlkindPack.Id, KenshiRacesMod.Id),
        new(Races.ShekdomFolder, typeof(KenshiRacesShekdom.ShekdomPack), KenshiRacesShekdom.ShekdomPack.Id, KenshiRacesMod.Id),
        new(Races.VulpanFolder, typeof(KenshiRacesVulpan.VulpanPack), KenshiRacesVulpan.VulpanPack.Id, KenshiRacesMod.Id),
        new(Races.CheroponFolder, typeof(KenshiRacesCheropon.CheroponPack), KenshiRacesCheropon.CheroponPack.Id, KenshiRacesMod.Id),
        new(Races.LeviathanFolder, typeof(KenshiRacesLeviathan.LeviathanPack), KenshiRacesLeviathan.LeviathanPack.Id, KenshiRacesMod.Id),
        new(Races.ScavmenFolder, typeof(KenshiRacesScavmen.ScavmenPack), KenshiRacesScavmen.ScavmenPack.Id, KenshiRacesMod.Id),
        new(Races.MoonfangFolder, typeof(KenshiRacesMoonfang.MoonfangPack), KenshiRacesMoonfang.MoonfangPack.Id, KenshiRacesMod.Id),
        new(Races.InkolFolder, typeof(KenshiRacesInkol.InkolPack), KenshiRacesInkol.InkolPack.Id, KenshiRacesMod.Id),
        new(Races.BunnyFolder, typeof(KenshiRacesBunny.BunnyPack), KenshiRacesBunny.BunnyPack.Id, KenshiRacesMod.Id),
    ];

    public static TheoryData<string> Folders => [.. All.Select(p => p.Folder)];

    [Theory]
    [MemberData(nameof(Folders))]
    public void The_manifest_names_the_entry_its_id_and_the_package_below_it(string folder)
    {
        var (_, entryType, id, dependency) = All.Single(p => p.Folder == folder);
        using var manifest = Manifest(folder);
        var root = manifest.RootElement;

        var entry = entryType.Assembly.GetType(root.GetProperty("entry").GetString()!);
        Assert.Equal(entryType, entry);
        Assert.True(typeof(IMod).IsAssignableFrom(entry));
        Assert.True(typeof(IModDataPhase).IsAssignableFrom(entry));
        Assert.Equal(id, root.GetProperty("id").GetString());
        Assert.Equal(folder + ".dll", Assert.Single(root.GetProperty("assemblies").EnumerateArray()).GetString());

        if (dependency is null)
        {
            Assert.False(root.TryGetProperty("dependencies", out _));
            return;
        }

        var link = Assert.Single(root.GetProperty("dependencies").EnumerateArray());
        Assert.Equal(dependency, link.GetProperty("id").GetString());
        Assert.Matches(@"^>=\d+\.\d+\.\d+ " + NextMinor(DependencyFolder(dependency)) + "$", link.GetProperty("version").GetString());

        // Kenshi Animations is optional for Kenshi Races (docs/kenshi-races.md "Packages"); each pack needs Kenshi Races.
        bool optional = link.TryGetProperty("optional", out var flag) && flag.GetBoolean();
        Assert.Equal(dependency == KenshiAnimationsMod.Id, optional);
    }

    [Fact]
    public void Each_pack_holds_every_body_of_its_subraces_and_every_subrace_is_in_one_pack()
    {
        Assert.Equal(Races.All, Races.Packs.SelectMany(p => p.Subraces).OrderBy(s => Races.All.ToList().IndexOf(s)));
        var folders = Races.Packs.Select(g => g.Subraces.SelectMany(s => new[] { s.Male, s.Female }).OfType<RaceBody>().Select(b => b.Folder).Distinct());

        var packs = folders.Select(f => Assert.Single(f)).ToList();

        Assert.Equal(Races.Packs.Count, packs.Distinct().Count());
        Assert.All(packs, p => Assert.Contains(All, package => package.Folder == p));
    }

    [Fact]
    public void The_release_workflows_package_list_holds_every_package_in_load_order_with_its_slug()
    {
        using var list = JsonDocument.Parse(File.ReadAllText(RepoFile("packages.json")));
        var packages = list.RootElement.EnumerateArray().ToList();

        Assert.Equal(All.Select(p => p.Folder), packages.Select(p => p.GetProperty("folder").GetString()));
        Assert.All(packages, p => Assert.Matches("^kenshi-(animations|races(-[a-z]+)?)$", p.GetProperty("slug").GetString()));
        Assert.Equal(packages.Count, packages.Select(p => p.GetProperty("slug").GetString()).Distinct().Count());
    }

    [Fact]
    public void Every_package_has_a_Workshop_title_and_description_steamcmd_can_carry()
    {
        // tools/Publish-Workshop.ps1 and Workshop Watcher upload these (docs/kenshi-races.md "Workshop descriptions"): steamcmd copies a
        // description into a VDF value as is, and the watcher adds the MeitouClient version line itself.
        using var json = JsonDocument.Parse(File.ReadAllText(RepoFile("packages.json")));
        foreach (var package in json.RootElement.EnumerateArray())
        {
            string folder = package.GetProperty("folder").GetString()!;
            Assert.False(string.IsNullOrWhiteSpace(package.GetProperty("title").GetString()), $"{folder} has no title in packages.json.");

            string text = File.ReadAllText(RepoFile($"docs/workshop/{folder}.txt"));
            Assert.False(string.IsNullOrWhiteSpace(text), $"docs/workshop/{folder}.txt is empty.");
            Assert.DoesNotContain('"', text);
            Assert.DoesNotContain('\\', text);
            Assert.True(text.Length <= 7900, $"docs/workshop/{folder}.txt has {text.Length} characters.");
            Assert.DoesNotMatch(@"Requires Meitou(Client)? \d", text);
        }
    }

    /// <summary>
    /// The folder of the package of a manifest id.
    /// </summary>
    static string DependencyFolder(string id) => All.Single(p => p.Id == id).Folder;

    /// <summary>
    /// The upper bound a dependent names a package by: below its next minor (CLAUDE.md "Versioning").
    /// </summary>
    static string NextMinor(string folder)
    {
        using var manifest = Manifest(folder);
        var parts = manifest.RootElement.GetProperty("version").GetString()!.Split('.').Select(int.Parse).ToArray();
        return $"<{parts[0]}\\.{parts[1] + 1}\\.0";
    }

    /// <summary>
    /// A package's meitou.json in the repo.
    /// </summary>
    static JsonDocument Manifest(string folder) => JsonDocument.Parse(File.ReadAllText(RepoFile(Path.Combine(folder, "meitou.json"))));

    /// <summary>
    /// A file of the repo by its path from the root, found walking up from the test's output folder.
    /// </summary>
    static string RepoFile(string relative)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            string path = Path.Combine(dir.FullName, relative);
            if (File.Exists(path)) return path;
        }

        throw new FileNotFoundException($"No {relative} above " + AppContext.BaseDirectory);
    }
}
