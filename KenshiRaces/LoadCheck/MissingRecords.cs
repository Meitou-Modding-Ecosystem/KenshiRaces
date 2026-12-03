using Meitou.Data.Fcs;
using Meitou.Data.Save;

namespace KenshiRaces.LoadCheck;

/// <summary>
/// A record a save's characters name that the loaded data lacks (a CHARACTER they were made from, or the RACE of their look), and the names of the
/// characters naming it.
/// </summary>
sealed record MissingRecord(string Id, IReadOnlyList<string> Characters);

/// <summary>
/// Finds the saved characters whose record or race is missing from the data (docs/kenshi-races.md "Load check"): the game makes such a character
/// from the Exile, or leaves it out, and the next save keeps that (MeitouClient docs/formats/save.md "Missing character records"). Read from the
/// save's platoon files on disk, which still name the records the save was made with.
/// </summary>
static class MissingRecords
{
    /// <summary>
    /// The missing records of the platoon files' characters, by id; <paramref name="loaded"/> answers whether the data has a record.
    /// </summary>
    public static IReadOnlyList<MissingRecord> Find(IEnumerable<SaveFile> platoonFiles, Func<string, bool> loaded)
    {
        var names = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var character in platoonFiles.SelectMany(Characters))
        {
            foreach (string id in Missing(character, loaded)) Add(names, id, character.Name);
        }

        return [.. names.Select(p => new MissingRecord(p.Key, [.. p.Value]))];
    }

    /// <summary>
    /// The missing records of every platoon file in <paramref name="folder"/>; an unreadable file is told to <paramref name="problem"/> and skipped.
    /// </summary>
    public static IReadOnlyList<MissingRecord> Find(SaveFolder folder, Func<string, bool> loaded, Action<string> problem) =>
        Find(PlatoonFiles(folder, problem), loaded);

    /// <summary>
    /// The platoon files of a save folder, read one at a time.
    /// </summary>
    static IEnumerable<SaveFile> PlatoonFiles(SaveFolder folder, Action<string> problem)
    {
        string prefix = SaveFolder.PlatoonDirectory + "/";
        foreach (string name in folder.Names.Where(n => n.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
        {
            SaveFile? file = null;
            try
            {
                file = folder.ReadFile(name);
            }
            catch (Exception e) when (e is IOException or FcsFormatException)
            {
                problem($"{name}: {e.Message}");
            }

            if (file is not null) yield return file;
        }
    }

    /// <summary>
    /// The characters of one platoon file.
    /// </summary>
    static IEnumerable<SaveCharacter> Characters(SaveFile file)
    {
        var platoon = new SavePlatoon(new FcsRecord(), file);
        SaveGame.BuildCharacters(platoon);
        return platoon.Characters;
    }

    /// <summary>
    /// The character's record and race, where the data lacks them.
    /// </summary>
    static IEnumerable<string> Missing(SaveCharacter character, Func<string, bool> loaded)
    {
        if (character.RecordId.Length > 0 && !loaded(character.RecordId)) yield return character.RecordId;
        if (RaceOf(character) is { } race && !loaded(race)) yield return race;
    }

    /// <summary>
    /// The race the character's saved look names; null without one.
    /// </summary>
    static string? RaceOf(SaveCharacter character) =>
        character.Appearance?.References.GetValueOrDefault("race") is [var first, ..] ? first.TargetStringId : null;

    /// <summary>
    /// Adds a character's name under a missing id.
    /// </summary>
    static void Add(SortedDictionary<string, SortedSet<string>> names, string id, string name)
    {
        if (!names.TryGetValue(id, out var set)) names[id] = set = new SortedSet<string>(StringComparer.Ordinal);
        set.Add(name.Length > 0 ? name : "(unnamed)");
    }
}
