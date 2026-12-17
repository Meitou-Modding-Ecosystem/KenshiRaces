using GutenStructure.Localisation;
using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Modding;

namespace KenshiRaces;

/// <summary>
/// Builds a fitted race's records in the data phase (docs/kenshi-races.md "Records"): a RACE per subrace copied from the game's Greenlander with
/// the fitted bodies' files, a CHARACTER per character copied from the game's Drifter with no kit and the recruit talk, and a RACE_GROUP per race
/// so the character editor lists it. Copies of the loaded game's own records, so no game content ships with a mod. Dependents call these from
/// their own <c>EditData</c> for their own races and subraces.
/// </summary>
public static class RaceRecords
{
    /// <summary>
    /// The game's RACE the races are copied from (Greenlander: the human stats, animations, voices and limits), and its name as a fallback.
    /// </summary>
    public const string Greenlander = "17-gamedata.quack", GreenlanderName = "Greenlander";

    /// <summary>
    /// Kenshi Animations' ANIMATION_FILE (its <c>AnimationRecords.File</c>): an optional dependency, so Kenshi Races names it by id and never by
    /// its types, and links it only when it is loaded.
    /// </summary>
    public const string AnimationFile = "40-KenshiRaces.mod";

    /// <summary>
    /// The game's CHARACTER a race's character is copied from (Drifter: a plain wanderer), and its name as a fallback.
    /// </summary>
    public const string Drifter = "2205-gamedata.base", DrifterName = "Drifter";

    /// <summary>
    /// The character editor's limits for fitted bodies (docs/kenshi-races.md "Character editor"): the human body sliders, no face sliders.
    /// Dependents' subraces may use it too.
    /// </summary>
    public const string EditorLimits = $@".\mods\{Races.Folder}\items\races\kenshiraces_editor.xml";

    /// <summary>
    /// The character editor's limits for the races wearing the human head: <see cref="EditorLimits"/> with the human face sliders, the chest and the
    /// bust (docs/kenshi-races.md "Character editor").
    /// </summary>
    public const string FaceEditorLimits = $@".\mods\{Races.Folder}\items\races\kenshiraces_editor_faces.xml";

    /// <summary>
    /// The character editor's limits for the races whose skin takes the skin tone (<see cref="RaceBody.SkinTone"/>): <see cref="FaceEditorLimits"/>
    /// with a skin tone slider from human tones through red and purple to blue-grey (docs/kenshi-races.md "Character editor").
    /// </summary>
    public const string TintedEditorLimits = $@".\mods\{Races.Folder}\items\races\kenshiraces_editor_tinted.xml";

    /// <summary>
    /// The character editor's limits for bodies whose bright plates take the skin tone (<see cref="RaceBody.PlateTone"/>): <see cref="EditorLimits"/>
    /// with a Skin Tone slider from the plates' own colour (the default) down to the Skeleton's dark brownish grey.
    /// </summary>
    internal const string PlateEditorLimits = $@".\mods\{Races.Folder}\items\races\kenshiraces_editor_plates.xml";

    /// <summary>
    /// The character editor's limits for bodies whose red skin takes the skin tone (<see cref="RaceBody.RedTone"/>): <see cref="EditorLimits"/> with
    /// a Skin Tone slider from an orange red through the skin's own red (the default) and darker reds to black.
    /// </summary>
    internal const string RedEditorLimits = $@".\mods\{Races.Folder}\items\races\kenshiraces_editor_reds.xml";

    /// <summary>
    /// The character editor's limits for subraces whose female body's bust rides the female rig's Boob bones (<see cref="RaceBody.BustSlider"/>):
    /// <see cref="EditorLimits"/> with Breast size for women.
    /// </summary>
    internal const string BustEditorLimits = $@".\mods\{Races.Folder}\items\races\kenshiraces_editor_bust.xml";

    /// <summary>
    /// The tieflings' character editor limits: the Scorchlander's sliders with a Skin Tone slider from red through purple and blue to near black.
    /// </summary>
    internal const string TieflingEditorLimits = $@".\mods\{Races.Folder}\items\races\kenshiraces_editor_tiefling.xml";

