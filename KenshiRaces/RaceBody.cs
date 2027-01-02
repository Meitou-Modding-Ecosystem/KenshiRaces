namespace KenshiRaces;

/// <summary>
/// One body fitted by the race import (Blendshi's docs/races.md): where its files sit. The files are <c>&lt;Stem&gt;.mesh</c>, <c>&lt;Stem&gt;_d.dds</c>,
/// <c>&lt;Stem&gt;_n.dds</c> (with <see cref="NormalMap"/>) and <c>&lt;Stem&gt;_parts.png</c> in the mod folder <see cref="Folder"/>'s
/// <c>items/races</c>. A male body is fitted to the game's male skeleton, a female one to its female skeleton.
/// </summary>
/// <param name="Folder">The folder of the mod holding the files, under the game's <c>mods</c> folder (or the Workshop's).</param>
/// <param name="Stem">The files' common name, e.g. <c>kenshiraces_leomamale</c>; unique across mods, since the game finds files by bare name.</param>
/// <param name="NormalMap">Whether the body has a normal map.</param>
/// <param name="HumanHead">Whether the body wears the human head (imported <c>headless</c>, Blendshi's docs/races.md "Headless"): the race then keeps the
/// Greenlander's heads, hair, face sliders and random faces.</param>
/// <param name="SkinTone">Whether the body's skin takes the character editor's skin tone with the head (imported <c>skintone</c>,
/// Blendshi's docs/races.md "Skin tone"): the race then has the body mask <c>&lt;Stem&gt;_mask.dds</c> and the tinted editor limits.</param>
public sealed record RaceBody(string Folder, string Stem, bool NormalMap, bool HumanHead = false, bool SkinTone = false)
{
    /// <summary>
    /// A record's path to one of the body's files: <c>.\mods\&lt;Folder&gt;\items\races\&lt;Stem&gt;&lt;suffix&gt;</c>, which the game resolves into
    /// the mod's own folder wherever it is installed.
    /// </summary>
    public string File(string suffix) => $@".\mods\{Folder}\items\races\{Stem}{suffix}";

    /// <summary>
    /// The mesh's path.
    /// </summary>
    public string Mesh => File(".mesh");

    /// <summary>
    /// The colour texture's path.
    /// </summary>
    public string Texture => File("_d.dds");

    /// <summary>
    /// The normal map's path, empty without one.
    /// </summary>
    public string Normals => NormalMap ? File("_n.dds") : "";

    /// <summary>
    /// The part map's path (the body parts worn items hide).
    /// </summary>
    public string PartMap => File("_parts.png");

    /// <summary>
    /// Whether the body has parts on the head that a worn hat hides (docs/kenshi-races.md "Head parts under hats"): ears or horns painted in the
    /// part map's colour <see cref="HatParts.Bit"/>, with a copy of the map without it (<see cref="BarePartMap"/>) for a race whose setting
    /// shows them under hats.
    /// </summary>
    internal bool HeadParts { get; init; }

    /// <summary>
    /// The path of the part map without the head parts hats hide (<see cref="HeadParts"/>).
    /// </summary>
    internal string BarePartMap => File("_parts_bare.png");

    /// <summary>
    /// The skin-tone body mask's path (white where the skin takes the editor's skin tone), empty without <see cref="SkinTone"/>.
    /// </summary>
    public string Mask => SkinTone || PlateTone || RedTone || GameBody ? File("_mask.dds") : "";

    /// <summary>
    /// Whether the body is the game's own human body with parts merged into it (imported with <c>human</c>, Blendshi's docs/races.md "Human body"):
    /// it keeps the human's uv layout, face poses and weights, so the subrace keeps its model's editor limits (every body slider), and it has
    /// the human's skinny and strong normal maps (<see cref="SkinnyNormals"/>, <see cref="StrongNormals"/>) and skin-tone mask.
    /// </summary>
    internal bool GameBody { get; init; }

    /// <summary>
    /// The normal map of a lean build's path, empty without <see cref="GameBody"/>.
    /// </summary>
    internal string SkinnyNormals => GameBody ? File("_n_skinny.dds") : "";

    /// <summary>
    /// The normal map of a strong build's path, empty without <see cref="GameBody"/>.
    /// </summary>
    internal string StrongNormals => GameBody ? File("_n_strong.dds") : "";

    /// <summary>
    /// The choices of parts the editor offers for this body (docs/kenshi-races.md "Options", <see cref="RaceOptions"/>), e.g. which horns; empty
    /// for none.
    /// </summary>
    internal IReadOnlyList<RaceOption> Options { get; init; } = [];

    /// <summary>
    /// The parts whose colour the editor sets (docs/kenshi-races.md "Colours", <see cref="RaceColours"/>), e.g. a bunny's ear fur; empty for none.
    /// </summary>
    internal IReadOnlyList<RaceColour> Colours { get; init; } = [];

