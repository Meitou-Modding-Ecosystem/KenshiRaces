---
name: kenshi-races-dependent
description: Use when making a Meitou code mod depend on Kenshi Races, using the Leoma, Crevan, Crabfolk, Tiefling, Batfolk, Wolfkin, Owlkind, Vulpan, Cheropon, Leviathan, Scavmen, Inkol or Lagoviera races, the Skeleton subraces beepbot, Kat-Lon, chibot and cat lady, the Shek subrace Shekdom, adding a subrace (e.g. a hermit crab), playing its animation library (wave, dance, throw...), or fitting a new rigged .glb body as a race.
---

# Build on Kenshi Races

Kenshi Races ships as separate mods (docs/kenshi-races.md "Packages"): Kenshi Animations (`kenshi.animations`, the clips), the framework
(`kenshi.races`: `Races`, `RaceRecords`), which takes it only optionally, and one pack per race (`kenshi.races.<race>`, e.g.
`kenshi.races.crabfolk`) depending on the framework. Your mod refers to its races by id or adds its own fitted races with its helper; it never
copies its records or files. Read `docs/depending-on-kenshi-races.md` first, and Blendshi's race fitter docs (https://github.com/Meitou-Modding-Ecosystem/Blendshi/blob/beta/docs/races.md) for a new body.

## Hard rules

- Reference `KenshiRaces` / `KenshiAnimations` with `Private="false"` (the framework lock does); never list their DLLs in your `assemblies`.
- Records only in your data phase (`IModDataPhase.EditData`); the packages you depend on load above your mod in `mods.cfg`.
- A race's records exist only with its pack loaded: depend on the pack whose races your records name or join.
- Fitted files: unique stem `<modfolder lower case>_<race>`, in your mod's `items/races`, committed; never commit the source `.glb` or any
  game file. The import needs the game install (skeleton, human body, part map), so it runs locally or in a cloud session with the game data,
  never in CI.

## Steps

1. **Manifest**: `"dependencies": [{ "id": "kenshi.races", "version": ">=0.24.0 <0.25.0" }]` plus each race pack you use
   (`kenshi.races.crabfolk`...), or only `kenshi.animations` to play clips (match each package's current `meitou.json` minor), `gameVersion`
   floor at least the packages'.
2. **Project**: add a `meitou.lock.json` entry per package from its release notes (`kenshi-races-v<version>`, `kenshi-animations-v<version>`,
   `kenshi-races-<race>-v<version>`), with the packages below them (a pack's `kenshi.races`; `kenshi.animations` only when you play clips), and move `engine/` to their
   engine commit.
3. **Use a race**: link a subrace RACE (`Races.LeomaRace`, `CrevanRace`, `MidnightCrevanRace`, `ValkyriCrevanRace`, `CrabmanRace`, `CrabQueenRace`, `SpidercrabRace`, `GhostcrabRace`, `TieflingRace`, `BatfolkRace`, `WolfkinRace`, `BeepbotRace`, `KatlonRace`, `ChibotRace`, `CatladyRace`, `OwlkindRace`, `ShekdomRace`, `VulpanRace`, `DuskVulpanRace`, `CheroponRace`, `LeviathanRace`, `ScavmenRace`, `InkolRace`, `BunnyRace`, `ScorchBunnyRace`) in your CHARACTER's `race` list; set
   `female chance` for leoma, crevan, midnightcrevan, valkyricrevan, tiefling, batfolk, wolfkin, owlkind, shekdom, vulpan, duskvulpan, cheropon and leviathan, which have both genders.
4. **New subrace**: per body Blendshi's Fit as a race, or its fitter from a command line (`<Blendshi extension>/fitter/RaceImport <model.glb> <Kenshi> <Mod>/items/races <stem>
   [male|female] [slim] [bust=female] [neck=<share>] [wings] [headless] [ears] [earless] [palms] [rigid] [colour=<high.glb>] [attach=<part.glb>]`
   (the order of work, `colour=` for Meshy's normal-map-only low poly, reduced rigs and fixing clips: `docs/character-pipeline.md`); check the log line (scale near 10 to 13 for a human-sized model, hideable vertices
   above 0, human weights on hundreds of vertices (none with `rigid`, for mechanical bodies whose parts must not stretch), a tail's vertices on the pelvis for a tailed body). Then `RaceRecords.Add(c, new Subrace(...))` and `RaceRecords.JoinGroup(c, Races.CrabfolkGroup, id)`
   (or `AddGroup` for a race of your own). Give it `Traits:` (`RaceTraits`: `Model` (`RaceModel.Skeleton` for a robot, e.g. `Races.BeepbotTraits`; `RaceModel.Shek` for a Shek, `Races.ShekTraits`; `RaceModel.Scorchlander`, `Races.TieflingTraits`), aptitudes, `Health`, gear limits, `Fists`, `DamageTaken`), e.g.
   `Races.CrabfolkTraits` for a crab. A `headless` body (human head, face sliders, hair) is `RaceBody(..., HumanHead: true)`, plus `SkinTone: true` when imported `skintone` (one Skin Tone slider tints head and body); `wings` binds
   arm-wing membranes between arm and flank; `attach=<part.glb>` merges a static part (ears, back wings, horns) placed by
   Blendshi's `fitter/RaceImport/parts/<part>.json` (races.md "Attachments"); a wagging tail is baked with `RaceImport tail`, placed with
   `tailfit`, set as the body's `Tail` (`RaceTail`) and wagged by `RaceTails.Add(c, subraces)` in `Initialize` (races.md "Tails"). Tell the user the race mod goes above every other animation mod
   (Husbandry...) in the mod list (animations.md "Mod order").
5. **Animations** (`using KenshiAnimations;`): pick a clip from `docs/animations.md`, get its technique with `AnimationRecords.Technique(c.Data, RaceAnimations.X)` in
   `Initialize`, and answer `c.AddCombatMove` with `new CombatMove(technique, progress)` (progress 0 to 1, your own state, thread-safe).
6. **Docs**: list the mod's races in its own docs; a change to `RaceBody`, `RaceTail`, `RaceTails`, `Subrace`, `RaceTraits`, `RaceCharacter`, `RaceGroup`, `RaceRecords`, `RacePack`, `Races`, `RaceAnimation(s)` or `AnimationRecords` updates
   `docs/depending-on-kenshi-races.md`, `docs/kenshi-races.md` and this skill, and bumps the minor version of the package it changes.
7. **Check**: `dotnet build`, `dotnet test`; in game F10 **Kenshi Races: races** and `spawn <name>` (name subraces and characters one lowercase word, e.g. `hermitcrab`); a new game's editor lists the subrace.
