using System.Numerics;
using Meitou.Data.Characters;
using Meitou.Data.Ogre;

namespace KenshiRaces.Tests;

/// <summary>
/// Every body's fitted files are committed where its records point (its pack's items/races, which Play and the release copy), and each mesh is skinned to
/// the game's skeleton of its gender (a single-gender subrace's one body: the male) with at most the four bones a vertex blends. A body two
/// subraces wear (the bunny people's) is tested once.
/// </summary>
public sealed class BodyFileTests
{
    public static TheoryData<string> Stems => [.. Bodies().Select(b => b.Body.Stem)];

    [Theory]
    [MemberData(nameof(Stems))]
    public void The_body_files_are_committed(string stem)
    {
        var body = Bodies().Single(b => b.Body.Stem == stem).Body;

        Assert.True(File.Exists(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        Assert.True(File.Exists(Path.Combine(BodyFolder(stem), stem + "_d.dds")));
        Assert.True(File.Exists(Path.Combine(BodyFolder(stem), stem + "_parts.png")));
        Assert.Equal(body.NormalMap, File.Exists(Path.Combine(BodyFolder(stem), stem + "_n.dds")));
        Assert.Equal(body.Mask.Length > 0, File.Exists(Path.Combine(BodyFolder(stem), stem + "_mask.dds")));
        Assert.Equal(body.Hair is not null, File.Exists(Path.Combine(BodyFolder(stem), stem + "_hair.mesh")));
        Assert.Equal(body.Hair is not null, File.Exists(Path.Combine(BodyFolder(stem), stem + "_hair.dds")));
    }

    [Theory]
    [MemberData(nameof(Stems))]
    public void The_mesh_is_skinned_to_the_skeleton_of_its_gender(string stem)
    {
        bool female = Bodies().Single(b => b.Body.Stem == stem).Female;
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var sub = Assert.Single(mesh.SubMeshes);

        Assert.Equal(female ? "female_skeleton.skeleton" : "male_skeleton.skeleton", mesh.SkeletonName);
        Assert.Equal(sub.VertexData!.VertexCount, (uint)sub.BoneAssignments.Select(a => a.VertexIndex).Distinct().Count());
        Assert.True(sub.BoneAssignments.GroupBy(a => a.VertexIndex).All(g => g.Count() <= 4));
    }

    [Fact]
    public void The_chibots_braids_are_a_hairstyle_skinned_to_her_skeleton()
    {
        string stem = Races.Chibot.Male!.Stem;
        var hair = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + "_hair.mesh")));
        var sub = Assert.Single(hair.SubMeshes);