    /// <summary>
    /// The CHARACTER's lists emptied: no kit, no money to spend.
    /// </summary>
    internal static readonly string[] KitLists = ["backpack", "clothing", "inventory", "shopping", "weapons"];

    /// <summary>
    /// Adds each of <paramref name="group"/>'s subraces (<see cref="Add"/>) and its RACE_GROUP listing them, or, for the game's own group
    /// (<see cref="RaceGroup.Existing"/>), joins them to it (<see cref="JoinGroup"/>).
    /// </summary>
    public static void AddGroup(ModDataContext c, RaceGroup group, string? talk = Races.Recruit)
    {
        foreach (var subrace in group.Subraces) Add(c, subrace, talk);
        if (group.Existing)
        {
            foreach (var subrace in group.Subraces) JoinGroup(c, group.Id, subrace.RaceId);
            return;
        }

        var record = c.Add(group.Id, FcsRecordType.RaceGroup, ModText.Get(group.Name));
        record.References["races"] = [.. group.Subraces.Select(s => new FcsReference(s.RaceId, 0, 0, 0))];
    }

    /// <summary>
    /// Adds <paramref name="subrace"/>'s RACE and its CHARACTERs to the data, each CHARACTER with <paramref name="talk"/> as its dialogue
    /// (default: Kenshi Races' recruit talk; null for none). The RACE is listed by the editor only once a RACE_GROUP holds it
    /// (<see cref="AddGroup"/>, <see cref="JoinGroup"/>). Throws when the game lacks Greenlander or Drifter.
    /// </summary>
    public static void Add(ModDataContext c, Subrace subrace, string? talk = Races.Recruit)
    {
        FillRace(c.Add(subrace.RaceId, FcsRecordType.Race, subrace.Name), c.Data, subrace);
        if (HairOf(subrace) is { } hair) AddHair(c, subrace, hair);
        foreach (var character in subrace.Characters)
            FillCharacter(c.Add(character.Id, FcsRecordType.Character, character.Name), c.Data, subrace, character, talk);
    }

    /// <summary>
    /// Adds a RACE (another mod's subrace, e.g. a ghost crab) to a race's RACE_GROUP, e.g. <see cref="Races.CrabfolkGroup"/>, so the editor lists
    /// it as one of that race's subraces (an edit adds the entry to the group's list). The group must be in the data: Kenshi Races' groups are,
    /// for a dependent's data phase.
    /// </summary>
    public static void JoinGroup(ModDataContext c, string groupId, string raceId)
    {
        c.Edit(groupId).References["races"] = [new FcsReference(raceId, 0, 0, 0)];
    }

    /// <summary>
    /// Fills a new RACE: its model's fields and lists (<see cref="RaceTraits.Model"/>, else the Greenlander's), then each gender's body files (a single-gender race wears its one body for both), no
    /// heads, hair or random faces (the body has its own head) unless it wears the human head, no shirts (they paint the human body's uv layout),
    /// playable in the character editor with <see cref="EditorLimits"/> (<see cref="FaceEditorLimits"/> with the human head), the animation
    /// library linked when Kenshi Animations is loaded (<see cref="LinkAnimations"/>) and the subrace's traits.
    /// </summary>
    public static void FillRace(FcsRecord race, GameDatabase game, Subrace subrace)
    {
        var model = subrace.Traits?.Model ?? RaceModel.Greenlander;
        CopyFrom(Model(game, FcsRecordType.Race, model.Id, model.Name), race);
        race.Bools["single gender"] = subrace.SingleGender;
        race.Bools["no shirts"] = true;
        race.Bools["playable"] = true;
        race.Bools[OffspringField] = true;
        if (RaceLore.Of(subrace) is { } lore) race.Strings[RaceLore.Field] = ModText.Get(lore);
        if (EditorLimitsOf(subrace) is { } limits) race.Filenames["editor limits"] = limits;
        SetBody(race, "male", subrace.Body(female: false));
        SetBody(race, "female", subrace.Body(female: true));

        if (!subrace.HumanHead) DropHead(race);
        if (HairOf(subrace) is { } hair) SetHair(race, hair);
        LinkAnimations(race, game);
        if (subrace.Traits is { } traits) SetTraits(race, game, traits);
    }

