# Kenshi Races

Eight new races for the character editor, each with subraces, four new subraces of the game's Skeleton (the beepbot, the Kat-Lon, the
chibot and the cat lady) and one of the game's Shek (the Shekdom), on the game's human skeletons: every record added at load, the bodies fitted by the [race import](race-import.md). Every race on those
skeletons plays the [animation library](animations.md) of 229 clips, a mod of its own. Mods use the races and clips, add subraces or add
their own races: [depending-on-kenshi-races.md](depending-on-kenshi-races.md).

## Packages

One repo, released as separate mods so a player installs only the races they want: one pack per race of the editor, and one per subrace
of a game race, the Skeleton or the Shek (those join a race every game has). In `data/mods.cfg` each goes below the one it depends on
(the launcher's Arrange does it); the loader refuses a mod whose dependency is missing or below it. Kenshi Animations is optional: nothing in
Kenshi Races or its packs plays a clip, so without it the races keep only their model race's animations (`RaceRecords.FillRace` links the
library only when its ANIMATION_FILE is loaded, `RaceRecords.AnimationFile`). The folders are listed in `packages.json`,
which the release and beta workflows package one zip each from.

A promotion to `release` publishes only the packages whose version has no release yet. Bump a package's version when it changes; a core
minor bump moves every pack's dependency range, so every pack releases with it. An engine move (`engine-update.yml`, `bump-only`) bumps only
Kenshi Races and Kenshi Animations: each race pack gets the new `gameVersion` floor in its `meitou.json` but keeps its version, so it ships
the floor with its own next change and its published zip, built for its older floor, keeps loading on newer Meitou.

| Mod (folder) | Id | Depends on | Holds |
| --- | --- | --- | --- |
| Kenshi Animations (`KenshiAnimations`) | `kenshi.animations` | | the [animation library](animations.md) |
| Kenshi Races (`KenshiRaces`) | `kenshi.races` | `kenshi.animations` (optional) | the framework: `Races`, `RaceRecords`, traits and gear rules, recruit talk, Marlo, editor limits |
| Kenshi Races: Leoma (`KenshiRacesLeoma`) | `kenshi.races.leoma` | `kenshi.races` | Leoma |
| Kenshi Races: Crevan (`KenshiRacesCrevan`) | `kenshi.races.crevan` | `kenshi.races` | Crevan |
| Kenshi Races: Crabfolk (`KenshiRacesCrabfolk`) | `kenshi.races.crabfolk` | `kenshi.races` | Crabfolk and their fists |
| Kenshi Races: Tiefling (`KenshiRacesTiefling`) | `kenshi.races.tiefling` | `kenshi.races` | Tiefling |
| Kenshi Races: Batfolk (`KenshiRacesBatfolk`) | `kenshi.races.batfolk` | `kenshi.races` | Batfolk |
| Kenshi Races: Wolfkin (`KenshiRacesWolfkin`) | `kenshi.races.wolfkin` | `kenshi.races` | Wolfkin |
| Kenshi Races: Beepbot (`KenshiRacesBeepbot`) | `kenshi.races.beepbot` | `kenshi.races` | beepbot (Skeleton subrace) |
| Kenshi Races: Katlon (`KenshiRacesKatlon`) | `kenshi.races.katlon` | `kenshi.races` | Kat-Lon (Skeleton subrace) |
| Kenshi Races: Chibot (`KenshiRacesChibot`) | `kenshi.races.chibot` | `kenshi.races` | chibot (Skeleton subrace) |
| Kenshi Races: Catlady (`KenshiRacesCatlady`) | `kenshi.races.catlady` | `kenshi.races` | cat lady (Skeleton subrace) |
| Kenshi Races: Owlkind (`KenshiRacesOwlkind`) | `kenshi.races.owlkind` | `kenshi.races` | Owlkind |
| Kenshi Races: Shekdom (`KenshiRacesShekdom`) | `kenshi.races.shekdom` | `kenshi.races` | Shekdom (Shek subrace) |
| Kenshi Races: Vulpan (`KenshiRacesVulpan`) | `kenshi.races.vulpan` | `kenshi.races` | Vulpan |
| Kenshi Races: Cheropon (`KenshiRacesCheropon`) | `kenshi.races.cheropon` | `kenshi.races` | Cheropon |
| Kenshi Races: Leviathan (`KenshiRacesLeviathan`) | `kenshi.races.leviathan` | `kenshi.races` | Leviathan |
| Kenshi Races: Scavmen (`KenshiRacesScavmen`) | `kenshi.races.scavmen` | `kenshi.races` | Scavmen |
| Kenshi Races: Moonfang (`KenshiRacesMoonfang`) | `kenshi.races.moonfang` | `kenshi.races` | Moonfang |
| Kenshi Races: Inkol (`KenshiRacesInkol`) | `kenshi.races.inkol` | `kenshi.races` | Inkol |
| Kenshi Races: Bunnyfolk (`KenshiRacesBunny`) | `kenshi.races.bunny` | `kenshi.races` | Bunnyfolk |

The core keeps the whole catalogue (`Races`: every id, body and trait), so record ids stay `KenshiRaces.mod`'s whichever pack adds them and
saves keep them. A pack is an entry type whose data phase calls `RacePack.Add(c, <entry of Races.Packs>)` (its subraces, RACE_GROUP or the join to
the game's group, fists and Marlo's arrival squads) and its bodies' files in its own `items/races`.

### Load check

A character whose CHARACTER or race the data lacks (its pack not enabled, or below Kenshi Races) is made from the game's Exile with its saved
states, or left out, and the next save keeps it so (MeitouClient docs/formats/save.md "Missing character records"). Kenshi Races warns before
that save, in the log and in a window over the game with an OK button (`LoadCheck/`); a warning taller than 400 pixels fills the screen's
height less 40 pixels at each end and scrolls its lines, so OK stays on screen:

- at start, when no race pack is loaded;
- after each loaded save whose platoon files (read off the tick thread from the save folder, which still names the records it was made with)
  name a CHARACTER or a look's `race` the data lacks: one line per mod, a Kenshi Races record by its pack's folder and any other by its data
  file, with up to six character names, and the advice not to save. Only a warning naming a Kenshi Races pack tells players to enable
  Kenshi Races and its packs; one naming only other mods says none of them come from Kenshi Races.

It runs only while Kenshi Races itself loads. Without it (not enabled, or refused because Kenshi Animations is loaded below it) only the
loader's own refusal notice shows.

## Races

