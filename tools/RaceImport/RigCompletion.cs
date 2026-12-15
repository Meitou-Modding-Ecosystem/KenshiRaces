using System.Numerics;

namespace RaceImport;

/// <summary>
/// Fills in the Biped joints a reduced rig leaves out (docs/race-import.md "Reduced rigs"): Meshy's smaller auto-rig has no <c>Spine1</c>, no
/// clavicles, no <c>Head</c> and no head top, and weights the whole head to <c>Neck</c>. The added joints are placed from the joints the rig
/// has; the head takes the neck's weights above it, so the fit moves the head as a head.
/// </summary>
public static class RigCompletion
{
    /// <summary>
    /// The Biped joint names start with this.
    /// </summary>
    const string Prefix = "Bip001 ";

    /// <summary>
    /// The head top joint the fit reads the head's direction from (BodyFit's head child).
    /// </summary>
    const string HeadTopName = "mixamorig:HeadTop_End";

    /// <summary>
    /// How far above the neck joint the added head joint sits, as a share of the neck joint's height over <c>Spine2</c>.
    /// </summary>
    const float HeadRise = 0.4f;

    /// <summary>
    /// How far up from <c>Spine2</c> towards the neck an added clavicle starts, and how far out towards its upper arm.
    /// </summary>
    const float ClavicleRise = 0.7f, ClavicleOut = 0.3f;

    /// <summary>
    /// <paramref name="body"/> with the joints it lacks added; the body itself when it has them all or lacks the joints they are placed from.
    /// </summary>
    public static SourceBody Complete(SourceBody body)
    {
        var rig = new Rig(body);
        if (!rig.Has("Spine") || !rig.Has("Spine2") || !rig.Has("Neck")) return body;

        int added = rig.Count;
        if (!rig.Has("Spine1")) AddSpine1(rig);
        foreach (var side in new[] { "L", "R" }) if (!rig.Has(side + " Clavicle") && rig.Has(side + " UpperArm")) AddClavicle(rig, side);
        if (!rig.Has("Head")) AddHead(rig);
        return rig.Count == added ? body : rig.Build();
    }

    /// <summary>
    /// <c>Spine1</c> halfway between <c>Spine</c> and <c>Spine2</c>, which it now parents. It carries no vertices.
    /// </summary>
    static void AddSpine1(Rig rig)
    {
        var at = Vector3.Lerp(rig.Position("Spine"), rig.Position("Spine2"), 0.5f);
        int spine1 = rig.Add("Spine1", at, rig.Index("Spine"));
        rig.Reparent(rig.Index("Spine2"), spine1);
    }

    /// <summary>
    /// A clavicle at the base of the neck, a little out towards its upper arm, which it now parents. It carries no vertices.
    /// </summary>
    static void AddClavicle(Rig rig, string side)
    {
        var chest = rig.Position("Spine2");
        var root = Vector3.Lerp(chest, rig.Position("Neck"), ClavicleRise);
        var arm = rig.Position(side + " UpperArm");
        var at = root with { X = root.X + (arm.X - root.X) * ClavicleOut };
        int clavicle = rig.Add(side + " Clavicle", at, rig.Index("Spine2"));
        rig.Reparent(rig.Index(side + " UpperArm"), clavicle);
    }

    /// <summary>
    /// A head joint above the neck, on the line from <c>Spine2</c>, and a head top straight over it at the head's highest vertex (unless the rig
    /// has one), so the fit keeps the head's own lean. The head takes the neck's weight on every vertex above it, and a share growing from
    /// nothing at the neck joint to all at the head joint on those between.
    /// </summary>
    static void AddHead(Rig rig)
    {
        int neck = rig.Index("Neck");
        var neckAt = rig.Position("Neck");
        var at = neckAt + (neckAt - rig.Position("Spine2")) * HeadRise;
        int head = rig.Add("Head", at, neck);
        rig.MoveWeights(neck, head, neckAt.Y, at.Y);

        if (rig.Has(HeadTopName, prefixed: false)) return;

        float top = rig.HighestCarried(head) ?? at.Y;
        rig.Add(HeadTopName, at with { Y = MathF.Max(top, at.Y) }, head, prefixed: false);
    }