    /// <summary>
    /// Whether the editor's skin tone tints the body's bright plates (imported <c>platetone</c>, Blendshi's docs/races.md "Plate tone"): the mask covers
    /// them and the subrace gets <see cref="RaceRecords.PlateEditorLimits"/>.
    /// </summary>
    internal bool PlateTone { get; init; }

    /// <summary>
    /// Whether the editor's skin tone tints the body's red skin (imported <c>redtone</c>, Blendshi's docs/races.md "Red tone"): the mask covers it and
    /// the subrace gets <see cref="RaceRecords.RedEditorLimits"/>, reds down to black.
    /// </summary>
    internal bool RedTone { get; init; }

    /// <summary>
    /// The body's own hair as a hairstyle (imported <c>hair</c>, Blendshi's docs/races.md "Hair"), null for none: the race lists it as its only
    /// hairstyle, so the editor's hair sliders tint it, and its colour is the race's hair colour.
    /// </summary>
    internal RaceHair? Hair { get; init; }

    /// <summary>
    /// Whether the editor's Breast size slider is offered for this female body (<see cref="RaceRecords.BustEditorLimits"/>): its bust rides the
    /// female rig's Boob bones cleanly (docs/kenshi-races.md "Character editor").
    /// </summary>
    internal bool BustSlider { get; init; }

    /// <summary>
    /// The character editor limits the subrace uses in place of the ones its body's kind picks (docs/kenshi-races.md "Character editor"), null for
    /// those, e.g. <see cref="RaceRecords.TieflingEditorLimits"/>.
    /// </summary>
    internal string? EditorLimits { get; init; }

    /// <summary>
    /// The tail hung on the body's pelvis and wagged (docs/kenshi-races.md "Tails", <see cref="RaceTails"/>), null for none (a tail modelled into
    /// the body rides the pelvis without wagging).
    /// </summary>
    public RaceTail? Tail { get; init; }

    /// <summary>
    /// The hairstyle's mesh path.
    /// </summary>
    internal string HairMesh => File("_hair.mesh");

    /// <summary>
    /// The hairstyle's texture path (brightness in every colour channel, opaque).
    /// </summary>
    internal string HairTexture => File("_hair.dds");
}

/// <summary>
/// A part of a body whose colour the editor sets (docs/kenshi-races.md "Colours"): a colour row on the character editor's HAIR tab, laid over a
/// disk of the body texture (the part's tile, Blendshi's docs/races.md "Human body") as a tint that keeps each texel's brightness and takes the colour's
/// hue and saturation.
/// </summary>
/// <param name="Key">The look record's key for the colour.</param>
/// <param name="Caption">The editor row's caption.</param>
/// <param name="Centre">The disk's centre on the body texture, 0..1 across and down.</param>
/// <param name="Radius">The disk's radius in texture coordinates (0..1 across).</param>
/// <param name="Default">The row's hue, saturation and brightness (each 0..1) until the player sets it; a look without a colour is left untinted.</param>
internal sealed record RaceColour(string Key, string Caption, System.Numerics.Vector2 Centre, float Radius, System.Numerics.Vector3 Default);

/// <summary>
/// A choice of parts on a body (docs/kenshi-races.md "Options"): imported as the parts of one option (Blendshi's docs/races.md "Options"), each
/// folded away by its pose <c>&lt;Key&gt;_&lt;n&gt;_off</c> (n from 1, in attach order), and offered in the character editor's FACE tab as a list.
/// </summary>
/// <param name="Key">The option's name, as the import's (e.g. <c>horns</c>); also the look record's key for the choice.</param>
/// <param name="Caption">The editor row's caption.</param>
/// <param name="Choices">The choices' names: first none of the parts, then each part in attach order.</param>
/// <param name="Default">The choice a look without one shows.</param>
internal sealed record RaceOption(string Key, string Caption, IReadOnlyList<string> Choices, int Default = 1)
{
    /// <summary>
    /// The pose that folds away part <paramref name="choice"/> (from 1).
    /// </summary>
    public string OffPose(int choice) => $"{Key}_{choice}_off";

    /// <summary>
    /// The pose weights that show <paramref name="choice"/> (0: none): every other part's pose at 1, its own at 0.
    /// </summary>
    public IEnumerable<KeyValuePair<string, float>> Weights(int choice) =>
        Enumerable.Range(1, Choices.Count - 1).Select(part => KeyValuePair.Create(OffPose(part), part == choice ? 0f : 1f));
}

