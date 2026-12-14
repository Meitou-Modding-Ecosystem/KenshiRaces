using KenshiRaces;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Simulation;
using Meitou.Simulation.Bodies;

namespace KenshiRacesCrabfolk;

/// <summary>
/// While the Crabfolk hold weapons (<see cref="CrabfolkSettings.HoldWeapons"/>), takes back their martial arts aptitude: their martial arts
/// experience is divided by the <c>stats good</c> multiplier the game applied, so they learn it at the human rate (engine docs/modding.md
/// "Experience"). Their starting martial arts, rolled when a character is made, is left as it is.
/// </summary>
sealed class ClawTraining(CrabfolkSettings settings, IReadOnlySet<string> races) : ITickSystem, IExperienceFilter
{
    /// <summary>
    /// The game's multiplier for a stat in a RACE's <c>stats good</c> (engine <c>RaceData.StatMultipliers</c>).
    /// </summary>
    internal const float GoodRate = 1.2f;

    /// <summary>
    /// The setting as of this tick's serial step, so every gain of a tick reads the same value.
    /// </summary>
    volatile bool _weapons;

    public void Inputs(World world, IReadOnlyList<SimCommand> commands) => _weapons = settings.HoldWeapons;

    public float Gain(World world, in ExperienceGain gain)
    {
        if (!_weapons || gain.Skill != StatsEnumerated.MartialArts) return gain.Amount;
        if (!world.Characters.TryResolveNext(gain.Character, out int slot)) return gain.Amount;

        return Scaled(gain.Amount, world.Characters.Cold(slot)?.Race?.StringId, races);
    }

    /// <summary>
    /// A martial arts gain of a character of <paramref name="race"/>: without the aptitude for one of <paramref name="races"/>, as it came for
    /// any other.
    /// </summary>
    internal static float Scaled(float amount, string? race, IReadOnlySet<string> races) =>
        race is not null && races.Contains(race) ? amount / GoodRate : amount;
}