    /// <summary>
    /// Adds Kenshi Animations' file to a new race's <c>animation files</c> when its records are loaded (it links the races it finds itself, and
    /// Kenshi Races' races come later in the data phase); without it the race keeps its model's animations only.
    /// </summary>
    static void LinkAnimations(FcsRecord race, GameDatabase game)
    {
        if (game.Find(AnimationFile) is null) return;

        race.References["animation files"] = [.. race.References.GetValueOrDefault("animation files") ?? [], new FcsReference(AnimationFile, 0, 0, 0)];
    }

    /// <summary>
    /// The editor limits a subrace's RACE uses: its body's own if it names them, its model's for the game's own human body (null: kept), tinted with a skin tone, with faces with
    /// the human head, with Breast size for a female body whose bust takes the slider, else the fitted bodies'.
    /// </summary>
    static string? EditorLimitsOf(Subrace subrace) =>
        (subrace.Male ?? subrace.Female) switch
        {
            { EditorLimits: { } own } => own,
            { GameBody: true } => null,
            { SkinTone: true } => TintedEditorLimits,
            { PlateTone: true } => PlateEditorLimits,
            { RedTone: true } => RedEditorLimits,
            _ when subrace.HumanHead => FaceEditorLimits,
            _ => subrace.Female is { BustSlider: true } ? BustEditorLimits : EditorLimits,
        };

    /// <summary>
    /// The RACE field that registers a race for children with Repopulate The Wasteland (its men sire, its women carry: that mod's defaults); data
    /// only, so nothing depends on that mod and without it the field does nothing.
    /// </summary>
    public const string OffspringField = "rtw offspring";

    /// <summary>
    /// The RACE fields <see cref="RaceRules"/> reads back: head gear allowed by name, footwear refused by name, no weapons, damage taken.
    /// </summary>
    public const string HatsOnlyField = "kenshi races hats only", NoFootwearField = "kenshi races no footwear",
        NoWeaponsField = "kenshi races no weapons", DamageTakenField = "kenshi races damage taken";

    /// <summary>
    /// Writes <paramref name="traits"/> into a new RACE (docs/kenshi-races.md "Traits"): the aptitude lists (replacing the model's unless both are
    /// empty), part
    /// health, the slot flags, the fists and the fields <see cref="RaceRules"/> reads.
    /// </summary>
    static void SetTraits(FcsRecord race, GameDatabase game, RaceTraits traits)
    {
        if (traits.Good.Count + traits.Bad.Count > 0) SetAptitudes(race, traits);
        if (traits.Health is { } health) SetHealth(race, game, health);
        if (traits.Hunger != 1) race.Floats["hunger rate"] = race.Floats.GetValueOrDefault("hunger rate", 1) * traits.Hunger;
        race.Bools["no hats"] = traits.NoHats;
        race.Bools["no shoes"] = traits.NoShoes;
        if (traits.Fists is { } fists)
        {
            race.References["fists lv1"] = [new FcsReference(fists, 0, 0, 0)];
            race.References["fists lv100"] = [new FcsReference(fists, 0, 0, 0)];
        }

        race.Strings[HatsOnlyField] = string.Join('|', traits.HatsOnly ?? []);
        race.Strings[NoFootwearField] = string.Join('|', traits.NoFootwear ?? []);
        race.Bools[NoWeaponsField] = traits.NoWeapons;
        race.Floats[DamageTakenField] = traits.DamageTaken;
    }

