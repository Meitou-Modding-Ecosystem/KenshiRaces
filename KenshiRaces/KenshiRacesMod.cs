using GutenStructure.Localisation;
using GutenStructure.WhatsNew;
using KenshiRaces.Introductions;
using KenshiRaces.LoadCheck;
using Meitou.Data.Fcs;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Population;

namespace KenshiRaces;

/// <summary>
/// Kenshi Races' entry (docs/kenshi-races.md): adds the recruit talk and the introducer's records in the data phase, from the loaded game's own
/// records, so the shipped KenshiRaces.mod is empty; then the races' gear and damage rules (<see cref="RaceRules"/>), the introducer in Black
/// Scratch's bar and the debug spawns (<see cref="IntroductionSystem"/>). The races themselves come from the race packs (<see cref="RacePack"/>),
/// loaded after it; dependents add their own races with <see cref="RaceRecords"/> (docs/depending-on-kenshi-races.md).
/// </summary>
public sealed class KenshiRacesMod : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.races";

    public void EditData(ModDataContext c)
    {
        RecruitTalk.Add(c);
        foreach (var record in IntroducerData.Build(c.Data)) c.Apply(record);
    }

    /// <summary>
    /// The late data pass: every hat, a later mod's too, hides the races' head parts (<see cref="HatParts"/>).
    /// </summary>
    public void EditLateData(ModDataContext c) => HatParts.HideUnderHats(c);

    public void Initialize(ModContext c)
    {
        ModText.Register(c);
        var settings = new KenshiRacesSettings();
        HatParts.ShowLoaded(c, settings);
        WhatsNewWindow.Add(c, c.AddSettings(settings));
        c.AddDebugCommand("Kenshi Races: races", _ => Describe(c));
        c.AddDebugCommand(SpawnRaceRow.Label, d => SpawnRaceRow.Run(d, c.Data), hasField: true);
        var editor = new EditorQueue();
        c.AddFrame(_ => editor.Open(c.Interface));
        RaceRules.Register(c);
        RaceColours.Add(c, Races.All);
        HatParts.Register(c, settings);
        c.AddDialogueCondition(IntroducerData.NoneOnTheWay, IntroductionSystem.NoneOnTheWay);
        c.AddDialogueCondition(IntroducerData.GroupLoaded, check => check.Matches(IntroducerData.AnyLoaded(c.Data, check.Condition.Tag)));
        c.AddDialogueCondition(IntroducerData.RaceLoaded, check => RaceLoaded(c, check));
        c.AddDialogueEffect(IntroducerData.Introduce, IntroductionSystem.Introduce);
        c.AddSystem("introductions", b => new IntroductionSystem(b.Find<PopulationSystem>(), Id, c.Log, editor), SystemAnchor.End);
        if (c.Data.Find(Races.Recruit) is null) c.LogError("Kenshi Races' records are missing: the data phase did not add them (see the log).");
        RegisterLoadCheck(c);
    }

    /// <summary>
    /// The load check (docs/kenshi-races.md "Load check"): a warning now when no race pack is loaded, and after each loaded save whose characters
    /// name records the data lacks.
    /// </summary>
    static void RegisterLoadCheck(ModContext c)
    {
        var warning = new LoadWarning();
        c.AddUi(warning);
        c.AddSystem("load-check", _ => new LoadCheckSystem(c.Data, warning, c.LogError), SystemAnchor.End);
        if (Races.All.Any(s => c.Data.Find(s.RaceId) is not null)) return;

        c.LogError(WarningText.NoPacks);
        warning.Show([ModText.Get(WarningText.NoPacks)]);
    }

    /// <summary>
    /// The race-loaded dialogue condition: whether the RACE whose record number is the condition's tag is in the data (its race pack loaded).
    /// </summary>
    static bool RaceLoaded(ModContext c, DialogueCheck check) => check.Matches(c.Data.Find(IntroducerData.RaceOf(check.Condition.Tag)) is not null);

    /// <summary>
    /// Every fitted race loaded (this mod's and dependents'): name, id and mesh, one per line.
    /// </summary>
    static string Describe(ModContext c)
    {
        var lines = c.Records((int)FcsRecordType.Race)
            .Where(r => r.GetPath("male mesh").Contains(@"\items\races\", StringComparison.OrdinalIgnoreCase))
            .Select(r => $"{r.Name} ({r.StringId}): {r.GetPath("male mesh")}")
            .ToList();
        return lines.Count == 0 ? "No fitted races are loaded." : string.Join(Environment.NewLine, lines);
    }
}
