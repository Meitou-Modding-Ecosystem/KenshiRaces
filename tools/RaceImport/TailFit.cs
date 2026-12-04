using System.Globalization;
using System.Numerics;
using Meitou.Data.Ogre;

namespace RaceImport;

/// <summary>
/// Where a baked tail (<see cref="TailBake"/>) hangs on one fitted body (docs/race-import.md "Tails"): its base on the middle of the back
/// <see cref="TailFitOptions.Lift"/> above the pelvis joint, sunk <see cref="TailFitOptions.Inset"/> under the back's surface, given as the
/// offset and turn in <c>Bip01 Pelvis</c>'s frame that a code mod's bone mesh takes (the turn brings the tail's axes, the body's, back from the
/// bone's).
/// </summary>
public static class TailFit
{
    /// <summary>
    /// The bone the tail rides.
    /// </summary>
    public const string Bone = "Bip01 Pelvis";

    /// <summary>
    /// How far either side of the middle line a vertex may lie to count for the back (game units): narrower than the gap between folded wings.
    /// </summary>
    const float Middle = 0.35f;

    /// <summary>
    /// How far above and below the base's height a vertex may lie to count for the back.
    /// </summary>
    const float Band = 0.25f;

    /// <summary>
    /// The fit of the body whose vertices are <paramref name="body"/>, fitted to <paramref name="skeleton"/>.
    /// </summary>
    public static TailPlacement Fit(Vector3[] body, KenshiSkeleton skeleton, TailFitOptions options)
    {
        var pelvis = skeleton.Position(Bone);
        float height = pelvis.Y + options.Lift;
        var back = body.Where(p => MathF.Abs(p.X) < Middle && MathF.Abs(p.Y - height) < Band).ToList();
        if (back.Count == 0) throw new InvalidDataException($"no body vertices on the middle of the back {height:0.00} units up");

        var at = new Vector3(0, height, back.Min(p => p.Z) + options.Inset);
        var fromBone = Quaternion.Conjugate(skeleton.Rotation(Bone));
        return new TailPlacement(Vector3.Transform(at - pelvis, fromBone), fromBone, at);
    }

    /// <summary>
    /// The fit of the body mesh at <paramref name="bodyMesh"/> on <paramref name="rig"/>'s skeleton in the game in <paramref name="kenshiFolder"/>;
    /// the log line, with the values to copy into the race's <c>RaceTail</c>.
    /// </summary>
    public static string Fit(string bodyMesh, string kenshiFolder, HumanRig rig, TailFitOptions options)
    {
        var mesh = OgreMeshReader.ReadFile(bodyMesh);
        var positions = mesh.SubMeshes.SelectMany(s => s.VertexData?.ReadPositions() ?? []).ToArray();
        var placement = Fit(positions, KenshiSkeleton.Load(kenshiFolder, rig), options);
        var o = placement.Offset;
        var r = placement.Rotation;
        return string.Create(CultureInfo.InvariantCulture,
            $"Tail on {Path.GetFileNameWithoutExtension(bodyMesh)} ({rig.Skeleton}): base at <{placement.Base.X:0.000}, {placement.Base.Y:0.000}, "
            + $"{placement.Base.Z:0.000}>, offset new({o.X:0.000}f, {o.Y:0.000}f, {o.Z:0.000}f), rotation new({r.X:0.00000}f, {r.Y:0.00000}f, "
            + $"{r.Z:0.00000}f, {r.W:0.00000}f)");
    }
}

/// <summary>
/// Where a tail's base sits on a body: above the pelvis joint by <paramref name="Lift"/> game units and that far under the back's surface by
/// <paramref name="Inset"/> (so the root's cap is buried in the body).
/// </summary>
public sealed record TailFitOptions(float Lift = 0.6f, float Inset = 0.2f)
{
    /// <summary>
    /// The options from <c>lift=&lt;units&gt;</c> and <c>inset=&lt;units&gt;</c>; null for anything else.
    /// </summary>
    public static TailFitOptions? Parse(IEnumerable<string> arguments)
    {
        var options = new TailFitOptions();
        foreach (string argument in arguments)
        {
            if (argument.Split('=', 2) is not [var name, var text] || !float.TryParse(text, CultureInfo.InvariantCulture, out float value)) return null;

            options = name switch
            {
                "lift" => options with { Lift = value },
                "inset" when value >= 0 => options with { Inset = value },
                _ => null,
            };
            if (options is null) return null;
        }

        return options;
    }
}

/// <summary>
/// A tail's place on a body: the offset and rotation in <see cref="TailFit.Bone"/>'s frame (a bone mesh's), and its base in the body's space.
/// </summary>
public sealed record TailPlacement(Vector3 Offset, Quaternion Rotation, Vector3 Base);
