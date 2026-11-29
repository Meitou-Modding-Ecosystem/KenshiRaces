using Meitou.Modding;

namespace KenshiAnimations;

/// <summary>
/// Kenshi Animations' entry (docs/animations.md): adds the animation library's records in the data phase (<see cref="AnimationRecords"/>), from
/// the clip files in its items/animations, so the shipped KenshiAnimations.mod is empty. Kenshi Races and other mods depend on it to play the
/// clips; it adds nothing at run time.
/// </summary>
public sealed class KenshiAnimationsMod : IMod, IModDataPhase
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "kenshi.animations";

    /// <summary>
    /// The mod's folder, under the game's <c>mods</c> folder (or the Workshop's).
    /// </summary>
    public const string Folder = "KenshiAnimations";

    /// <summary>
    /// The file name the records' ids end with: <c>KenshiRaces.mod</c>, the mod that first shipped them, so saves and dependents keep the ids.
    /// </summary>
    public const string IdFile = "KenshiRaces.mod";

    public void EditData(ModDataContext c) => AnimationRecords.Add(c);

    public void Initialize(ModContext c)
    {
    }
}
