namespace RaceImport;

/// <summary>
/// One of the game's two human rigs a body is fitted to: its skeleton, the human body bound to it (the reference clothing is modelled around) and
/// that body's part map. The bone names (<c>Bip01 ...</c>) and handles are the same in both.
/// </summary>
/// <param name="Skeleton">The skeleton file the fitted mesh links.</param>
/// <param name="Body">The human body mesh bound to it.</param>
/// <param name="Mask">The human body's part map.</param>
/// <param name="CollarV">How far below the top of the human's chest part, at the front middle, a coat's open collar reaches (game units): the
/// fitted chest stays shown in that V (<see cref="PartMap"/>).</param>
public sealed record HumanRig(string Skeleton, string Body, string Mask, float CollarV = 0)
{
    /// <summary>
    /// The male rig: every male human body links it. The Dustcoat's lapels cross about 1 unit below his chest part's top.
    /// </summary>
    public static readonly HumanRig Male = new("male_skeleton.skeleton", "human_male.mesh", "MaleMask_Default.png", CollarV: 1.0f);

    /// <summary>
    /// The female rig: shorter-shouldered, its chest higher and further forward than the male's. Her coats close at the top of her chest
    /// part (the bust), so no V.
    /// </summary>
    public static readonly HumanRig Female = new("female_skeleton.skeleton", "human_female.mesh", "FemaleMask_Default.png");

    /// <summary>
    /// The rig named <c>male</c> or <c>female</c>, null for any other name.
    /// </summary>
    public static HumanRig? Named(string name) => name switch
    {
        "male" => Male,
        "female" => Female,
        _ => null,
    };
}