The editor lists each RACE_GROUP as a race and its RACEs as subraces (engine docs/characters.md "Character editor"). The beepbot, the Kat-Lon, the chibot and the
cat lady join the game's own Skeleton RACE_GROUP (an edit adding them to its list), so the editor shows them beside the Skeleton's own subraces;
the Shekdom joins the game's Shek RACE_GROUP the same way.

| Race (RACE_GROUP) | Subrace (RACE) | Genders | CHARACTERs |
| --- | --- | --- | --- |
| Leoma `30-` | leoma `10-` | male, female | leomamale `11-`, leomafemale `17-` |
| Crevan `31-` | crevan `18-` | male, female | crevanmale `19-`, crevanfemale `21-` |
| | midnightcrevan `75-` | male, female | midnightcrevanmale `76-`, midnightcrevanfemale `77-` |
| | valkyricrevan `81-` | male, female | valkyricrevanmale `82-`, valkyricrevanfemale `83-` |
| Crabfolk `32-` | crabman `12-` | single | crabman `13-` |
| | crabqueen `14-` | single | crabqueen `15-` |
| | spidercrab `22-` | single | spidercrab `23-` |
| | ghostcrab `24-` | single | ghostcrab `25-` |
| Tiefling `33-` | tiefling `26-` | male, female | tieflingmale `42-`, tieflingfemale `27-` |
| Batfolk `34-` | batfolk `28-` | male, female | batfolkmale `29-`, batfolkfemale `35-` |
| Wolfkin `39-` | wolfkin `36-` | male, female | wolfkinmale `37-`, wolfkinfemale `38-` |
| Skeleton (the game's, `42903-rebirth.mod`) | beepbot `16-` | single | beepbot `20-` |
| | katlon `47-` | single | katlon `48-` |
| | chibot `49-` | single | chibot `51-` |
| | catlady `52-` | single | catlady `53-` |
| Owlkind `45-` | owlkind `43-` | male, female | owlkindmale `46-`, owlkindfemale `44-` |
| Shek (the game's, `42902-rebirth.mod`) | shekdom `56-` | male, female | shekdommale `57-`, shekdomfemale `58-` |
| Vulpan `60-` | vulpan `59-` | male, female | vulpanmale `61-`, vulpanfemale `62-` |
| | duskvulpan `72-` | male, female | duskvulpanmale `73-`, duskvulpanfemale `74-` |
| Cheropon `65-` | cheropon `64-` | male, female | cheroponmale `66-`, cheroponfemale `67-` |
| Leviathan `69-` | leviathan `68-` | male, female | leviathanmale `70-`, leviathanfemale `71-` |
| Scavmen `79-` | scavmen `78-` | male | scavmen `80-` |
| Inkol `89-` | inkol `88-` | male | inkol `90-` |
| Bunnyfolk `92-` | bunny `91-` | male, female | bunnymale `93-`, bunnyfemale `94-` |
| | scorchbunny `95-` | male, female | scorchbunnymale `96-`, scorchbunnyfemale `97-` |

Ids end in `KenshiRaces.mod`. Subrace and CHARACTER names are one lowercase word, so the console's `spawn` takes them without quotes. Each body's
files are `<pack>/items/races/kenshiraces_<character>*` (normal maps on Leoma, Crevan, the midnight and valkyri Crevan, the spider crab, the ghost crab, the tieflings, the Batfolk man, the Wolfkin, the beepbot, the Kat-Lon, the chibot, the cat lady, the Shekdom, the Vulpan, the Cheropon, the Leviathan, the Scavmen and the Inkol). Male bodies are fitted to `male_skeleton`,
female ones to `female_skeleton`; the crab bodies are male fits, so the crab queen (a woman, `bust=female`) is single gender with the male
animations and voice (the game and Meitou make a single-gender race's characters male). The tieflings are Scorchlanders: the game's own human bodies, heads and
face poses untouched ([human body](race-import.md#human-body)), with two sets of horns on the head, of which the editor shows one
([options](#options)), and a spaded tail that wags ([tails](#tails)). The Batfolk wear the human head (imported `wings headless`, [race import](race-import.md#headless)): the
Greenlander's heads, hair and face sliders on their own bodies, their arm-wing membranes spanning arm and flank, opening as the arms rise. The Wolfkin wear it too; both races wear
wolf ears on the skull in place of the human ears ([earless](race-import.md#earless)), and the Batfolk folded bat wings on their backs ([attachments](race-import.md#attachments)). The beepbot, a skeletal robot, is a male fit imported `rigid`
([race import](race-import.md#rigid)): its ribs, springs and joints keep their shape and its own weights. The Kat-Lon, a skeletal robot with a broad
swept-back helmet head, and the chibot, a slim one with a woman's figure and looped braids (a male fit, single gender like
every Skeleton subrace), are imported the same way, as is the cat lady, a skeletal robot with cat ears in a long rag dress. The Owlkind keep their own beaked,
feathered heads and talons; imported `palms` ([hands](race-import.md#hands)), the man's palms, which face forward in his model, hang to the
thigh, and both models' thumbs, which Meshy hangs off the forearm, follow the hands. Source
models (Meshy exports, slim 1): leomamale "Leonid Bare - 3ds Max Biped.glb", crabman (`neck=0.7`) and crabqueen (`bust=female`) "... - 3ds
Max Biped.glb", the others `leonidfemale.glb`, `corvidmale.glb`, `corvidfemale.glb`, `crevanmale-midnight-rigged.glb` and `crevanfemale-midnight-rigged.glb` (the midnight Crevan: the Crevan models retextured blue and gold, rigged again without a head top joint, [race import](race-import.md#what-the-model-needs)), `crevanmale-valkyri-rigged.glb` (`male`) and `crevanfemale-valkyri-rigged.glb` (`female`, a Mixamo rig) (the valkyri Crevan, black and violet), `spidercrab.glb`, `ghostcrab.glb` and
`batman-rigged.glb` (male) and `batgirl-rigged.glb` (female), both `wings earless armfill attach=wolfears.glb attach=batwings.glb`, and
`wolfman-rigged.glb` (male, a Mixamo rig) and `wolfwoman-rigged.glb` (female), both `earless palms attach=wolfears.glb`; owlkindmale from `owlkindmale-rigged.glb` (`male palms`) and owlkindfemale from `owlkindfemale-rigged.glb` (`female palms`); beepbot from `beepbot-highpoly.glb` (1M vertices, unrigged), decimated to 40,000
triangles with its normals baked, carrying the weights of the Meshy rig of the low-poly `beepbot-rigged.glb` (nearest face, same frame after
that rig's scale 1.711 and lift 0.85 m), `rigid`; katlon from `kittycatlon-rigged.glb` (3,550 vertices, Meshy rig) `male rigid`; chibot from `chibot-rigged.glb`
(3,443 vertices, Meshy rig, unrigged twin `chibot.glb`) `male rigid conform platetone hair`; catlady from `catlady-rigged.glb` (5,354 vertices, Meshy rig on
`Bip001`, unrigged twin `catlady.glb`) `male rigid`; shekdommale from `shekdom-rigged.glb` (6,511 vertices, Meshy rig on `Bip001`, unrigged twin
`shekdom-male.glb`) `male palms redtone rigid hips` and shekdomfemale from `shekdomfemale-rigged.glb` (6,678 vertices, unrigged twin
`shekdomfemale.glb`) `female palms redtone rigid hips`. The Shekdom, red, bone-plated Shek with antlers and a tail in patched shorts
(the woman also a chest wrap and a braid), keep their own heads: the antlers and braid ride the head bone and the tail the model's own weights
(the game's skeleton has no spare bones). Imported without `rigid` their flanks stretched out with raised arms (the human weights), so they
keep the model's weights and build. **Observed** (pose renders): with `conform` the belly was pulled to about 2 units deep (2.15 / 2.02, the human's
2.1 to 2.4) and read as a pinched waist in `kr_mounted_crossbow`'s crouch, and the neck as a thin stalk under the head; without it the belly is 3.0 / 2.7
deep, so clothing covers them less closely than a slimmed body. Their Meshy thighs carried the belly too, which pinched it in the crouch, so
their thigh weights end at the hip ([hips](race-import.md#hips)). Their red
skin, face included, takes the editor's skin tone ([red tone](race-import.md#red-tone)). vulpanmale from `vulpanmale-rigged.glb` (Meshy's
rigged low poly, 1,934 vertices, `Bip001` rig with a tail chain under the pelvis, a normal map only) `male palms colour=vulpanmale.glb` and
vulpanfemale from `vulpanfemale-rigged.glb` (7,082 vertices, the same rig) `female palms tailtrim colour=vulpanfemale.glb` (the tail's fur
on her flanks, which poked through coats, trimmed: [tail trim](race-import.md#tail-trim)): the colour comes from each
one's high-poly twin ([colour bake](race-import.md#colour-bake)). The Vulpan, barefoot fox people, keep their own heads; their tail
rides the pelvis alone ([human weights](race-import.md#human-weights)), as the game's skeleton has no tail bones. The dusk Vulpan are
the same people in black fur with blue (the man's head, shoulders, chest and tail; the woman's ruff and tail tip): duskvulpanmale and
duskvulpanfemale are vulpanmale's and vulpanfemale's meshes (their material renamed), normal maps and part maps unchanged, with the colour
baked from `vulpanmale2.glb` and `vulpanfemale2.glb` (the same models recoloured) by the same imports. cheroponmale from
`cheroponmale-rigged.glb` (Meshy's rigged low poly, `Bip001` rig, a normal map only) `male palms headpitch=8 colour=cheroponmale.glb attach=batwings.glb@cheroponwings`
and cheroponfemale from `cheroponfemale-rigged.glb` `female palms headpitch=8 pulltail colour=cheroponfemale.glb attach=batwings.glb@cheroponwings` (her model's own tail, fur tufts round her hips and seat that poked through the Dustcoat, pulled onto her skin: [tail trim](race-import.md#tail-trim)). The Cheropon, barefoot
fox-bats with tall ears, keep their own heads, wear the Batfolk's folded wings on their backs and a spaded tail that wags ([tails](#tails)).
tieflingmale and tieflingfemale are the game's `human_male.mesh` and `human_female.mesh` imported `human attach=ramhorns.glb attach=horns.glb`
(`ramhorns.glb` is `ram horns 1.glb`; `horns.glb` the old tiefling horns).
leviathanmale from `leviathanmale-rigged.glb` (Meshy's rigged low poly, 3,408 vertices, `Bip001` rig, a normal map only) `male palms bulky
colour=leviathanmale.glb`; his lean body `kenshiraces_leviathanmale2` from `leviathanmale2-rigged.glb` (2,703 vertices) with the same options,
committed in the pack but worn by no race yet; leviathanfemale from `leviathanfemale-rigged.glb` (2,400 vertices) `female palms bulky
colour=leviathanfemale.glb`. The Leviathan, shark-headed people with a dorsal fin, keep their own heads; their bulk is pulled under the
clothing ([bulky](race-import.md#bulky)).
scavmen from `scavmen-rigged.glb` (Meshy's rigged low poly, 6,217 vertices, a normal map only) `male palms colour=scavmen.glb`. The
Scavmen, rat people, keep their own heads; their long tail is skinned to the pelvis with the body, so it swings with the hips and may poke
through armour.
inkol from `inkolmale-rigged.glb` (Meshy's reduced rig, 2,702 vertices, a normal map only) `male colour=inkolmale.glb`: the import adds the
joints the rig lacks ([reduced rigs](race-import.md#reduced-rigs)). The Inkol, squid people, keep their own heads: a tall mantle leaning
back over the neck, which stands about a fifth above a Greenlander's head, and tentacles hanging over the chest.
bunnymale and bunnyfemale are the game's own human bodies, `human <Kenshi> KenshiRacesBunny/items/races kenshiraces_bunny<male|female>
<male|female> earless attach=bunnyears.glb` ([human body](race-import.md#human-body)): the human ears taken off and long bunny ears on the
skull, white fur with a pink lining. Both bunny subraces wear them (the only bodies two subraces share): bunny is a Greenlander, scorchbunny a
Scorchlander (its heads, skin tones and traits). `bunnyears.glb` is `Fluffy Bunny Ears.obj` cut to 4,000 triangles, its two vertex
colours baked into one 256 square texture: the fur's uvs in a white disk in the middle, the lining's in a pink corner, so a disk over the
middle colours the fur alone ([Colours](#colours)).

## Tails

A tail baked by the race import ([tails](race-import.md#tails)) hangs from the base of the spine and wags: `RaceBody.Tail` (a `RaceTail`: the
poses' stem, their count, and the offset and turn in `Bip01 Pelvis`'s frame that `tailfit` logs) on each body, and the pack calls
`RaceTails.Add(c, <its subraces>)` from `Initialize`. Each tick every living character of such a subrace wears its tail as an engine bone mesh
(MeitouClient docs/modding.md "Bone meshes") on the pelvis: the base swings 10 degrees either way about the body's forward axis at 0.8 swings a
second, and the pose swapped in bends the rest a quarter swing behind, so the tip lags; each character's wag is offset by its slot, so a squad
doesn't wag in step. A dead or unconscious character's tail hangs still in the middle pose. It is display only and nothing is saved. The
Cheropon's tail is `spade tail.glb` (13 joints, a chain of 12 from its base) baked with the defaults (`kenshiraces_cheropontail_0..8.mesh`);
the tieflings' is the same model baked again into their own pack (`kenshiraces_tieflingtail_0..8.mesh`), fitted to the human bodies.
The pelvis carries no tail bones, so the tail rides the hips' turn and sway but not the spine's bend; armour does not hide it.

## Options

A body can carry several parts of which the player picks one: an option (`RaceBody.Options`, internal: a `RaceOption` of a key, a caption and
its choices, the first `None`). The race import merges every part of an option into the mesh with a pose of its own, `<key>_<n>_off`, that
folds that part onto its bone joint ([attachments](race-import.md#attachments)); the pack calls `RaceOptions.Add(c, <its subraces>)` from
`Initialize`, which adds a list to the character editor's HAIR tab, below the hair colour (MeitouClient docs/modding.md "Character editor rows"), keeps the choice
on the look record, and sets the folds of every part not chosen (engine "Look extras"), so the editor shows a change at once. A generated
character, and the editor's RANDOMISE of the HAIR tab or of everything, takes one of the parts at random (never `None`); a unique character's
body file keeps its own. Mod rows come after the game's own, and on the FACE tab a Scorchlander's 23 face sliders put the list out of view
(**Observed**, 2026-12-06), so options go on HAIR, which has five rows. The tieflings' option is Horns: None, Ram horns (the default) and Short horns. The parts stay in the mesh's
level-of-detail copies, so a far character's horns fold the same way.

## Colours

A part of a body can take its colour from the editor (`RaceBody.Colours`, internal: a `RaceColour` of a key, a caption, a disk on the body
texture and the row's starting colour). Kenshi Races adds a colour row to the HAIR tab for each (MeitouClient docs/modding.md "Character editor
rows", `LookRow.Colour`), keeps it on the look record under `kenshi.races:<key>`, and lays it over the disk as a `LookTint` (engine "Look
extras"): each texel keeps its brightness and takes the colour's hue and saturation, so the brightness slider changes nothing and a white part
takes the colour fully. A look whose colour is not set shows the part as modelled. The bunny ears' row is Ear colour, over their tile at the
top right of the human body's strip (centre 0.9, 0.125, radius 0.09).

## Records

Added in the data phase from the loaded game's own records (`RaceRecords`, each pack's through `RacePack`), so every `.mod` ships empty and CI
needs no game:

- RACE_GROUP: the race's name and its subraces' RACEs, in the editor's order.
- RACE (subrace): a copy of Greenlander (`17-gamedata.quack`: stats, animations, voices; or of `RaceTraits.Model`'s RACE: the Skeleton, the
  Shek, the Scorchlander) with each gender's mesh, colour texture, normal map
  and part map (a single-gender subrace wears its one body for both); `single gender` unless it has both bodies; no heads, hair, hair colours (a race listing hair colours gets the editor's hair sliders; the Skeleton and the Hive list none) or random faces
  (`morph num` 0; a race listing no head draws none; the body has its own) unless its bodies wear the human head (`RaceBody.HumanHead`),
  which keep the Greenlander's; `no shirts` (shirts and pants paint the human body's uv layout); `body mask` the body's skin-tone mask
  (`RaceBody.SkinTone`, the plate and red tones' masks) or cleared; strength normal maps cleared; `playable` with `editor limits` [`kenshiraces_editor.xml`](#character-editor)
  (`kenshiraces_editor_faces.xml` with the human head, `kenshiraces_editor_tinted.xml` with a skin tone, `kenshiraces_editor_plates.xml` and
  `kenshiraces_editor_reds.xml` with the plate and red tones). The game's own body (`RaceBody.GameBody`, internal: the tieflings) takes its
  own widened mask as `body mask`, its own skinny and strong normal maps, and keeps its model's `editor limits` unless the body names its
  own (the tieflings' `kenshiraces_editor_tiefling.xml`).
  Every subrace sets `rtw offspring`, which registers it for children with Repopulate The Wasteland (men sire, women carry); a data field
  only, nothing without that mod.
- CHARACTER: a copy of Drifter (`2205-gamedata.base`) of the subrace and gender (`female chance` 100 or 0), no kit, money or bounty, with the
  recruit talk.
- Engine: a CHARACTER's own `mesh` field overrides its race's body mesh.
- WEAPON `50-` "FISTS- crab": the Crabfolk's fists ([Traits](#traits)).
- ATTACHMENT `54-` "chibot hair" and COLOR_DATA `55-`: the chibot's braids ([Hairstyles](#hairstyles)).

## Traits

Each subrace's `RaceTraits` replace those of the game RACE it is copied from (`RaceTraits.Model`, `RaceRecords.FillRace`): the Greenlander,
the Skeleton (`17946-stick_people.mod`) for a skeleton subrace, or the Shek (`5276-chareditor.mod`) for the Shekdom. Empty aptitude lists keep the model's, as do unset part health and fists. Aptitudes are the RACE's `stats good` (x1.2 starting value and
XP) and `stats bad` (x0.8), `strength` 1.2 for strength, which the game lays over the lists (engine docs/game/character-stats.md "Races");
"all weapons but ranged" are Katanas, Sabres, Hackers, Heavy Weapons, Blunt and Polearms; precision shooting is stat 36. Part health is each
`combat anatomy` entry's value 1, the part's base hit points (the Greenlander's 100).

| Subrace | +20% | -20% | Head / chest / stomach / arms / legs | Gear |
| --- | --- | --- | --- | --- |
| leoma | strength, sabres, athletics, weapon smith, labouring | armour smith, farming, polearms, heavy weapons, robotics | 100 / 120 / 120 / 120 / 120 | all |
| crevan | perception, stealth, lockpicking, thieving, assassination, robotics, dodge | the weapons above, farming, labouring | 140 / 100 / 100 / 90 / 90 | `no shoes`; head gear only named `Ashland...` (the Ashland Hat, the Ashlander Stormgoggles) |
| valkyricrevan | katanas, hackers, polearms, melee attack and defence, strength, dexterity, perception | toughness, science, stealth, lockpicking, thieving, assassination, sabres, heavy weapons, blunt, farming, labouring | 140 / 100 / 100 / 90 / 90 | `no shoes`; head gear only named `Ashland...` (the Ashland Hat, the Ashlander Stormgoggles) |
| midnightcrevan | science, engineering, robotics, weapon, armour and crossbow smith, perception, dodge | the weapons above, farming, labouring | 140 / 100 / 100 / 90 / 90 | `no shoes`; head gear only named `Ashland...` (the Ashland Hat, the Ashlander Stormgoggles) |
| crabman, crabqueen, spidercrab, ghostcrab | martial arts, strength, toughness, melee attack and defence, swimming, labouring, engineering | dodge, turrets, crossbows, precision shooting, stealth, lockpicking, thieving, assassination, field medic, weapon, armour and crossbow smith | 100 / 200 / 200 / 250 / 120 | `no hats`; no footwear named `Sandals`; no weapons or crossbows (unless the pack's setting lifts it) |
| beepbot, katlon, chibot, catlady (Skeleton model) | heavy weapons, turrets, robotics (the Skeleton's) | thieving, stealth, dodge (the Skeleton's) | 200 / 200 / 200 / 200 / 200 (the Skeleton's) | all hats; `no shoes` |
| shekdom (Shek model) | melee attack, toughness; `strength` 1.1 (the Shek's) | robotics, thieving, stealth, athletics, science, labouring, farming, dodge (the Shek's) | the Shek's | the Shek's |
| vulpan, duskvulpan | stealth, lockpicking, thieving, assassination | labouring, farming, weapon, armour and crossbow smith | 100 / 100 / 100 / 100 / 100 | `no shoes`; head gear only the bandanas, hachiganes, goggles (Square, Ashlander Storm), Armoured Face Plates and Skeleton Mask, which leave the ears free |
| tiefling (Scorchlander model) | (the Scorchlander's; `strength` 0.9, vision 1.25) | (the Scorchlander's) | the Scorchlander's | the Scorchlander's |
| batfolk, wolfkin, owlkind | (the Greenlander's) | (the Greenlander's) | 100 / 100 / 100 / 100 / 100 | all |
| cheropon | (the Greenlander's) | (the Greenlander's) | 100 / 100 / 100 / 100 / 100 | `no shoes`; head gear only the Vulpan's list, which leaves the ears free |
| leviathan | strength, dexterity, toughness, swimming, polearms | science, engineering, robotics, weapon, armour and crossbow smith, cooking | 100 / 100 / 100 / 100 / 100 | `no hats` (no hat fits round the shark head and fin) |
| inkol | (the Greenlander's) | (the Greenlander's) | 100 / 100 / 100 / 100 / 100 | `no hats` (no hat fits on the mantle) |
| bunny | (the Greenlander's) | (the Greenlander's) | 100 / 100 / 100 / 100 / 100 | head gear only the Vulpan's list, which leaves the ears free |
| scorchbunny (Scorchlander model) | (the Scorchlander's) | (the Scorchlander's) | the Scorchlander's | head gear only the Vulpan's list |
| scavmen | dexterity, weapon, armour and crossbow smith, robotics, field medic, crossbows, turrets, precision shooting | strength, toughness, melee attack and defence, dodge, martial arts, katanas, sabres, hackers, heavy weapons, blunt, polearms | 100 / 100 / 100 / 100 / 100 | `no hats`, `no shoes` |

- The spider and ghost crabs share the Crabfolk traits until their own are settled; the Batfolk, the Wolfkin, the Owlkind, the Inkol and the bunny people have none yet.
- The beepbot, the Kat-Lon, the chibot and the cat lady keep the rest of the Skeleton's RACE (base data, `Meitou.Tools record Skeleton`): `is robot`, `hunger rate` 0, `bleed rate`
  0.1, `heal stat` 6 (repaired with Robotics), `heal rate` 2, weather immunity, `FISTS- robo`, no swimming, `combat move speed mult` 0.9,
  `vision range mult` 1.25, and no limb replacements or severed limbs; its own body, no head and the animation library are set over them.
- Gear limits beyond the RACE's slot flags are a wear rule (engine docs/modding.md "Wear rules", `RaceRules`) read from the RACE's own
  fields `kenshi races hats only` and `kenshi races no footwear` ('|'-separated names) and `kenshi races no weapons`, so a dependent's subrace
  with traits gets them. They refuse equipping, buying into a slot and a loaded save's worn gear; a generated character's weapons are not
  checked (Kenshi Races' characters spawn with none).
- A pack may lift a race's weapon ban while a setting is on (`RaceRules.LiftWeaponBan`): the Crabfolk pack's setting "Crabfolk hold weapons"
  (off by default) lets its four subraces hold weapons and crossbows. The rule asks it at each check, so it applies at the next equip without a
  restart; turned off, a weapon already held stays until taken off. While it is on they also learn martial arts at the human rate: an
  experience filter divides their martial arts gains by the x1.2 of `stats good` (`ClawTraining`). The rest of their aptitudes, the starting
  martial arts a new character rolls with, the editor's race text and the claws stay as they are.
- Crabfolk fists: a copy of the skeletons' `FISTS- robo` (cut x1.2, bleed 0.2, robot damage 1; the people's `FISTS`: 1, 0.05, 0.6) with cut
  x1.3 and blunt x1.1, named by the RACE's `fists lv1` and `fists lv100`.
- Crabfolk shell: every blow landing on them (melee, bolt, execution) is x0.8 before armour and toughness (a hit filter, engine docs/modding.md
  "Hits before they land"; RACE field `kenshi races damage taken`). The game's RACE has no damage resistance: skeletons only take less from
  weapons whose `robot damage mult` is below 1 (**Verified**, base data: 40 of 54 WEAPONs 1, `FISTS` and 5 more 0.6, 6 above 1).

## Workshop descriptions

Each package's Steam Workshop title and description, which `tools/Publish-Workshop.ps1` uploads ([publishing](steam-workshop.md)): one
`### <title> (`<folder>`)` section per package of `packages.json`, its text the description. Paragraphs, `- ` lists and `**bold**` become
Steam's BBCode; don't use double quotes (they become single ones). The bonuses restate [traits](#traits) for players: change both together.

### Kenshi Animations (`KenshiAnimations`)

An animation library of 229 clips (dances, waves, throws, sword forms, idles and more), retargeted onto Kenshi's male and female skeletons.
Humans, Shek, Hivers, Skeletons and every Kenshi Races race can play them.

On its own it changes nothing you can see: other mods play its clips. Kenshi Races and its packs use it when it is installed.

**Requires** MeitouClient. Put it above Kenshi Races and every other animation mod (Husbandry...) in the mod list.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races (`KenshiRaces`)

The framework behind the Kenshi Races packs. It adds no race by itself; subscribe to the race packs you want.

- **Marlo the Far-Walker**, in the bar of Black Scratch, has friends from beyond the edge of the map. For 10,000 cats he introduces you to one of any race you have installed, and they come to your outpost to join you.
- F10 **Kenshi Races: spawn race** spawns any installed race's character, as a recruit or hostile.
- Gear limits for races that can't wear everything (horns, ears, pincers, paws).

**Requires** MeitouClient. Kenshi Animations is optional and adds its clips to every race.

**Load order:** Kenshi Animations (optional), Kenshi Races, then the race packs.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Leoma (`KenshiRacesLeoma`)

Lion people from the grasslands past the southern deserts. Proud as a Shek and twice as hairy, they fight with sabres and work like oxen.
Don't stare at the mane.

Men and women, playable in the character editor.

- **Better at:** strength, sabres, athletics, weapon smithing, labouring (+20%)
- **Worse at:** armour smithing, farming, polearms, heavy weapons, robotics (-20%)
- **Tougher:** chest, stomach, arms and legs take 20% more damage before failing

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Crevan (`KenshiRacesCrevan`)

Crow people. Clever, light-fingered, and they never forget a face. They see everything and own little, and what they own was probably
yours. Count your cats after. They keep the Shadow Creed: they gather rare artifacts and old texts and carry them across the ocean to the
Nest, which no outsider has seen.

Men and women, playable in the character editor, in three plumages: black and silver, midnight blue and gold, or the valkyri's black and violet. The midnight Crevan are
the Nest's keepers, who study the hoard instead of adding to it. The valkyri are its sworn guards.

- **Better at:** perception, stealth, lockpicking, thieving, assassination, robotics, dodge (+20%)
- **Worse at:** melee weapons, farming, labouring (-20%)
- **Frail:** a hard head (140) but lighter arms and legs (90)
- **Gear:** barefoot (taloned feet); of head gear only Ashland hats and goggles fit over the beak
- **Midnight Crevan:** better at science, engineering, robotics, weapon, armour and crossbow smithing, perception and dodge instead of the
  thieving skills; the same penalties, health and gear
- **Valkyri Crevan:** better at katanas, hackers, polearms, melee attack and defence, strength, dexterity and perception; worse at
  toughness, science and the thieving skills (their code of honour), sabres, heavy weapons, blunt, farming and labouring; the same health and gear

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Crabfolk (`KenshiRacesCrabfolk`)

Crab people from the shallows past the end of the world: the crabman, the crab queen, the spider crab and the ghost crab. Shells like plate
armour, claws like hammers, and no idea what to do with a sword.

- **Better at:** martial arts, strength, toughness, melee attack and defence, swimming, labouring, engineering (+20%)
- **Worse at:** dodge, turrets, crossbows, precision shooting, stealth, thieving, field medic, smithing (-20%)
- **Shell:** every blow does 20% less; chest and stomach twice as hard, arms 2.5 times
- **Claws:** their fists cut harder than a skeleton's
- **Gear:** no hats, no sandals, no weapons or crossbows: they fight with their claws. The setting Crabfolk hold weapons lets them hold
  weapons and crossbows too, and drops their martial arts learning bonus while it is on

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Tiefling (`KenshiRacesTiefling`)

Horned, tailed people of the Scorchlands. Nobody knows where they come from, and they don't say. Don't ask about the horns.

Men and women with a Scorchlander's body, face and skills, a spaded tail that wags, and a choice of ram horns or short horns (or none) in
the character editor.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Batfolk (`KenshiRacesBatfolk`)

Faces like yours, wings like nothing you've seen. The Batfolk sleep all day and see in the dark. Their arm membranes open as they raise
their arms, and folded wings hang on their backs.

Men and women with human faces, hair and face sliders. A Greenlander's skills.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Wolfkin (`KenshiRacesWolfkin`)

They hear you coming a mile off, and they run in packs. Loyal to the bone, once you're one of theirs.

Men and women with human faces, hair and face sliders, and wolf ears. A Greenlander's skills.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Beepbot (`KenshiRacesBeepbot`)

A skeletal robot of ribs, springs and joints. Scrap that walks and talks, more or less.

A subrace of the game's Skeleton: robot health and repairs, no hunger, heavy weapons, turrets and robotics like any skeleton. Goes barefoot.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Katlon (`KenshiRacesKatlon`)

A skeletal robot with a broad, swept-back helmet head, built for something nobody remembers.

A subrace of the game's Skeleton: robot health and repairs, no hunger, heavy weapons, turrets and robotics like any skeleton. Goes barefoot.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Chibot (`KenshiRacesChibot`)

A slim skeletal robot with a woman's figure and looped braids. Her plates take any shade from white to a skeleton's grey, and her braids
take your hair colour.

A subrace of the game's Skeleton: robot health and repairs, no hunger, heavy weapons, turrets and robotics like any skeleton. Goes barefoot.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Catlady (`KenshiRacesCatlady`)

A skeletal robot with cat ears in a long rag dress. Whoever built her had a sense of humour.

A subrace of the game's Skeleton: robot health and repairs, no hunger, heavy weapons, turrets and robotics like any skeleton. Goes barefoot.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Owlkind (`KenshiRacesOwlkind`)

Owl people. She'll see you long before you see her, and she hunts at night. Mind the talons.

Men and women with feathered, beaked heads and taloned hands and feet. A Greenlander's skills.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Shekdom (`KenshiRacesShekdom`)

Red as rust, plated in bone, antlers like a beak thing's ribs. The Shek don't talk about them.

Men and women, a subrace of the game's Shek with the Shek's strength, skills and gear. Their red skin takes the skin tone slider from orange
red to black.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Vulpan (`KenshiRacesVulpan`)

Fox people. Light on their feet and lighter with their fingers. Keep a hand on your purse while you talk.

Men and women with their own heads and tails, red or dusk (black and blue).

- **Better at:** stealth, lockpicking, thieving, assassination (+20%)
- **Worse at:** labouring, farming, weapon, armour and crossbow smithing (-20%)
- **Gear:** barefoot (paws); of head gear only bandanas, hachiganes, goggles, face plates and the skeleton mask, which leave the ears free

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Cheropon (`KenshiRacesCheropon`)

Fox-bats. Ears like sails, wings folded on their backs, and a spaded tail that never stops twitching. They hear a coin drop across town.

Men and women with their own heads, folded bat wings and a tail that wags. A Greenlander's skills.

- **Gear:** barefoot (clawed feet); of head gear only what leaves the ears free, as the Vulpan

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Leviathan (`KenshiRacesLeviathan`)

Shark people. Shark from the neck up, dorsal fin and all, and the men are built like a wall below it. A tribal people of the deep sea,
driven from their ancestral waters by something they will not name, now coming ashore on the northeast coast in crude armour with
primitive spears, and strong enough to stand toe to toe with the United Cities' best.

Men and women with their own shark heads, the men heavily muscled, and a build that still fits under every coat, shirt and pair of
trousers.

- **Better at:** strength, dexterity, toughness, swimming and polearms
- **Worse at:** science, engineering, robotics, weapon, armour and crossbow smithing and cooking
- **Gear:** no hats; no hat fits round a shark's head

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Scavmen (`KenshiRacesScavmen`)

Rat people of the Shun coast. They scavenge the shore and the old ruins, hide from the skin spiders in cellars too small to follow them
into, and mend whatever they drag home.

Men with their own rat heads and a long tail that swings with the hips; the tail may poke through armour. A Greenlander's health.

- **Good at:** dexterity, weapon, armour and crossbow smithing, robotics, field medic, crossbows, turrets and precision shooting
- **Poor at:** strength, toughness and every melee skill, dodge and martial arts
- **Gear:** no hats and no shoes

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Moonfang (`KenshiRacesMoonfang`)

Moonfang hunt in small packs on the Cannibal Plains. Their raids on traders and fishing villages rely on misdirection and pack tactics.
Both sexes are playable, with fitted bodies and animated tails. Moonfang cannot wear headgear or boots.

### Kenshi Races: Inkol (`KenshiRacesInkol`)

Squid people. A tall mantle stands where a head should be, and a fringe of tentacles hangs over the chest.

Men only, with their own squid heads. No hat fits on the mantle. A Greenlander's skills and health.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

### Kenshi Races: Bunnyfolk (`KenshiRacesBunny`)

Bunny people with long ears, on a Greenlander's body or a Scorchlander's.

Men and women, with human faces, every face and body slider, and an Ear colour row for the fur. Only head gear that leaves the ears free.

**Requires** MeitouClient and Kenshi Races. Load it below Kenshi Races.

**Source and issues:** https://github.com/Meitou-Modding-Ecosystem/KenshiRaces

## Character editor

The races are offered at character creation like the game's own. `KenshiRaces/items/races/kenshiraces_editor.xml` keeps only the sliders that
move bones (engine docs/animation.md, the bone scales): Face holds Head size, Head shape and the neck sliders (no face poses: the fitted heads
have none); Body holds Height, Frame, Posture, Shoulder set, Neck position, Leg length, Shoulders, Arm bulk, Hands, Feet and Skin Tone.
Chest, Stomach, Waist, Hips, Legs bulk, Legs shape and the bust sliders are left out: they scale the spine, pelvis, thigh and bust bones
unevenly, which warped the fitted chests, busts and the small of the Leoma's back even with human weights (**Observed** in game, 2026-11-23).
Ranges are the human ones (`data/editor/editor_data_human.xml`).

Races wearing the human head use `kenshiraces_editor_faces.xml`: the same plus the face sliders of the human head's poses (each pose -100 to
100), Chest, and for women Breast size, height and spacing. Their torsos are pulled onto the human's skin and carry its weights, which the
chest and bust sliders were made for; whether they stay clean in game is not yet checked.

The Leoma, the Crevan, the Vulpan, the Cheropon and the Leviathan use `kenshiraces_editor_bust.xml`: `kenshiraces_editor.xml` with Breast size for women (the human range), as
the women's busts ride the female rig's Boob bones (`RaceBody.BustSlider`, internal). Whether it stays clean in game is not yet checked.

Skin-toned races (`RaceBody.SkinTone`; none of Kenshi Races' own now) use `kenshiraces_editor_tinted.xml`: the faces file with a Skin Tone slider of 11 colours, the human tones
(white, 251/219/219, 201/190/180, 137/119/102), then crimson, purple (the middle, so the editor's default), rose, plum, indigo, blue-grey and
ash. A colour multiplies the Greenlander head's bare skin (204, 143, 112), which the body's skin is repainted to, so each is the wanted skin
over that, at most 255 a channel (blue cannot rise above 112). Head and body take the same colour.

The tieflings use `kenshiraces_editor_tiefling.xml`: the Scorchlander's sliders and ranges (the game's `editor_data_sundemon.xml`) with a Skin
Tone slider of 11 colours from red through crimson, magenta, purple (the middle, so the editor's default), violet, indigo, blue and deep blue to
near black (`RaceBody.EditorLimits`, internal). Their body is the game's human body, so a colour multiplies its bare skin (about 204, 143, 112)
the same way and head and body take it together.

The chibot uses `kenshiraces_editor_plates.xml`: `kenshiraces_editor.xml` with a Skin Tone slider over her light plates only
([plate tone](race-import.md#plate-tone)), from white (her own dusty tan, the default, `mid="0"`) through 214/208/204, 172/166/164, 132/128/128
and 104/101/104 to 88/88/92, which turns the plates (about 198/173/146) the Skeleton's dark brownish grey.

The Shekdom use `kenshiraces_editor_reds.xml`: `kenshiraces_editor.xml` (their own heads: no face, hair or torso sliders; their chests ride `Spine1`, so Chest and Neck barely move them) with a Skin Tone
slider over their red skin only ([red tone](race-import.md#red-tone)), from 255/225/190 (an orange red) through white (their own red, the default,
`mid="10"`), 225/170/170, 185/120/120, 140/80/82, 100/55/58 and 62/38/40 to 28/24/26, which turns the skin (about 170/50/45) nearly black;
the bone plates and shorts keep their colour.

## Lore

A subrace's RACE `description`, which the character editor's Race Description panel shows, is the Greenlander's (copied with the
rest of the model race) unless `RaceLore` gives it its own. The Crevan show the Shadow Creed: a secretive, insular flock that
gathers rare artifacts and old texts and carries them across the ocean to the Nest. The midnight Crevan show its keepers, who stay in the
Nest and study the hoard rather than go out for more. The valkyri Crevan show its guards, sworn by ritual to defend the Nest
and bound by a code of honour and chastity. The Scavmen show rat folk who scavenge the coasts of Shun and hide from the
spiders in the ruins. The Leviathan show a tribal people of the deep, driven ashore on the northeast coast by an unknown force.

## Hairstyles

A body imported with [`hair`](race-import.md#hair) carries its hair as a hairstyle (`RaceBody.Hair`, internal): an ATTACHMENT in the hair slot
(`attach slot` 2, the brightness in red, `hair alpha channel` 3, `alpha rejection` 30, `mipmap bias` -2, `specular` 0 like the game's haircuts)
with `<stem>_hair.mesh` and `<stem>_hair.dds` and no head texture, and a COLOR_DATA of its tint. The race lists them as its only `hairs` and
`hair colors`, so generated characters wear it in the model's colour, and the editor's Hair tab offers it or none, tinted by the hair colour,
saturation and brightness sliders. A worn hat hides it like any hair. The chibot's braids are `54-` in tan `0xFFC191` (`55-`); her hair
colour slider runs round the colour wheel (the game's hue), black at brightness 0.

## Holy Nation

The Holy Nation attacks every race on sight as it does Skeletons (`HolyNationHatred`). The game's kill on sight is the DIALOGUE
`19066-Dialogue.mod` "Holy Nation spots skeleton" in its paladins', guards' and priests' packages: target not in combat, not an ally, not caged
or a slave, in talking range; its robot line (DC 79 HAS_ROBOT_LIMBS) attacks (DA 6, `43403-Dialogue.mod`) and goes on to the battle cry
(`19068-Dialogue.mod`). Each pack adds its subraces to the `target race` list of DIALOGUE_LINE `63-` under that root (the first loaded pack adds
the line), which shouts, attacks and battle-cries the same way; `target race` also picks such a member out of the target's squad. Skeleton
subraces are robots (`is robot`) and fall to the game's own line. The line's `score bonus` 3 puts it (7 with the race bonus) over the root's
insult line for Shek and hivers (6), which a Shekdom also matches through the Shek group (engine docs/game/dialogue.md, "Score").

## Recruiting

DIALOGUE `1-KenshiRaces.mod`: the character says "You look like you could use another pair of hands.", the player answers "Join us." and
action 18 (join squad) adds the character to the player's squad.

## Getting the races

Kenshi Races stays a framework: one NPC sells introductions, and the debug menu spawns the races. Code in `KenshiRaces/Introductions/`.

- **Marlo the Far-Walker** (CHARACTER `200-`, squad `201-`, talk `202-`): a Drifter Greenlander in Armoured Rags (`2307-clothes_v1.mod`) and
  an Ashland Hat (`55393-rebirth.mod`), of the Drifters (`51707-rebirth.mod`), in the bar of Black Scratch (TOWN `55656-rebirth.mod`; the bar
  is the home of its "Adventurer Waystation Bar" residents, `44856-rebirth.mod`, else its first bar). Once the town's zone is loaded the mod
  adds his platoon at the bar's first general node (else bar node), holds it in its name (saved, so he is added once) and walks him back
  whenever he stands idle away from it.
- **Introduction**: he tells of his travels beyond the maps and the friends he made there. "Introduce me to one of your friends." leads to a
  race (only those with a subrace loaded: condition 5001, true while a subrace of the race at index `tag` of `Races.Groups` is in the data;
  actions `270-` on, one per race), then a character (only those whose subrace is loaded: condition 5002, true while the RACE whose record
  number is the `tag` is in the data; actions `240-` on, one per subrace); each character choice needs 10,000 cats (DC 2) and no introduction on its way (condition 5000), pays him (DA 8) and
  orders it (effect 5000, value = the character's record number). Three game days later the friend's platoon (squad `300 + number`, added by
  the character's pack, the character alone, Drifters) is added 300 to 500 units from the player's first outpost and sent there; with no outpost the player is told
  once and it waits until there is one. Loaded, it walks to the outpost's centre and offers to join with the [recruit talk](#recruiting).
  The introduction ends when the friend joins, dies or leaves the world; until then Marlo refuses another. Messages tell the player each step.
- **F10 Kenshi Races: spawn race**: the field takes a character's or subrace's name from the [table](#races) (`crabman`, `leomafemale`,
  `leoma female`) and `join` (default: into the selected character's squad, else the first player squad) or `hostile` (alone, as a Dust
  Bandit, `200-gamedata.base`, held where it stands); it spawns at the camera target. A joining character puts on a Standard (quality 40)
  Dustcoat (`3061-gamedata.base`) to show the clothing's fit, and the character editor opens on it as a recruit's edit (race and gender kept).
  A character whose pack is not loaded has no record, so the row names the pack to enable instead of spawning; its help (an empty or
  unknown field) lists only the loaded races.
- The pending introduction is saved in the mod's save data (system `introductions`).

## Testing in game

1. Enable Kenshi Animations (optional), Kenshi Races and the race packs you want, in that order, in the launcher (or `data/mods.cfg`).
2. F10 **Kenshi Races: spawn race** with `leomafemale` spawns her at the camera target in a Dustcoat and opens the editor on her (`crabman
   hostile` spawns a hostile one); the console's `spawn leomafemale` also works (talk to recruit).
3. F10 **Kenshi Races: races** lists every fitted race loaded (the packs' and dependents').
4. New game: the editor's race arrows reach Leoma, Crevan and Crabfolk.
5. Black Scratch's bar: Marlo sells an introduction for 10,000 cats; it arrives at your outpost three game days later.

## Clothing

Armour shares the body's skeleton, so it moves with these bodies, but it is modelled around the human body. The part map hides the skin
under items with `hide parts` (coats, robes, jackets); slimming and the skin conform pull the torso, hips, legs, feet, arms and the front of the crotch onto the human's skin
([race import](race-import.md#slimming), [skin conform](race-import.md#skin-conform)). Shapes far from human (tails, manes, shells, claws) and the
hands still poke through tight armour and gloves.

## What's new

Once a world runs, when the mod is newer than the version the player last saw, the shared What's new window (GutenStructure
docs/whats-new.md) lists each release since from `KenshiRaces/changes.json` (newest first). Its X, Esc or a click outside it closes it and keeps
the version in the hidden setting `SeenVersion`. Each player-facing version bump adds an entry at the top. The core package (`kenshi.races`) shows it for every pack: its list names changes in the race packs too.