    /// <summary>
    /// The RACE's <c>stats good&lt;N&gt;</c> and <c>stats bad&lt;N&gt;</c> (x1.2 and x0.8), and <c>strength</c> for the strength entry, which the game
    /// lays over the lists (engine docs/game/character-stats.md "Races").
    /// </summary>
    static void SetAptitudes(FcsRecord race, RaceTraits traits)
    {
        foreach (string key in race.Ints.Keys.Where(k => k.StartsWith("stats good") || k.StartsWith("stats bad")).ToList()) race.Ints.Remove(key);

        var good = traits.Good.Where(s => s != StatsEnumerated.Strength).ToList();
        var bad = traits.Bad.Where(s => s != StatsEnumerated.Strength).ToList();
        for (int i = 0; i < good.Count; i++) race.Ints[$"stats good{i}"] = (int)good[i];
        for (int i = 0; i < bad.Count; i++) race.Ints[$"stats bad{i}"] = (int)bad[i];

        race.Floats["strength"] = traits.Good.Contains(StatsEnumerated.Strength) ? 1.2f
            : traits.Bad.Contains(StatsEnumerated.Strength) ? 0.8f
            : 1;
    }

    /// <summary>
    /// Each <c>combat anatomy</c> entry's value 1 (the part's base hit points) by its LOCATIONAL_DAMAGE record's name; the hit weights stay.
    /// </summary>
    static void SetHealth(FcsRecord race, GameDatabase game, PartHealth health)
    {
        if (!race.References.TryGetValue("combat anatomy", out var parts)) return;

        for (int i = 0; i < parts.Count; i++)
        {
            string name = game.Find(parts[i].TargetStringId)?.Name ?? "";
            parts[i] = parts[i] with { Value1 = HitPoints(name, health, parts[i].Value1) };
        }
    }

    /// <summary>
    /// A body part's hit points by its record's name (Head, Chest, Stomach, Left/Right Arm, Left/Right Leg); another part keeps
    /// <paramref name="current"/>.
    /// </summary>
    static int HitPoints(string part, PartHealth health, int current) => part switch
    {
        "Head" => health.Head,
        "Chest" => health.Chest,
        "Stomach" => health.Stomach,
        _ when part.EndsWith(" Arm") => health.Arms,
        _ when part.EndsWith(" Leg") => health.Legs,
        _ => current,
    };

    /// <summary>
    /// Fills a new CHARACTER: Drifter's fields and lists, of the character's gender, no kit, money or bounty, of the subrace, with
    /// <paramref name="talk"/> as its dialogue when given.
    /// </summary>
    public static void FillCharacter(FcsRecord record, GameDatabase game, Subrace subrace, RaceCharacter character, string? talk = Races.Recruit)
    {
        CopyFrom(Model(game, FcsRecordType.Character, Drifter, DrifterName), record);
        record.Ints["female chance"] = character.Female && !subrace.SingleGender ? 100 : 0;
        record.Ints["money min"] = 0;
        record.Ints["money max"] = 0;
        record.Ints["bounty chance"] = 0;
        foreach (string list in KitLists) record.References[list] = [];

        record.References["race"] = [new FcsReference(subrace.RaceId, 100, 0, 0)];
        record.References["dialogue"] = talk is null ? [] : [new FcsReference(talk, 0, 0, 0)];
    }

    /// <summary>
    /// One gender's body files: the mesh, colour texture, normal map, part map and skin-tone mask (the human body mask without one); the build
    /// normal maps the game's human body's (<see cref="RaceBody.GameBody"/>), else cleared.
    /// </summary>
    static void SetBody(FcsRecord race, string gender, RaceBody body)
    {
        race.Filenames[$"{gender} mesh"] = body.Mesh;
        race.Filenames[$"body texture {gender}"] = body.Texture;
        race.Filenames[$"nm {gender}"] = body.Normals;
        race.Filenames[$"nm {gender} skinny"] = body.SkinnyNormals;
        race.Filenames[$"nm {gender} strong"] = body.StrongNormals;
        race.Filenames[$"body mask {gender}"] = body.Mask;
        race.Filenames[$"part map {gender}"] = body.PartMap;
    }

    /// <summary>
    /// The hairstyle of the subrace's body (its male one, else its female one), null for none.
    /// </summary>
    static RaceHair? HairOf(Subrace subrace) => (subrace.Male ?? subrace.Female)?.Hair;

    /// <summary>
    /// The race's only hairstyle and hair colour are its body's own (docs/kenshi-races.md "Hairstyles").
    /// </summary>
    static void SetHair(FcsRecord race, RaceHair hair)
    {
        race.References["hairs"] = [new FcsReference(hair.Id, 100, 0, 0)];
        race.References["hair colors"] = [new FcsReference(hair.ColourId, 100, 0, 0)];
    }