/// <summary>
/// A body's own hairstyle (<see cref="RaceBody.Hair"/>): its ATTACHMENT's id, and the COLOR_DATA's id and colour (<c>0xRRGGBB</c>, the tint the
/// race import logs) that give its look as modelled.
/// </summary>
internal sealed record RaceHair(string Id, string ColourId, int Colour);

/// <summary>
/// A tail baked by the race import's <c>tail</c> command (Blendshi's docs/races.md "Tails") and placed on one body by its <c>tailfit</c>: the poses
/// <c>&lt;Stem&gt;_0.mesh</c> to <c>&lt;Stem&gt;_&lt;Steps - 1&gt;.mesh</c>, from bent fully to one side to fully to the other, coloured by
/// <c>&lt;Stem&gt;_d.dds</c>, found by bare name in the pack's <c>items/races</c>; hung on <c>Bip01 Pelvis</c> at <paramref name="Offset"/> turned
/// by <paramref name="Rotation"/>, both in the bone's frame (the values <c>tailfit</c> logs).
/// </summary>
/// <param name="Stem">The poses' common name, e.g. <c>kenshiraces_cheropontail</c>; unique across mods.</param>
/// <param name="Steps">How many poses were baked (the import's <c>steps</c>).</param>
/// <param name="Offset">The tail's base from the pelvis joint, in the bone's frame and game units.</param>
/// <param name="Rotation">The turn from the bone's frame to the body's axes, in which the poses are modelled.</param>
public sealed record RaceTail(string Stem, int Steps, System.Numerics.Vector3 Offset, System.Numerics.Quaternion Rotation)
{
    /// <summary>
    /// The bone the tail hangs on.
    /// </summary>
    public const string Bone = "Bip01 Pelvis";

    /// <summary>
    /// The bone mesh name of pose <paramref name="step"/>: its mesh, then the colour texture after the debris renderer's texture mark (engine
    /// <c>DebrisPiece.TextureMark</c>), since no record gives the loose mesh a material.
    /// </summary>
    public string Mesh(int step) => $"{Stem}_{step}.mesh?{Stem}_d.dds";
}

/// <summary>
/// A CHARACTER of a subrace: what the console's <c>spawn</c> and squads use.
/// </summary>
/// <param name="Name">The name, one lowercase word (e.g. <c>leomamale</c>) so <c>spawn</c> takes it without quotes.</param>
/// <param name="Id">The CHARACTER record's string id.</param>
/// <param name="Female">Whether the character is female (it then wears the subrace's female body).</param>
public sealed record RaceCharacter(string Name, string Id, bool Female);

/// <summary>
/// A subrace: one RACE record (the editor's subrace) with a fitted body per gender it has, and the CHARACTERs that spawn as it. With both bodies
/// the editor's gender arrow switches between them; with one the race is single gender.
/// </summary>
/// <param name="Name">The RACE's name, one lowercase word (e.g. <c>leoma</c>).</param>
/// <param name="RaceId">The RACE record's string id, e.g. <c>10-KenshiRaces.mod</c>.</param>
/// <param name="Male">The male body, null for none.</param>
/// <param name="Female">The female body, null for none.</param>
/// <param name="Characters">The subrace's CHARACTERs.</param>
/// <param name="Traits">What sets it apart from a Greenlander (aptitudes, health, gear limits); null for none.</param>
public sealed record Subrace(string Name, string RaceId, RaceBody? Male, RaceBody? Female, IReadOnlyList<RaceCharacter> Characters,
    RaceTraits? Traits = null)
{
    /// <summary>
    /// Whether the race has one gender: the editor shows "-" for gender and every character wears the one body.
    /// </summary>
    public bool SingleGender => Male is null || Female is null;

    /// <summary>
    /// Whether the subrace's bodies wear the human head (<see cref="RaceBody.HumanHead"/>).
    /// </summary>
    public bool HumanHead => (Male ?? Female)?.HumanHead == true;

    /// <summary>
    /// The body a gender wears: its own, else the other's.
    /// </summary>
    public RaceBody Body(bool female) =>
        (female ? Female ?? Male : Male ?? Female) ?? throw new InvalidOperationException($"Subrace {Name} has no body.");
}

/// <summary>
/// A race as the character editor lists it (a RACE_GROUP): its name and its subraces. Other mods add subraces to it with
/// <see cref="RaceRecords.JoinGroup"/>.
/// </summary>
/// <param name="Name">The name the editor shows, e.g. <c>Leoma</c>.</param>
/// <param name="Id">The RACE_GROUP record's string id.</param>
/// <param name="Subraces">The subraces, in the editor's order.</param>
/// <param name="Existing">Whether the group is the game's own (e.g. the Skeleton): its subraces join it instead of a new RACE_GROUP.</param>
public sealed record RaceGroup(string Name, string Id, IReadOnlyList<Subrace> Subraces, bool Existing = false);
