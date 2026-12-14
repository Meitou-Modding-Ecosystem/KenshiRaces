using Meitou.Modding;

namespace KenshiRacesCrabfolk;

/// <summary>
/// The Crabfolk pack's settings (docs/kenshi-races.md "Traits"): whether the Crabfolk may hold weapons and crossbows, which their traits ban.
/// </summary>
public sealed class CrabfolkSettings
{
    /// <summary>
    /// Whether the Crabfolk hold weapons and crossbows (and so train the weapon skills) as well as fighting with their claws, and learn martial arts
    /// at the human rate (<see cref="ClawTraining"/>). Applies at the next equip and the next tick, without a restart; off again, a weapon
    /// already held stays until it is taken off.
    /// </summary>
    [Setting("Crabfolk hold weapons", Hint = "Lets the Crabfolk equip weapons and crossbows. They lose their martial arts learning bonus while it is on. Takes effect at once.")]
    public bool HoldWeapons { get => _holdWeapons; set => _holdWeapons = value; }

    /// <summary>
    /// <see cref="HoldWeapons"/>' value, read by the wear rule on any thread.
    /// </summary>
    volatile bool _holdWeapons;
}