    /// <summary>
    /// Adds the body's hairstyle (<see cref="FillHair"/>) and the COLOR_DATA of its colour (<see cref="FillHairColour"/>).
    /// </summary>
    static void AddHair(ModDataContext c, Subrace subrace, RaceHair hair)
    {
        var body = (subrace.Male ?? subrace.Female)!;
        FillHair(c.Add(hair.Id, FcsRecordType.Attachment, subrace.Name + " hair"), body);
        FillHairColour(c.Add(hair.ColourId, FcsRecordType.ColorData, subrace.Name + " hair"), hair);
    }

    /// <summary>
    /// Fills a body's hairstyle ATTACHMENT: the hair slot with the game's hair fields (<c>Haircut06- ponydreds</c>'s), its brightness in the
    /// red channel, opaque, and no head texture, since the body has its own head.
    /// </summary>
    internal static void FillHair(FcsRecord record, RaceBody body)
    {
        record.Bools["playable"] = true;
        record.Ints["attach slot"] = 2;
        record.Ints["hair diffuse channel"] = 0;
        record.Ints["hair alpha channel"] = 3;
        record.Ints["alpha rejection"] = 30;
        record.Floats["mipmap bias"] = -2;
        record.Floats["specular"] = 0;
        record.Filenames["mesh"] = body.HairMesh;
        record.Filenames["mesh female"] = body.HairMesh;
        record.Filenames["texture map"] = body.HairTexture;
        record.Filenames["texture map female"] = body.HairTexture;
    }

    /// <summary>
    /// Fills the COLOR_DATA of a hairstyle's colour.
    /// </summary>
    internal static void FillHairColour(FcsRecord record, RaceHair hair)
    {
        record.Ints["color 1"] = hair.Colour;
        record.Ints["color 2"] = hair.Colour;
    }

    /// <summary>
    /// No heads (a race listing none draws none), hair, hair colours (a race listing hair colours gets the editor's hair sliders; the Skeleton
    /// and the Hive list none) or random faces (<c>morph num</c>: a fitted head has no face poses).
    /// </summary>
    static void DropHead(FcsRecord race)
    {
        race.References["heads male"] = [];
        race.References["heads female"] = [];
        race.References["hairs"] = [];
        race.References["hair colors"] = [];
        race.Ints["morph num"] = 0;
    }

    /// <summary>
    /// The game's record copied from: by id, else the lowest-id record of that type and name. Throws when there is neither.
    /// </summary>
    internal static GameRecord Model(GameDatabase game, FcsRecordType type, string id, string name) =>
        game.Find(id)
            ?? game.OfType(type).Where(r => r.Name == name).OrderBy(r => r.StringId, StringComparer.Ordinal).FirstOrDefault()
            ?? throw new InvalidOperationException($"The game data has no {type} '{name}' ({id}) to copy.");

    /// <summary>
    /// Copies every field and reference list of a loaded record into a new one.
    /// </summary>
    internal static void CopyFrom(GameRecord from, FcsRecord to)
    {
        foreach (var (key, value) in from.Bools) to.Bools[key] = value;
        foreach (var (key, value) in from.Floats) to.Floats[key] = value;
        foreach (var (key, value) in from.Ints) to.Ints[key] = value;
        foreach (var (key, value) in from.Vector3S) to.Vector3S[key] = value;
        foreach (var (key, value) in from.Vector4S) to.Vector4S[key] = value;
        foreach (var (key, value) in from.Strings) to.Strings[key] = value;
        foreach (var (key, value) in from.Filenames) to.Filenames[key] = value;
        foreach (string list in from.ReferenceLists) to.References[list] = [.. from.GetReferences(list).Select(Link)];
    }

    /// <summary>
    /// A loaded link as a data file's.
    /// </summary>
    static FcsReference Link(GameReference link) => new(link.TargetStringId, link.Values.Value0, link.Values.Value1, link.Values.Value2);
}
