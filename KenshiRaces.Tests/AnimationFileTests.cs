using System.Numerics;
using Meitou.Data.Ogre;

namespace KenshiRaces.Tests;

/// <summary>
/// The animation library's files are committed where its ANIMATION_FILE points, each holding every clip of <see cref="RaceAnimations"/> at its
/// length on its skeleton's bones, holding a weapon across the palm, and the clips' names and technique ids are unique.
/// </summary>
public sealed class AnimationFileTests
{
    [Theory]
    [InlineData("kenshiraces_anims_male.skeleton", 30)]
    [InlineData("kenshiraces_anims_female.skeleton", 30)]
    public void A_file_holds_every_clip_at_its_length(string file, int bones)
    {
        var skeleton = OgreSkeletonReader.Read(File.ReadAllBytes(Path.Combine(Folder(), file)));

        Assert.Equal(bones, skeleton.Bones.Count);
        foreach (var clip in RaceAnimations.All)
        {
            var animation = Assert.Single(skeleton.Animations, a => a.Name == clip.Name);
            Assert.Equal(clip.Length, animation.Length, 0.01f);
        }
    }

    /// <summary>
    /// The weapon hangs on <c>Bip01 Prop2</c>, whose long axis (y) lies along the forearm in its bind pose: every key of every clip must turn it
    /// across the hand (within 15 degrees of square to the hand bone's x axis, as the game's own grip is), or the blade sticks out of the fist.
    /// </summary>
    [Theory]
    [InlineData("kenshiraces_anims_male.skeleton")]
    [InlineData("kenshiraces_anims_female.skeleton")]
    public void Every_clip_holds_the_weapon_across_the_hand(string file)
    {
        var skeleton = OgreSkeletonReader.Read(File.ReadAllBytes(Path.Combine(Folder(), file)));
        var prop = skeleton.Bones.Single(b => b.Name == "Bip01 Prop2");
        float limit = MathF.Sin(15 * MathF.PI / 180);

        foreach (var animation in skeleton.Animations)
        {
            var track = Assert.Single(animation.Tracks, t => t.Bone == prop.Handle);
            Assert.All(track.KeyFrames, key =>
            {
                var blade = Vector3.Transform(Vector3.UnitY, prop.Orientation * key.Rotation);
                Assert.True(MathF.Abs(blade.X) < limit, $"{animation.Name} at {key.Time}: the blade runs along the forearm ({blade}).");
            });
        }
    }

    [Fact]
    public void The_record_paths_name_the_committed_files()
    {
        Assert.Equal(@".\mods\KenshiAnimations\items\animations\kenshiraces_anims_male.skeleton", AnimationRecords.MaleFile);
        Assert.Equal(@".\mods\KenshiAnimations\items\animations\kenshiraces_anims_female.skeleton", AnimationRecords.FemaleFile);
    }

    [Fact]
    public void Clip_names_and_technique_ids_are_unique()
    {
        Assert.Equal(RaceAnimations.All.Count, RaceAnimations.All.Select(a => a.Name).Distinct().Count());
        Assert.Equal(RaceAnimations.All.Count, RaceAnimations.All.Select(a => a.TechniqueId).Distinct().Count());
        Assert.All(RaceAnimations.All, a => Assert.StartsWith("kr_", a.Name));
    }

    /// <summary>
    /// The repo's KenshiAnimations/items/animations, found walking up from the test's output folder.
    /// </summary>
    static string Folder()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            string path = Path.Combine(dir.FullName, KenshiAnimationsMod.Folder, "items", "animations");
            if (Directory.Exists(path)) return path;
        }

        throw new DirectoryNotFoundException("No KenshiAnimations/items/animations above " + AppContext.BaseDirectory);
    }
}
