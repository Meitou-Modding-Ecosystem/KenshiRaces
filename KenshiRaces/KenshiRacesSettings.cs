using Meitou.Modding;

namespace KenshiRaces;

/// <summary>
/// The mod's settings: whether hats hide each race's head parts (<see cref="HatParts"/>), each shown only while its race pack is loaded, and the
/// hidden version of its What's new window (GutenStructure docs/whats-new.md).
/// </summary>
public sealed class KenshiRacesSettings
{
    /// <summary>
    /// The sub-group of the head part settings.
    /// </summary>
    const string HatsGroup = "Head gear";

    /// <summary>
    /// The hint of every head part setting.
    /// </summary>
    const string HatsHint = "Hats and helmets hide these parts, and any head gear may be worn. Off shows them through the hat. "
        + "A character changes when their look is next built, as when they change gear or a save loads.";

    /// <summary>
    /// The mod version whose What's new window the player closed ("" for none). Never shown in the menu.
    /// </summary>
    [Setting("What's new seen at", VisibleWhen = nameof(HideSeenVersion))]
    public string SeenVersion { get; set; } = "";

    /// <summary>
    /// Always false: hides <see cref="SeenVersion"/> from the settings page.
    /// </summary>
    public bool HideSeenVersion => false;

    /// <summary>
    /// Whether hats hide the Wolfkin's ears.
    /// </summary>
    [Setting("Hats hide Wolfkin ears", Hint = HatsHint, SubGroup = HatsGroup, VisibleWhen = nameof(WolfkinLoaded))]
    public bool HatsHideWolfkinEars { get; set; } = true;

    /// <summary>
    /// Whether hats hide the Batfolk's ears.
    /// </summary>
    [Setting("Hats hide Batfolk ears", Hint = HatsHint, SubGroup = HatsGroup, VisibleWhen = nameof(BatfolkLoaded))]
    public bool HatsHideBatfolkEars { get; set; } = true;

    /// <summary>
    /// Whether hats hide the Tieflings' horns.
    /// </summary>
    [Setting("Hats hide Tiefling horns", Hint = HatsHint, SubGroup = HatsGroup, VisibleWhen = nameof(TieflingLoaded))]
    public bool HatsHideTieflingHorns { get; set; } = true;

    /// <summary>
    /// Whether hats hide the Lagoviera's ears.
    /// </summary>
    [Setting("Hats hide Lagoviera ears", Hint = HatsHint, SubGroup = HatsGroup, VisibleWhen = nameof(LagovieraLoaded))]
    public bool HatsHideLagovieraEars { get; set; } = true;

    /// <summary>
    /// Whether the Wolfkin pack is loaded (set at startup): shows <see cref="HatsHideWolfkinEars"/>.
    /// </summary>
    public bool WolfkinLoaded { get; internal set; }

    /// <summary>
    /// Whether the Batfolk pack is loaded (set at startup): shows <see cref="HatsHideBatfolkEars"/>.
    /// </summary>
    public bool BatfolkLoaded { get; internal set; }

    /// <summary>
    /// Whether the Tiefling pack is loaded (set at startup): shows <see cref="HatsHideTieflingHorns"/>.
    /// </summary>
    public bool TieflingLoaded { get; internal set; }

    /// <summary>
    /// Whether the Lagoviera pack is loaded (set at startup): shows <see cref="HatsHideLagovieraEars"/>.
    /// </summary>
    public bool LagovieraLoaded { get; internal set; }
}
