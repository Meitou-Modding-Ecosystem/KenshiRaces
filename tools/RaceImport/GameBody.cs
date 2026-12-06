using System.Numerics;
using Meitou.Data.Ogre;

namespace RaceImport;

/// <summary>
/// A rig's whole human body as the game ships it (docs/race-import.md "Human body"): every vertex of its one submesh with its normal, uv (below
/// 0: the head, coloured from the HEAD record's texture), bone weights and the face poses, ready to take parts and be written again.
/// </summary>
public static class GameBody
{
    /// <summary>
    /// The body of <paramref name="rig"/> in the game in <paramref name="kenshiFolder"/>. Throws when it is not one submesh with its own vertices.
    /// </summary>
    public static SkinnedMesh Load(string kenshiFolder, HumanRig rig)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(KenshiSkeleton.GameFile(kenshiFolder, rig.Body)));
        if (mesh.SubMeshes.Count != 1) throw new InvalidDataException($"{rig.Body}: {mesh.SubMeshes.Count} submeshes, not one");

        var sub = mesh.SubMeshes[0];
        var data = sub.VertexData ?? throw new InvalidDataException($"{rig.Body}: no own vertices");
        var positions = data.ReadPositions() ?? throw new InvalidDataException($"{rig.Body}: no positions");
        return new SkinnedMesh(positions, Triples(data, OgreVertexSemantic.Normal), Pairs(data, OgreVertexSemantic.TextureCoordinates), [],
            [.. sub.Indices.Indices.Select(i => (int)i)], WeightsOf(sub.BoneAssignments, positions.Length))
        {
            Poses = [.. mesh.Poses.Where(p => p.Target == 1).Select(p => new MeshPose(p.Name, [.. p.Vertices.Select(v => ((int)v.Index, v.Offset))]))],
        };
    }

    /// <summary>
    /// An element's two-component values per vertex.
    /// </summary>
    static Vector2[] Pairs(OgreVertexData data, OgreVertexSemantic semantic)
    {
        var element = data.Find(semantic) ?? throw new InvalidDataException($"the human body has no {semantic}");
        var floats = data.ReadFloats(element);
        int stride = element.Type.ComponentCount();
        return [.. Enumerable.Range(0, floats.Length / stride).Select(v => new Vector2(floats[v * stride], floats[v * stride + 1]))];
    }

    /// <summary>
    /// An element's three-component values per vertex.
    /// </summary>
    static Vector3[] Triples(OgreVertexData data, OgreVertexSemantic semantic)
    {
        var element = data.Find(semantic) ?? throw new InvalidDataException($"the human body has no {semantic}");
        var floats = data.ReadFloats(element);
        int stride = element.Type.ComponentCount();
        return [.. Enumerable.Range(0, floats.Length / stride).Select(v => new Vector3(floats[v * stride], floats[v * stride + 1], floats[v * stride + 2]))];
    }

    /// <summary>
    /// Every vertex's weights by bone handle, its assignments summed by bone (empty for a vertex with none).
    /// </summary>
    static Dictionary<ushort, float>[] WeightsOf(List<OgreBoneAssignment> assignments, int count)
    {
        var weights = Enumerable.Range(0, count).Select(_ => new Dictionary<ushort, float>()).ToArray();
        foreach (var a in assignments) weights[a.VertexIndex][a.BoneIndex] = weights[a.VertexIndex].GetValueOrDefault(a.BoneIndex) + a.Weight;
        return weights;
    }
}