        Assert.Equal("male_skeleton.skeleton", hair.SkeletonName);
        Assert.InRange(sub.Indices.Indices.Length / 3, 300, 600);
        Assert.Equal(sub.VertexData!.VertexCount, (uint)sub.BoneAssignments.Select(a => a.VertexIndex).Distinct().Count());
    }

    /// <summary>
    /// Bodies imported <c>rigid</c> that keep a model rig carrying the chest on <c>Spine1</c> and the neck on the head (docs/race-import.md
    /// "Rigid"), so the editor's Chest and Neck sliders barely move them.
    /// </summary>
    static readonly string[] RigidChests = [
        "kenshiraces_katlon", "kenshiraces_chibot", "kenshiraces_catlady", "kenshiraces_shekdommale", "kenshiraces_shekdomfemale",
    ];

    public static TheoryData<string> SliderStems => [.. Bodies().Select(b => b.Body.Stem).Except(RigidChests)];

    [Theory]
    [MemberData(nameof(SliderStems))]
    public void The_chest_and_neck_ride_the_bones_the_editor_sliders_scale(string stem)
    {
        bool female = Bodies().Single(b => b.Body.Stem == stem).Female;
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var weights = Assert.Single(mesh.SubMeshes).BoneAssignments.GroupBy(a => a.BoneIndex).ToDictionary(g => g.Key, g => g.Sum(a => a.Weight));

        // Handles of both rigs: Bip01 Spine2 14 and Neck 20; the female rig's L Boob 28 and R Boob 29 (docs/race-import.md "Human weights").
        Assert.True(weights.GetValueOrDefault((ushort)14) > 50, "Spine2 carries the chest");
        Assert.True(weights.GetValueOrDefault((ushort)20) > 5, "Neck carries the neck");
        if (female) Assert.True(weights.GetValueOrDefault((ushort)28) + weights.GetValueOrDefault((ushort)29) > 20, "the Boob bones carry the bust");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_editor_limits_hold_only_bone_sliders_that_leave_the_torso_shape(bool female)
    {
        var limits = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor.xml"), female, 0.2f);

        Assert.NotNull(limits);
        Assert.All(limits.Ranges, r => Assert.Null(r.Target));
        Assert.Contains(limits.Ranges, r => r.Name == "Height" && r.Category == AppearanceCategory.Body);
        string[] torso = ["Chest", "Stomach", "Waist", "Hips", "Legs bulk", "Legs shape", "Breast size", "Breast height", "Breast spacing"];
        Assert.DoesNotContain(limits.Ranges, r => torso.Contains(r.Name));
    }

    /// <summary>
    /// Bodies wearing the grafted human head; the game's own bodies (<see cref="RaceBody.GameBody"/>) keep its face poses as shipped.
    /// </summary>
    public static TheoryData<string> HeadedStems => [.. Bodies().Where(b => b.Body.HumanHead && !b.Body.GameBody).Select(b => b.Body.Stem)];

    [Theory]
    [MemberData(nameof(HeadedStems))]
    public void A_body_wearing_the_human_head_carries_its_face_poses_on_head_textured_vertices(string stem)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var data = Assert.Single(mesh.SubMeshes).VertexData!;
        var uv = data.ReadFloats(data.Find(OgreVertexSemantic.TextureCoordinates)!);

        Assert.Contains(mesh.Poses, p => p.Name == "big_eyes");
        Assert.All(mesh.Poses, p => Assert.Equal(1, p.Target));
        Assert.All(mesh.Poses.SelectMany(p => p.Vertices), v => Assert.True(uv[v.Index * 2 + 1] < 0, "a face pose moves only the head"));
    }

    public static TheoryData<string> OptionStems => [.. Bodies().Where(b => b.Body.Options.Count > 0).Select(b => b.Body.Stem)];

    [Theory]
    [MemberData(nameof(OptionStems))]
    public void Each_part_of_an_option_folds_away_by_its_own_pose_moving_only_vertices_off_the_body(string stem)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var data = Assert.Single(mesh.SubMeshes).VertexData!;
        var uv = data.ReadFloats(data.Find(OgreVertexSemantic.TextureCoordinates)!);

        foreach (var option in Bodies().Single(b => b.Body.Stem == stem).Body.Options)
        {
            var folds = Enumerable.Range(1, option.Choices.Count - 1)
                .Select(choice => Assert.Single(mesh.Poses, p => p.Name == option.OffPose(choice)))
                .ToArray();
            Assert.All(folds, p => Assert.NotEmpty(p.Vertices));
            Assert.All(folds.SelectMany(p => p.Vertices), v => Assert.True(uv[v.Index * 2] >= 0.799f, "a fold moves only a part's vertices"));
            Assert.Equal(folds.Sum(p => p.Vertices.Count), folds.SelectMany(p => p.Vertices).Select(v => v.Index).Distinct().Count());
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_face_editor_limits_add_the_human_face_poses_the_chest_and_for_women_the_bust(bool female)
    {
        var limits = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor_faces.xml"), female, 0.2f);

        Assert.NotNull(limits);
        Assert.Contains(limits.Ranges, r => r.Target == "big_eyes" && r.Category == AppearanceCategory.Face);
        Assert.Contains(limits.Ranges, r => r.Name == "Chest" && r.Category == AppearanceCategory.Body);
        Assert.Equal(female, limits.Ranges.Any(r => r.Name == "Breast size"));
        string[] torso = ["Stomach", "Waist", "Hips", "Legs bulk", "Legs shape"];
        Assert.DoesNotContain(limits.Ranges, r => torso.Contains(r.Name));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_bust_editor_limits_add_breast_size_for_women_only(bool female)
    {
        var plain = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor.xml"), female, 0.2f);
        var limits = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor_bust.xml"), female, 0.2f);

        Assert.NotNull(plain);
        Assert.NotNull(limits);
        string[] expected = female ? [.. plain.Ranges.Select(r => r.Name), "Breast size"] : [.. plain.Ranges.Select(r => r.Name)];
        Assert.Equal(expected.Order(), limits.Ranges.Select(r => r.Name).Order());
    }

    [Theory]
    [InlineData("kenshiraces_cheroponmale")]
    [InlineData("kenshiraces_cheroponfemale")]
    public void A_ruff_above_the_humans_chest_part_is_not_hidden_by_coats(string stem)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var data = Assert.Single(mesh.SubMeshes).VertexData!;
        var positions = data.ReadPositions()!;
        var uvs = data.ReadFloats(data.Find(OgreVertexSemantic.TextureCoordinates)!);
        var map = StructureImport.Rgba.Decode(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + "_parts.png")));

        // The human's chest part (red) ends 15.65 up at the front middle (docs/race-import.md "Part map"); the throat above it stays shown.
        var throat = Enumerable.Range(0, positions.Length).Where(v => MathF.Abs(positions[v].X) < 0.6f && positions[v].Z > 0 && positions[v].Y > 15.8f);
        Assert.All(throat, v => Assert.Equal(0, map.Pixels[Texel(map, uvs[2 * v], uvs[2 * v + 1]) + 3]));
    }

    [Fact]
    public void The_cheropon_mans_upper_chest_in_a_coats_open_collar_is_not_hidden()
    {
        const string stem = "kenshiraces_cheroponmale";
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var data = Assert.Single(mesh.SubMeshes).VertexData!;
        var positions = data.ReadPositions()!;
        var uvs = data.ReadFloats(data.Find(OgreVertexSemantic.TextureCoordinates)!);
        var map = StructureImport.Rgba.Decode(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + "_parts.png")));

        // The Dustcoat's lapels cross about 1 below the human's chest part top (15.65): the front middle above 14.9 shows in the V.
        var v = Enumerable.Range(0, positions.Length).Where(v => MathF.Abs(positions[v].X) < 0.1f && positions[v].Z > 0 && positions[v].Y > 14.9f).ToList();
        Assert.NotEmpty(v);
        Assert.All(v, i => Assert.Equal(0, map.Pixels[Texel(map, uvs[2 * i], uvs[2 * i + 1]) + 3]));
    }

    [Theory]
    [InlineData("kenshiraces_crevanfemale", true)]
    [InlineData("kenshiraces_crevanmale", false)]
    [InlineData("kenshiraces_midnightcrevanfemale", true)]
    [InlineData("kenshiraces_midnightcrevanmale", false)]
    [InlineData("kenshiraces_valkyricrevanfemale", true)]
    [InlineData("kenshiraces_valkyricrevanmale", false)]
    [InlineData("kenshiraces_beepbot", false)]
    [InlineData("kenshiraces_bunnyfemale", true)]
    [InlineData("kenshiraces_bunnymale", false)]
    [InlineData("kenshiraces_catlady", false)]
    [InlineData("kenshiraces_cheroponfemale", true)]
    [InlineData("kenshiraces_cheroponmale", false)]
    [InlineData("kenshiraces_chibot", false)]
    [InlineData("kenshiraces_crabman", false)]
    [InlineData("kenshiraces_crabqueen", false)]
    [InlineData("kenshiraces_ghostcrab", false)]
    [InlineData("kenshiraces_spidercrab", false)]
    [InlineData("kenshiraces_inkol", false)]
    [InlineData("kenshiraces_katlon", false)]
    [InlineData("kenshiraces_leomafemale", true)]
    [InlineData("kenshiraces_leomamale", false)]
    [InlineData("kenshiraces_leviathanfemale", true)]
    [InlineData("kenshiraces_leviathanmale", false)]
    [InlineData("kenshiraces_moonfangfemale", true)]
    [InlineData("kenshiraces_moonfangmale", false)]
    [InlineData("kenshiraces_owlkindfemale", true)]
    [InlineData("kenshiraces_owlkindmale", false)]
    [InlineData("kenshiraces_scavmen", false)]
    [InlineData("kenshiraces_shekdomfemale", true)]
    [InlineData("kenshiraces_shekdommale", false)]
    [InlineData("kenshiraces_tieflingfemale", true)]
    [InlineData("kenshiraces_tieflingmale", false)]
    [InlineData("kenshiraces_duskvulpanfemale", true)]
    [InlineData("kenshiraces_duskvulpanmale", false)]
    [InlineData("kenshiraces_vulpanfemale", true)]
    [InlineData("kenshiraces_vulpanmale", false)]
    [InlineData("kenshiraces_wolfkinfemale", true)]
    [InlineData("kenshiraces_wolfkinmale", false)]
    public void The_upper_arm_below_the_humans_band_is_not_hidden(string stem, bool female)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var maps = Directory.GetFiles(BodyFolder(stem), stem + "_parts*.png");
        Assert.NotEmpty(maps);
        foreach (var file in maps) Upper_arm_below_the_band_is_shown(mesh, StructureImport.Rgba.Decode(File.ReadAllBytes(file)), female);
    }

    /// <summary>
    /// Checks one part map of the body (its own or its bare one): no upper-arm vertex below the human's band is hidden.
    /// </summary>
    static void Upper_arm_below_the_band_is_shown(OgreMesh mesh, StructureImport.Rgba map, bool female)
    {
        var sub = Assert.Single(mesh.SubMeshes);
        var data = sub.VertexData!;
        var positions = data.ReadPositions()!;
        var uvs = data.ReadFloats(data.Find(OgreVertexSemantic.TextureCoordinates)!);

        // The upper arms' bones (handles 16 and 24 on the female skeleton, 16 and 26 on the male). The human's upper-arm band (white) ends
        // 14.25 up at its lowest; below it a short sleeve's hem (the Impaler's Armored Cuirass) leaves the arm bare (Blendshi docs/races.md
        // "Part map").
        ushort[] arms = female ? [16, 24] : [16, 26];
        var heaviest = sub.BoneAssignments.GroupBy(a => a.VertexIndex).ToDictionary(g => g.Key, g => g.MaxBy(a => a.Weight)!.BoneIndex);
        int TexelOf(int v) => Texel(map, uvs[2 * v], uvs[2 * v + 1]);
        var shared = Enumerable.Range(0, positions.Length).Where(v => positions[v].Y >= 14.1f).Select(TexelOf).ToHashSet();
        var low = Enumerable.Range(0, positions.Length)
            .Where(v => arms.Contains(heaviest[(uint)v]) && positions[v].Y < 14.1f)
            .Where(v => !shared.Contains(TexelOf(v))) // a texel a vertex higher up shares (2 of the man's 173) keeps its part
            .ToList();
        Assert.NotEmpty(low);
        Assert.All(low, v => Assert.Equal(0, map.Pixels[TexelOf(v) + 3]));
    }

    [Fact]
    public void The_cheropon_womans_own_tail_lies_on_her_seat_and_leaves_no_hole()
    {
        const string stem = "kenshiraces_cheroponfemale";
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var sub = Assert.Single(mesh.SubMeshes);
        var positions = sub.VertexData!.ReadPositions()!;
        var bones = sub.BoneAssignments.Where(a => a.Weight > 0.01f).GroupBy(a => a.VertexIndex).ToDictionary(g => g.Key, g => g.Select(a => a.BoneIndex).ToList());
        var indices = sub.Indices.Indices;

        // Imported pulltail (docs/race-import.md "Tail trim"): her tail rides the pelvis alone (handle 1); its tufts stood 1.8 to 2 behind her
        // seat and now lie within 1.7. The wings' lower ends, which also ride it, hang more than 3 behind.
        var tufts = indices.Where(v => bones[v] is [1] && positions[v].Z > -3).Select(v => positions[v].Z).ToList();
        Assert.NotEmpty(tufts);
        Assert.All(tufts, z => Assert.True(z > -1.7f, $"a tail vertex {-z:0.00} behind"));

        // Nothing dropped: every edge (vertices welded by position) is shared by two triangles.
        var weld = new Dictionary<Vector3, int>();
        int[] welded = [.. positions.Select(p => weld.TryGetValue(p, out int w) ? w : weld[p] = weld.Count)];
        var edges = new Dictionary<(int, int), int>();
        for (int t = 0; t < indices.Length; t += 3)
            for (int k = 0; k < 3; k++)
            {
                int a = welded[indices[t + k]], b = welded[indices[t + (k + 1) % 3]];
                var edge = (Math.Min(a, b), Math.Max(a, b));
                edges[edge] = edges.GetValueOrDefault(edge) + 1;
            }

        Assert.DoesNotContain(edges.Values, n => n == 1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_plate_editor_limits_add_a_skin_tone_from_white_by_default_darkening_to_the_skeletons_grey(bool female)
    {
        var plain = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor.xml"), female, 0.2f);
        var limits = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor_plates.xml"), female, 0.2f);

        Assert.NotNull(plain);
        Assert.NotNull(limits);
        Assert.Equal(plain.Ranges.Select(r => r.Name), limits.Ranges.Select(r => r.Name));
        var tone = Assert.Single(limits.Colours, c => c.Name == "Skin Tone");
        Assert.Equal(0, tone.Mid);
        Assert.Equal(Vector3.One, tone.Colours[0]);
        var brightness = tone.Colours.Select(c => c.X + c.Y + c.Z).ToList();
        Assert.Equal(brightness.OrderDescending(), brightness);
        Assert.InRange(brightness[^1], 0.9f, 1.2f);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_red_editor_limits_add_a_skin_tone_from_the_skins_own_red_by_default_through_darker_reds_to_black(bool female)
    {
        var plain = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor.xml"), female, 0.2f);
        var limits = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor_reds.xml"), female, 0.2f);

        Assert.NotNull(plain);
        Assert.NotNull(limits);
        Assert.Equal(plain.Ranges.Select(r => r.Name), limits.Ranges.Select(r => r.Name));
        var tone = Assert.Single(limits.Colours, c => c.Name == "Skin Tone");
        Assert.Equal(Vector3.One, tone.Colours[tone.Mid / 10]);
        var darker = tone.Colours.Skip(tone.Mid / 10).Select(c => c.X + c.Y + c.Z).ToList();
        Assert.Equal(darker.OrderDescending(), darker);
        Assert.All(tone.Colours.Skip(tone.Mid / 10 + 1), c => Assert.True(c.X >= c.Y && c.X >= c.Z));
        Assert.InRange(darker[^1], 0, 0.35f);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_tiefling_editor_limits_run_the_skin_tone_from_red_through_purple_and_blue_to_near_black(bool female)
    {
        var limits = AppearanceLimits.Read(Path.Combine(Folder(), "kenshiraces_editor_tiefling.xml"), female, 0.2f);

        Assert.NotNull(limits);
        Assert.Contains(limits.Ranges, r => r.Name == "Stomach");
        Assert.Equal(female, limits.Ranges.Any(r => r.Name == "Breast size"));
        var tone = Assert.Single(limits.Colours, c => c.Name == "Skin Tone");
        var bareSkin = new Vector3(204, 143, 112) / 255f;
        var skin = tone.Colours.Select(c => c * bareSkin).ToList();
        Assert.True(skin[0].X > 2 * skin[0].Y && skin[0].X > 2 * skin[0].Z, "starts red");
        var middle = skin[tone.Mid / 10];
        Assert.True(middle.X > 1.5f * middle.Y && middle.Z > 1.5f * middle.Y, "purple in the middle");
        Assert.True(skin[^3].Z > 1.5f * skin[^3].X && skin[^3].Z > skin[^3].Y, "blue near the end");
        Assert.InRange(skin[^1].X + skin[^1].Y + skin[^1].Z, 0, 0.3f);
    }

    /// <summary>
    /// The Shekdom keep the model's own build (<c>rigid</c> without <c>conform</c>, docs/kenshi-races.md "Bodies"): pulled under the human skin
    /// their belly was about 2 units deep front to back, which read as a pinched waist in a deep crouch (<c>kr_mounted_crossbow</c>) and left the
    /// head on a thin neck.
    /// </summary>
    [Theory]
    [InlineData("kenshiraces_shekdommale")]
    [InlineData("kenshiraces_shekdomfemale")]
    public void The_shekdom_keep_their_belly(string stem)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var positions = Assert.Single(mesh.SubMeshes).VertexData!.ReadPositions()!;

        // The belly between the shorts and the ribs, away from the arms.
        var belly = positions.Where(p => p.Y is >= 12 and <= 13 && MathF.Abs(p.X) < 1.2f).Select(p => p.Z).ToArray();

        Assert.True(belly.Max() - belly.Min() > 2.3f, $"belly {belly.Max() - belly.Min():0.00} deep");
    }

    /// <summary>
    /// How far over the hip joints the fitter's <c>hips</c> lets thigh weights reach (Blendshi's fitter, HipWeights.Above).
    /// </summary>
    const float HipsAbove = 0.75f;

    /// <summary>
    /// Imported with <c>hips</c>, the Shekdom's thighs carry nothing over the hip (docs/race-import.md "Hips"): their Meshy rig let the thighs carry
    /// the belly up to the ribs, so the crouch of <c>kr_mounted_crossbow</c> dragged it down and pinched the waist.
    /// </summary>
    [Theory]
    [InlineData("kenshiraces_shekdommale")]
    [InlineData("kenshiraces_shekdomfemale")]
    public void The_shekdoms_thighs_end_at_the_hip(string stem)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var sub = Assert.Single(mesh.SubMeshes);
        var positions = sub.VertexData!.ReadPositions()!;

        // Both rigs: Bip01 L Thigh 2, R Thigh 7, their joints at height 9.93 to 9.96.
        var over = sub.BoneAssignments.Where(a => a.BoneIndex is 2 or 7 && a.Weight > 0.01f && positions[a.VertexIndex].Y > 9.96f + HipsAbove);

        Assert.Empty(over);
    }

    /// <summary>
    /// The tieflings' ram horns (docs/race-import.md "Attachments", placed as the reference model) root in the top sides of the skull and curl out
    /// and away: higher than the head's top, reaching half a unit past its sides, and nowhere down by the eyes (they hung to the cheeks before).
    /// </summary>
    [Theory]
    [InlineData("kenshiraces_tieflingmale")]
    [InlineData("kenshiraces_tieflingfemale")]
    public void The_tieflings_ram_horns_curl_out_from_the_top_of_the_skull(string stem)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var positions = Assert.Single(mesh.SubMeshes).VertexData!.ReadPositions()!;
        var horns = mesh.Poses.Single(p => p.Name == "horns_1_off").Vertices.Select(v => positions[v.Index]).ToArray();
        var body = positions[..(int)mesh.Poses.Where(p => p.Name.StartsWith("horns_")).Min(p => p.Vertices.Min(v => v.Index))];
        float top = body.Max(p => p.Y);
        float side = body.Where(p => p.Y > top - 1.5f).Max(p => MathF.Abs(p.X));

        Assert.True(horns.Max(p => p.Y) > top, $"horns top {horns.Max(p => p.Y)} under the head's {top}");
        Assert.True(horns.Max(p => MathF.Abs(p.X)) > side + 0.5f, $"horns reach {horns.Max(p => MathF.Abs(p.X))}, the head {side}");
        Assert.True(horns.Min(p => p.Y) > top - 1.3f, $"horns hang to {horns.Min(p => p.Y)}, the head's top {top}");
    }

    /// <summary>
    /// The Vulpan's tail, rigged as its own chain under the pelvis, rides <c>Bip01 Pelvis</c> alone (docs/race-import.md "Human weights"): the
    /// human weights' smoothing gave its root vertices thigh weight, so it would have bent with the legs.
    /// </summary>
    [Theory]
    [InlineData("kenshiraces_vulpanmale")]
    [InlineData("kenshiraces_vulpanfemale")]
    public void The_vulpans_tail_rides_the_pelvis_alone(string stem)
    {
        var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + ".mesh")));
        var sub = Assert.Single(mesh.SubMeshes);
        var positions = sub.VertexData!.ReadPositions()!;

        // The tail stands out behind the body (depth below -3; the back is at about -1.5). Bip01 Pelvis is handle 1 on both rigs.
        var tail = Enumerable.Range(0, positions.Length).Where(v => positions[v].Z < -3).ToHashSet();
        var others = sub.BoneAssignments.Where(a => tail.Contains((int)a.VertexIndex) && a.BoneIndex != 1 && a.Weight > 0.001f);

        Assert.True(tail.Count > 50, $"{tail.Count} tail vertices");
        Assert.Empty(others);
    }

    public static TheoryData<string> HeadPartStems => [.. Bodies().Where(b => b.Body.HeadParts).Select(b => b.Body.Stem)];

    [Theory]
    [MemberData(nameof(HeadPartStems))]
    public void Head_parts_are_painted_in_the_colour_hats_hide_and_the_bare_map_lacks_them(string stem)
    {
        var parts = StructureImport.Rgba.Decode(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + "_parts.png")));
        var bare = StructureImport.Rgba.Decode(File.ReadAllBytes(Path.Combine(BodyFolder(stem), stem + "_parts_bare.png")));

        Assert.Equal((parts.Width, parts.Height), (bare.Width, bare.Height));
        Assert.True(Count(parts, Teal) > 1000, "the head parts are painted teal");
        Assert.Equal(0, Count(bare, Teal));
        Assert.Equal(0, Count(parts, Yellow));
        for (int i = 0; i < parts.Pixels.Length; i += 4)
            if (!Teal(parts.Pixels, i)) Assert.True(parts.Pixels.AsSpan(i, 4).SequenceEqual(bare.Pixels.AsSpan(i, 4)), $"texel {i / 4} differs");
    }

    [Fact]
    public void Only_bodies_with_head_parts_have_a_bare_part_map()
    {
        foreach (var (body, _) in Bodies())
            Assert.Equal(body.HeadParts, File.Exists(Path.Combine(BodyFolder(body.Stem), body.Stem + "_parts_bare.png")));
    }

    /// <summary>
    /// Whether the texel at byte <paramref name="i"/> is the part map's teal (0x008080), the colour of <see cref="HatParts.Bit"/>.
    /// </summary>
    static bool Teal(byte[] pixels, int i) => pixels[i] == 0 && pixels[i + 1] == 128 && pixels[i + 2] == 128;

    /// <summary>
    /// Whether the texel at byte <paramref name="i"/> is the part map's yellow (0xFFFF00), an editor colour other races paint, which hats
    /// leave alone.
    /// </summary>
    static bool Yellow(byte[] pixels, int i) => pixels[i] == 255 && pixels[i + 1] == 255 && pixels[i + 2] == 0;

    /// <summary>
    /// The texels of an image that pass <paramref name="test"/>.
    /// </summary>
    static int Count(StructureImport.Rgba image, Func<byte[], int, bool> test) =>
        Enumerable.Range(0, image.Pixels.Length / 4).Count(t => test(image.Pixels, t * 4));

    public static TheoryData<string> TailStems => [.. Bodies().Select(b => b.Body).Where(b => b.Tail is not null).Select(b => b.Stem)];

    [Theory]
    [MemberData(nameof(TailStems))]
    public void A_wagging_tails_poses_are_committed_unskinned_and_hang_from_their_origin(string stem)
    {
        var body = Bodies().Single(b => b.Body.Stem == stem).Body;
        var tail = body.Tail!;

        Assert.True(File.Exists(Path.Combine(BodyFolder(stem), tail.Stem + "_d.dds")));
        for (int step = 0; step < tail.Steps; step++)
        {
            var mesh = OgreMeshReader.Read(File.ReadAllBytes(Path.Combine(BodyFolder(stem), $"{tail.Stem}_{step}.mesh")));
            var positions = mesh.SubMeshes.SelectMany(s => s.VertexData!.ReadPositions() ?? []).ToList();
            Assert.True(string.IsNullOrEmpty(mesh.SkeletonName));
            Assert.InRange(positions.Max(p => p.Y), -0.5f, 0.5f);
            Assert.True(positions.Min(p => p.Y) < -5, "the tail hangs below its base");
        }

        Assert.False(File.Exists(Path.Combine(BodyFolder(stem), $"{tail.Stem}_{tail.Steps}.mesh")));
    }

    /// <summary>
    /// The byte offset of the part map texel the game samples for a uv (the truncated uv, clamped).
    /// </summary>
    static int Texel(StructureImport.Rgba map, float u, float v) =>
        (Math.Clamp((int)(map.Height * v), 0, map.Height - 1) * map.Width + Math.Clamp((int)(map.Width * u), 0, map.Width - 1)) * 4;

    /// <summary>
    /// Every body of the mod's subraces with whether it is a female one.
    /// </summary>
    static IEnumerable<(RaceBody Body, bool Female)> Bodies() =>
        Races.All
            .SelectMany(s => new[] { (s.Male, false), (s.Female, true) })
            .Where(b => b.Item1 is not null)
            .Select(b => (b.Item1!, b.Item2))
            .Distinct();

    /// <summary>
    /// The items/races of the pack holding a body's files.
    /// </summary>
    static string BodyFolder(string stem) => Folder(Bodies().Single(b => b.Body.Stem == stem).Body.Folder);

    /// <summary>
    /// The repo's &lt;mod&gt;/items/races (default: Kenshi Races' own, holding the editor limits), found walking up from the test's output folder.
    /// </summary>
    static string Folder(string mod = Races.Folder)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            string path = Path.Combine(dir.FullName, mod, "items", "races");
            if (Directory.Exists(path)) return path;
        }

        throw new DirectoryNotFoundException($"No {mod}/items/races above " + AppContext.BaseDirectory);
    }
}
