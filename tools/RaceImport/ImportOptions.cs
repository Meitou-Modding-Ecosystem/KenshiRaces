namespace RaceImport;

/// <summary>
/// How a body is imported (docs/race-import.md "Run it"): the rig it is fitted to, the slimming strength (0 none, 1 full), whose human's bust
/// height the bust rises to (null: the rig's own), the neck's length as a share of the fitted one, whether the arms carry wings
/// (<see cref="WingRig"/>) and whether the model's head is replaced by the human one (<see cref="HeadGraft"/>) and whether the model's ears stay on it (<see cref="HeadEars"/>) or the human ears come off it (<see cref="HumanEars"/>)
/// and whether the hands are turned palm to thigh (<see cref="BodyFit"/>, palms) and whether the model keeps its own weights and shape
/// (<c>rigid</c>: no slimming, skin conform, tail move or human weights; for mechanical bodies whose parts must not stretch; <c>hips</c> ends its
/// thigh weights at the hip, <see cref="HipWeights"/>), whether the model's
/// own hair goes with its head (<c>nohair</c>, <see cref="HeadGraft"/>; <c>hairback</c> also clears what that hair left over its back,
/// <see cref="HairHolePatch"/>), whether the skin takes the editor's skin tone (<see cref="SkinTone"/>), how much of its muscle relief the
/// skin keeps (<see cref="RaceImport.Relief"/>, with skintone; 1 all), whether arms thinner than the human's are widened
/// (<see cref="RaceImport.ArmFill"/>, <c>armfill</c>), whether the model's own hair becomes a hairstyle of its own (<see cref="HairSplit"/>, <c>hair</c>) and the static part models merged into it (<see cref="Attachments"/>).
/// </summary>
public sealed record ImportOptions(HumanRig Rig, float Slim = 1, HumanRig? Bust = null, float Neck = 1, bool Wings = false, bool Headless = false,
    bool Ears = false, bool Palms = false, bool Rigid = false, bool NoHair = false, bool SkinTone = false,
    bool HairBack = false, float Relief = 1, bool ArmFill = false, bool Conform = false, bool PlateTone = false, bool Hair = false, bool RedTone = false,
    bool Hips = false, bool TailTrim = false, float HeadPitch = 0, bool PullTail = false, bool Bulky = false, bool Earless = false)
{
    /// <summary>
    /// The part models (.glb paths) attached, in order; each has its spec in <c>parts/&lt;stem&gt;.json</c>. Empty is the one shared empty array,
    /// so options without parts compare equal.
    /// </summary>
    public IReadOnlyList<string> Attach { get; init; } = Array.Empty<string>();

    /// <summary>
    /// The high-poly twin (.glb path) whose colour is baked onto the model (<see cref="ColourBake"/>), null for none.
    /// </summary>
    public string? Colour { get; init; }

    /// <summary>
    /// The options from the command line's optional arguments, in any order: <c>male</c> / <c>female</c>, a slimming strength,
    /// <c>bust=male|female</c>, <c>neck=&lt;share&gt;</c>, <c>headpitch=&lt;degrees&gt;</c> (the head tipped forward about the top of the neck, -45 to 45), <c>wings</c>, <c>headless</c>, <c>ears</c> (headless with the model's ears), <c>earless</c> (headless with the human head's ears taken off, <see cref="HumanEars"/>) and
    /// <c>palms</c>, <c>rigid</c>, <c>nohair</c> (headless without the model's hair), <c>hairback</c> (nohair, clearing the back), <c>skintone</c>, <c>relief=&lt;0-1&gt;</c> (implies skintone), <c>armfill</c>, <c>conform</c> (with rigid: slimming and the skin conform still run, the model's weights kept), <c>platetone</c> (the skin tone tints the bright plates), <c>redtone</c> (the skin tone tints the red skin), <c>hips</c> (with rigid: the thigh weights end at the hip), <c>tailtrim</c> (the tail's fur on the flanks dropped, <see cref="RaceImport.TailTrim"/>), <c>pulltail</c> (the model's own tail pulled onto the skin like the body, for a body given a separate wagging tail), <c>bulky</c> (inner legs and trapezii pulled onto the skin too, <see cref="SkinPull.Bulky"/>), <c>hair</c> (the model's hair split off as a hairstyle), <c>colour=&lt;high.glb&gt;</c> (the high-poly twin's colour baked on) and <c>attach=&lt;part.glb&gt;</c>
    /// (repeatable); null for anything else.
    /// </summary>
    public static ImportOptions? Parse(IEnumerable<string> arguments)
    {
        var options = new ImportOptions(HumanRig.Male);
        foreach (string argument in arguments)
        {
            var next = Apply(options, argument);
            if (next is null) return null;

            options = next;
        }

        return options;
    }

    /// <summary>
    /// <paramref name="options"/> with one argument applied; null when it is not one.
    /// </summary>
    static ImportOptions? Apply(ImportOptions options, string argument)
    {
        if (HumanRig.Named(argument) is { } rig) return options with { Rig = rig };
        if (argument == "wings") return options with { Wings = true };
        if (argument == "headless") return options with { Headless = true };
        if (argument == "palms") return options with { Palms = true };
        if (argument == "rigid") return options with { Rigid = true };
        if (argument == "conform") return options with { Conform = true };
        if (argument == "platetone") return options with { PlateTone = true };
        if (argument == "redtone") return options with { RedTone = true };
        if (argument == "hips") return options with { Hips = true };
        if (argument == "tailtrim") return options with { TailTrim = true };
        if (argument == "pulltail") return options with { PullTail = true };
        if (argument == "bulky") return options with { Bulky = true };
        if (argument == "hair") return options with { Hair = true };
        if (argument == "nohair") return options with { Headless = true, NoHair = true };
        if (argument == "hairback") return options with { Headless = true, NoHair = true, HairBack = true };
        if (argument == "armfill") return options with { ArmFill = true };
        if (argument == "skintone") return options with { SkinTone = true };
        if (argument == "ears") return options with { Headless = true, Ears = true };
        if (argument == "earless") return options with { Headless = true, Earless = true };
        if (argument.StartsWith("colour=", StringComparison.Ordinal) && argument.Length > 7) return options with { Colour = argument[7..] };
        if (argument.StartsWith("attach=", StringComparison.Ordinal) && argument.Length > 7)
            return options with { Attach = [.. options.Attach, argument[7..]] };
        if (argument.StartsWith("bust=", StringComparison.Ordinal))
            return HumanRig.Named(argument[5..]) is { } bust ? options with { Bust = bust } : null;
        if (argument.StartsWith("relief=", StringComparison.Ordinal))
            return Number(argument[7..]) is { } relief ? options with { SkinTone = true, Relief = Math.Clamp(relief, 0, 1) } : null;
        if (argument.StartsWith("headpitch=", StringComparison.Ordinal))
            return Number(argument[10..]) is { } pitch ? options with { HeadPitch = Math.Clamp(pitch, -45, 45) } : null;
        if (argument.StartsWith("neck=", StringComparison.Ordinal))
            return Number(argument[5..]) is { } neck ? options with { Neck = Math.Clamp(neck, 0.2f, 1.5f) } : null;

        return Number(argument) is { } slim ? options with { Slim = Math.Clamp(slim, 0, 1) } : null;
    }

    /// <summary>
    /// The invariant-culture number, or null.
    /// </summary>
    static float? Number(string text) =>
        float.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value)
            ? value
            : null;
}
