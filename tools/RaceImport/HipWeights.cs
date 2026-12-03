namespace RaceImport;

/// <summary>
/// Ends a rigid body's thigh weights at the hip, as the human's end (<c>hips</c>, docs/race-import.md "Hips"): a Meshy rig lets the thighs carry
/// the belly up to the ribs, so a deep crouch dragged the belly down after the thighs and pinched the waist. Above the hip joints each vertex's
/// thigh weight is capped, fading to none, and what it loses goes to the pelvis.
/// </summary>
public static class HipWeights
{
    /// <summary>
    /// Below this far under the hip joints a vertex keeps its thigh weight; at this far over them it keeps none, linear between (<b>Observed</b>,
    /// the human bodies' fronts: the man's thigh weights end 0.05 over the joints, the woman's 0.55; the Shekdom's reached 3 units over them).
    /// </summary>
    public const float Below = 0.5f, Above = 0.75f;

    /// <summary>
    /// Caps the thigh weights in place over the hip joints of <paramref name="kenshi"/>, leaving <paramref name="spared"/> vertices (a tail, a
    /// wing membrane) alone; returns how many vertices changed.
    /// </summary>
    public static int Apply(System.Numerics.Vector3[] positions, Dictionary<ushort, float>[] weights, KenshiSkeleton kenshi, bool[] spared)
    {
        ushort pelvis = kenshi.Handle("Bip01 Pelvis");
        ushort[] thighs = [kenshi.Handle("Bip01 L Thigh"), kenshi.Handle("Bip01 R Thigh")];
        float hip = (kenshi.Position("Bip01 L Thigh").Y + kenshi.Position("Bip01 R Thigh").Y) / 2;
        int changed = 0;
        for (int i = 0; i < positions.Length; i++)
        {
            if (spared[i]) continue;

            float cap = Cap(positions[i].Y - hip);
            if (Move(weights[i], thighs, pelvis, cap)) changed++;
        }

        return changed;
    }

    /// <summary>
    /// The most thigh weight a vertex this far over the hip joints keeps.
    /// </summary>
    public static float Cap(float overHip) => Math.Clamp((Above - overHip) / (Above + Below), 0, 1);

    /// <summary>
    /// Cuts each thigh's weight in <paramref name="weights"/> to <paramref name="cap"/>, adding the cut to the pelvis; whether anything moved.
    /// </summary>
    static bool Move(Dictionary<ushort, float> weights, ushort[] thighs, ushort pelvis, float cap)
    {
        float cut = 0;
        foreach (ushort thigh in thighs)
        {
            if (!weights.TryGetValue(thigh, out float weight) || weight <= cap) continue;

            cut += weight - cap;
            if (cap > 0) weights[thigh] = cap;
            else weights.Remove(thigh);
        }

        if (cut == 0) return false;

        weights[pelvis] = weights.GetValueOrDefault(pelvis) + cut;
        return true;
    }
}