    /// <summary>
    /// A body's joints and weights being added to.
    /// </summary>
    sealed class Rig(SourceBody body)
    {
        readonly SourceBody _body = body;
        readonly List<string> _names = [.. body.JointNames];
        readonly List<int> _parents = [.. body.JointParents];
        readonly List<Vector3> _positions = [.. body.JointPositions];
        readonly (int Joint, float Weight)[][] _influences = [.. body.Influences.Select(i => i.ToArray())];

        /// <summary>
        /// The number of joints.
        /// </summary>
        public int Count => _names.Count;

        /// <summary>
        /// Whether the rig has a joint of that name (a Biped one unless <paramref name="prefixed"/> is false).
        /// </summary>
        public bool Has(string name, bool prefixed = true) => _names.Contains(prefixed ? Prefix + name : name);

        /// <summary>
        /// A Biped joint's index.
        /// </summary>
        public int Index(string name) => _names.IndexOf(Prefix + name);

        /// <summary>
        /// A Biped joint's rest position.
        /// </summary>
        public Vector3 Position(string name) => _positions[Index(name)];

        /// <summary>
        /// Adds a joint; its index.
        /// </summary>
        public int Add(string name, Vector3 at, int parent, bool prefixed = true)
        {
            _names.Add(prefixed ? Prefix + name : name);
            _parents.Add(parent);
            _positions.Add(at);
            return _names.Count - 1;
        }

        /// <summary>
        /// Gives a joint a new parent.
        /// </summary>
        public void Reparent(int joint, int parent) => _parents[joint] = parent;

        /// <summary>
        /// Moves <paramref name="from"/>'s weight onto <paramref name="to"/>: all of it on vertices at or above <paramref name="full"/>, none
        /// at or below <paramref name="none"/>, a straight blend between.
        /// </summary>
        public void MoveWeights(int from, int to, float none, float full)
        {
            for (int v = 0; v < _influences.Length; v++)
            {
                float share = Math.Clamp((_body.Positions[v].Y - none) / (full - none), 0, 1);
                if (share > 0) _influences[v] = Moved(_influences[v], from, to, share);
            }
        }

        /// <summary>
        /// The highest vertex that <paramref name="joint"/> carries most, null for none.
        /// </summary>
        public float? HighestCarried(int joint)
        {
            var carried = Enumerable.Range(0, _influences.Length)
                .Where(v => _influences[v].Length > 0 && _influences[v].MaxBy(w => w.Weight).Joint == joint)
                .ToArray();
            return carried.Length == 0 ? null : carried.Max(v => _body.Positions[v].Y);
        }

        /// <summary>
        /// The body with these joints and weights.
        /// </summary>
        public SourceBody Build() => new()
        {
            Positions = _body.Positions,
            Normals = _body.Normals,
            Uvs = _body.Uvs,
            Indices = _body.Indices,
            Influences = _influences,
            JointNames = [.. _names],
            JointParents = [.. _parents],
            JointPositions = [.. _positions],
            BaseColourImage = _body.BaseColourImage,
            MetallicRoughnessImage = _body.MetallicRoughnessImage,
            NormalImage = _body.NormalImage,
        };

        /// <summary>
        /// A vertex's influences with <paramref name="share"/> of <paramref name="from"/>'s weight given to <paramref name="to"/>.
        /// </summary>
        static (int Joint, float Weight)[] Moved((int Joint, float Weight)[] influences, int from, int to, float share)
        {
            float moved = influences.Where(i => i.Joint == from).Sum(i => i.Weight) * share;
            if (moved <= 0) return influences;

            var kept = influences.Select(i => i.Joint == from ? i with { Weight = i.Weight * (1 - share) } : i).Where(i => i.Weight > 0);
            return [.. kept, (to, moved)];
        }
    }
}
