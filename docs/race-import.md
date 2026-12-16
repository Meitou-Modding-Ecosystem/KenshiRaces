# Race import: fitting a body onto the game's skeleton

`tools/RaceImport` turns a rigged `.glb` body (Meshy, Hi3D: the "3ds Max Biped" rig, joints `Bip001 ...`) into a body the game animates with
its own human animations: a skinned Ogre mesh linked to `male_skeleton.skeleton` or `female_skeleton.skeleton`, its DDS textures and a part
map. It reads the rig's skeleton, human body and part map from the game install, so it runs on a machine with Kenshi, never in CI; its output is committed.

## Run it

```powershell
dotnet run --project tools/RaceImport -c Release -- <model.glb> <Kenshi folder> <pack>/items/races kenshiraces_<character> [male|female] [slim] [bust=male|female] [neck=<share>] [headpitch=<degrees>] [wings] [headless] [ears] [earless] [nohair] [hairback] [skintone] [relief=<0-1>] [armfill] [palms] [rigid] [conform] [hips] [platetone] [redtone] [tailtrim] [pulltail] [bulky] [hair] [colour=<high.glb>] [attach=<part.glb>]...
```

- `<Kenshi folder>`: the game folder (`data/` inside it), e.g. `"C:\Program Files (x86)\Steam\steamapps\common\Kenshi"`.
- The stem names the files and must be unique across mods (the game finds files by bare name): `<modfolder lower case>_<race>`.
- `male` / `female`: the rig, default male. A female body is fitted to `female_skeleton` and measured against `human_female.mesh` and
  `FemaleMask_Default.png` (female animations and voice in game, the editor's bust sliders); a male one to `male_skeleton`, `human_male.mesh`
  and `MaleMask_Default.png`.
- `slim`: 0 to 1, default 1 ([Slimming](#slimming)); lower it for a race meant to be bulkier than its clothes.
- `bust=female`: raise the bust to the female human's height on a male fit (a single-gender woman such as the Crab Queen); default the rig's
  own human ([Bust](#bust)).
- `neck=<share>`: the neck's length as a share of the fitted one, default 1 (the Crabman uses 0.7).
- `headpitch=<degrees>`: the head tipped forward (nose down) about its fitted joint at the top of the neck, -45 to 45, default 0; for a head
  whose rest pose holds the face high (the Cheropon use 8).
- `wings`: the arms carry wing membranes ([Wings](#wings)).
- `headless`: replace the model's head with the human head, its face poses and the Greenlander's heads and hair ([Headless](#headless)).
- `ears`: `headless`, keeping the model's ears on the human head ([Ears](#ears)).
- `earless`: `headless`, taking the human head's own ears off, for a body that wears ears of its own on the skull ([Earless](#earless)).
- `nohair`: `headless`, dropping the model's own hair with its head ([Headless](#headless)).
- `hairback`: `nohair`, also clearing what the hair left over the back ([Headless](#headless)).
- `skintone`: the skin takes the editor's skin tone with the human head ([Skin tone](#skin-tone)); writes `<stem>_mask.dds`.
- `relief=<0-1>`: `skintone`, keeping only that share of the skin's muscle definition ([Relief](#relief)).
- `armfill`: arms thinner from side to side than the human's are widened ([Arm fill](#arm-fill)).
- `palms`: turn the hands palm to thigh ([Hands](#hands)); not for claws or pincers.
- `rigid`: keep the model's own shape and weights ([Rigid](#rigid)); for mechanical bodies.
- `conform`: with `rigid`, still slim the body and pull it under the human skin, keeping the model's weights ([Rigid](#rigid)).
- `hips`: with `rigid`, the thigh weights end at the hip ([Hips](#hips)).
- `platetone`: the editor's skin tone tints the body's light, plain plates ([Plate tone](#plate-tone)).
- `redtone`: the editor's skin tone tints the body's red skin ([Red tone](#red-tone)).
- `tailtrim`: drop the fur of a tail riding the pelvis that hugs the flanks beside the hips ([Tail trim](#tail-trim)).
- `bulky`: a heavily muscled body: the skin conform also pulls inner legs below the groin and trapezii ([Bulky](#bulky)).
- `hair`: the model's own hair (braids, buns) becomes a hairstyle of its own, which the editor's hair colour tints ([Hair](#hair)); writes
  `<stem>_hair.mesh` and `<stem>_hair.dds`.
- `colour=<high.glb>`: bake the base colour and metallic-roughness of the model's unrigged high-poly twin onto it ([Colour bake](#colour-bake));
  for Meshy's rigged low poly, which carries only a normal map.
- `attach=<part.glb>`: merge a static part (ears, wings, horns) into the body, placed by `tools/RaceImport/parts/<part>.json`
  ([Attachments](#attachments)); repeat for more parts, at most 4.
- Writes `<stem>.mesh`, `<stem>_d.dds`, `<stem>_n.dds` (only when the model has a normal map) and `<stem>_parts.png`; the log line gives the
  vertex count, scale, bounds, how many vertices fall in hideable parts, the wing membrane's vertices and the face poses.
- Keep the `.glb` outside the repo (tens of MB); commit the four outputs. `.gitignore` lets `KenshiRaces*/items/races/*.mesh` and `*.dds` through; `<pack>` is the race's pack folder ([packages](kenshi-races.md#packages)).
- A dependent mod runs it from a KenshiRaces clone with its own output folder (`<Mod>/items/races`) and stem.
- `tail` and `tailfit` bake a wagging tail and place it on a body ([Tails](#tails)).
- `human` keeps the game's own human body and only adds parts ([Human body](#human-body)).

## Human body

A race that keeps a human body (the tieflings: Scorchlanders with horns) is not fitted: `human` (`HumanImport`, `GameBody`) writes the game's
own body of the rig with parts merged in.

```powershell
dotnet run --project tools/RaceImport -c Release -- human <Kenshi folder> <pack>/items/races <stem> [male|female] [earless] [attach=<part.glb>[@<spec>]]...
```

- The mesh is `human_male.mesh` or `human_female.mesh` unchanged: every vertex, weight and face pose, the head included (its uvs below 0
  take the HEAD record's texture, so the editor's heads and skin tones work as on a human).
- `earless` swaps that head for the [earless](#earless) one (the body's triangles, weights and poses kept), for parts worn as ears.
- Parts are placed as [attachments](#attachments) are; a part with an `option` gets its fold pose.
- Textures are the game's body textures (`<rig>_body_diffuse`, `_normal`, `_normal_skinny`, `_normal_muscular`, `_mask_HI`) widened by a
  strip for the parts (`AtlasLayout.Strip`): 2560 × 2048, the game's 2048² at the left at its own size (the body's uvs scaled by 0.8 across),
  each part in a 512² tile of the right column, top to bottom in `attach` order (at most 4). The normal maps' tiles take the part's normal map
  or a flat one; the mask's are black (no skin tone on the parts). Writes `<stem>.mesh`, `_d`, `_n`, `_n_skinny`, `_n_strong` (BC3),
  `_mask` (BC1) and `_parts.png` (the game's part map widened the same way, the strip no part). About 31 MB a body.
- The tieflings: `human <Kenshi> KenshiRacesTiefling/items/races kenshiraces_tiefling<male|female> <male|female> attach=ramhorns.glb attach=horns.glb`,
  then their tail ([Tails](#tails)).

## Re-import every race

When a change to the tool alters fitted bodies, re-import every body it affects in the same PR, so the committed bodies match the tool:

1. Prove each body's source and options: build the tool from the commit before your change and import each source with the options in
   [kenshi-races.md "Races"](kenshi-races.md#races); its `.mesh` must be byte-identical to the committed one (the tool is deterministic). A body
   that differs was imported by an older tool; diff its vertices to see what else changes (the tiefling man: only the hands, from `palms`'s
   thumb fix) and say so in the PR.
2. Import every proved body with the changed tool. `rigid` bodies skip slimming and the skin conform.
3. Measure the fit before and after: per region (by each vertex's heaviest bone), the share of vertices over 0.15 units outside the human body's
   skin (the nearest point on the human's triangles, outside by the triangle's outward normal). Record the numbers in the section the change
   touches (as in [Skin conform](#skin-conform)).
4. Render the bind pose front and side, before and after, with the human body's outline over it, and check the shapes no clothing covers
   (tails, manes, claws, wing membranes) are unchanged.

## What the model needs

- One skinned mesh whose skin has the Biped joints `Bip001 Pelvis`, `Spine`, `Spine1`, `Spine2`, `Neck`, `Head`, both `Clavicle`, `UpperArm`,
  `Forearm`, `Hand`, `Thigh`, `Calf`, `Foot`, `Toe0`, and `mixamorig:HeadTop_End` above the head, or the same joints by their Mixamo names
  (`mixamorig:Hips`, `Spine`, `LeftArm`, `LeftForeArm`, `LeftUpLeg`, ...), which the import renames to the Biped's (`SourceBody`). Extra joints (fingers, tails, helpers)
  follow their nearest Biped ancestor; one without, which no vertex uses (a stray root bone), follows the pelvis. **Verified** on Leoma, Crevan, Crabman and the Crab Queen (Meshy exports).
- A rig without `mixamorig:HeadTop_End` (the midnight Crevan's) gets one over the head joint at the height and depth of the highest vertex the
  head carries most. **Observed** on the Crevan rigs, which have the joint: the stand-in sits 0.007 m higher and 0.025 m (man) and 0.002 m
  (woman) further back than it, a forward lean under 6 degrees.
- A reduced rig without `Spine1`, the clavicles or `Head` gets them ([reduced rigs](#reduced-rigs)).
- A base colour texture (or `colour=` with a high poly that has one); a metallic-roughness and a normal texture are used when present.
- Any rest pose: T-pose and A-pose both fit (the game's bind pose has the arms down).

## Reduced rigs

Meshy's smaller auto-rig (the Inkol's: pelvis, spine, `Spine2`, neck, arms, legs and fingers) has no `Spine1`, no clavicles and no `Head`,
and weights the whole head to `Neck`. `RigCompletion` adds what it lacks, from the joints it has, when the model is loaded:

- `Spine1` halfway between `Spine` and `Spine2`, and each clavicle 0.7 of the way from `Spine2` to the neck and 0.3 of the way out to its
  upper arm; they carry no vertices.
- `Head` 0.4 of the neck joint's height over `Spine2` above the neck, on the line from `Spine2`. It takes the neck's whole weight above
  it and a share growing from none at the neck joint below it.
- `mixamorig:HeadTop_End` straight over the head joint at the head's highest vertex, so the fit keeps the head's own lean (the Inkol's
  mantle leans back about 30 degrees).

A rig with all of them is left as it is (the committed bodies re-import byte for byte).

## How the fit works

1. Every vertex is skinned into the rest pose the file shows (inverse bind times joint rest transform).
2. Scale: the game's head bone height over the model's head joint above its lowest vertex.
3. Each spine, arm and leg bone is turned so it points from its joint to its child as the game's does, and stretched to the game's length
   (0.6 to 1.6 times).
4. Pelvis, spines, neck and clavicles are fitted as one rigid piece (least squares onto the game's neck, shoulder and hip joints), so the chest
   keeps its shape; per-bone fits shear it where spine and clavicle weights blend. The pelvis and spine joints are left out of that fit: the
   game's pelvis is level with its hips and a Biped export's sits above them, which dropped the chest about a unit.
5. The head lands half way from where the torso carries it to the game's head joint, so its mesh sits below its bone; with `neck` below 1 it
   then moves that share of the way from the carried neck joint. The game's neck rises
   about a unit above its shoulders and these models' barely does: placing the head on the joint stretched their necks to about three times
   their length (**Observed** on the male Leoma, Crabman and the Crab Queen: fitted neck 2.4 units, the models' own 0.8, the game's 1.4).
   The head turns upright only forward and back when its head top leans more than 10 degrees sideways: the rig puts the head top over the
   mesh's highest point, which an asymmetric head pulls off the midline (**Observed**, Kat-Lon: 20.5 degrees, his head tilted in game; every
   other fitted body leans under 4).
6. Feet keep upright and are squashed so the soles land on the ground (paws and crab feet are taller than the game's foot).
7. Each vertex is the weighted sum of its joints' fits; its weights go to the game bones its joints follow, the heaviest four kept (then
   [Human weights](#human-weights) replaces those of the torso).

**Verified**: the C# tool's meshes match the original Python prototype's (positions within 1e-5 units, identical bone weights) on Crabman.

## Slimming

The game's clothing is modelled around the rig's human body, so a body bulkier than it shows through. Around each torso and limb bone (pelvis,
spines, clavicles, upper and lower arms and legs) the tool measures the human body's furthest extent per sixth of the bone and per twelfth of a
turn around it; a fitted vertex beyond that extent plus 0.15 units (1.5 cm of cloth) keeps a fifth of its excess, its correction blended by its
bone weights. The correction fades out between 1.5 and 2.5 times the limit (beyond: an appendage such as a claw, left alone), is zero for a
vertex outside the bone's slices (a tail hanging below the pelvis), and is smoothed over the surface (12 rounds of neighbour averaging, uv
seams welded) so neighbouring vertices move alike. **Observed** (male Leoma): 39% of vertices move, by 1.3 cm on average and 9.5 cm at most.

## Arm fill

With `armfill` (`ArmFill`, after the bust lift, before slimming) each upper arm and forearm is measured per sixth of the bone: the side-to-side
(X) spread of the vertices it carries most, against the human's. Where the arm is narrower, its vertices move away from the slice's middle up
to the human's spread (at most twice), and the middle moves onto the human's (fully from a widening of 1.25), so the skin conform, which pulls
what pokes out of the human arm back, keeps the width; blended by each vertex's weight on the bone, linear between slice centres. Wing
membranes stay. **Observed** (Batfolk man): the arms sat 0.5 to 0.6 units wide against the human's 0.9 to 1.1, their inner side flat
against the flank, and read as squashed from side to side in game; both Batfolk are imported with it.

## Skin conform

Slimming only reaches the human's widest extent per slice, so legs, hips, arms and a bulky waist still poked through trousers, skirts, coats,
sleeves and boots. After slimming, each vertex is pulled onto the human body's skin itself (the nearest point on the triangles round its six
nearest human vertices; the human's skinned triangles only): a vertex outside the skin by more than 0.05 units (5 mm of cloth) moves by its
excess, fully up to 1.0 units out and fading to nothing at 1.6 (beyond: a claw, a tail, left alone). Which skin, and how much of the pull:

- Carried more by one side's clavicle, upper arm and forearm than by the torso: that arm's skin only (the human vertices carried by its
  clavicle, upper arm, forearm or hand), scaled by its weight on those arm bones. With the whole skin, the inside of a hanging arm went to
  the flank beside it.
- Below the pelvis joint within 0.6 units of the middle line: in front of the pelvis joint, the human's pelvis skin only (its vertices carried by
  `Pelvis` or `Spine`), scaled by its torso weight; behind it, it stays. Its nearest skin is an inner thigh, and pulling onto that turned the
  male Crevan's crotch feathers inside out (**Observed**); left alone, the Wolfkin woman's groin tuft stood 0.85 units out of her trousers.
- Any other vertex: the whole skin, scaled by its weight on the pelvis, spines, bust bones, thighs, calves, feet and toes.

The hands and head stay. Tails and the vertices near them, and wing membranes, are spared as in slimming. Three passes, each smoothed (three
rounds, uv seams welded) and the next taking up what smoothing undid.

**Observed** (share of a region's vertices over 0.15 units outside the human skin, torso and legs only → with the arms and groin): Wolfkin
woman upper arms and shoulders 59 → 1%, forearms 46 → 1%, groin front 88 → 7%; Wolfkin man upper arms 49 → 3%; Crevan man upper arms
87 → 22%; Owlkind man upper arms 53 → 9%, groin front 86 → 5%. The torso pull alone (before → after): Leoma male legs 45 → 13%, feet 30 → 0%; Crevan
male hips 25 → 2%; Crab Queen hips 19 → 1%. What stays outside is tails, the manes and neck plumage, the hands and the claws.

## Bulky

With `bulky` (`SkinPull.Bulky`) the skin conform pulls three more things, for a body far heavier than the human:

- Below the groin (over 2 units below the pelvis joint, where the human's legs part) a vertex within 0.6 of the middle line is an inner leg:
  pulled onto the skin of the leg carrying it more (that thigh's, calf's, foot's and toe's human vertices) by its weight on that leg. Above,
  the crotch rule stays.
- A vertex carried more by an arm than the torso and at least half of that by the clavicle (a trapezius rising to the neck) is pulled onto the
  whole skin by its torso and arm weight: the arm's skin has no neck, so it stayed out of reach.
- The neck's weight counts with the torso's.

**Observed** (leviathanmale, share of a region's vertices over 0.15 units outside the human skin, without → with): thighs 18 → 3%, calves
33 → 4%, feet 32 → 9%, shoulders 60 → 51% (over 0.3 units: 45 → 30%), chest 34 → 28%. His thick muscled legs stand within 0.6 of the middle
line down to the ankles (the human's inner leg is 0.6 to 0.7 out), so the crotch rule left his inner legs alone. leviathanfemale
(against the female human): thighs 22 → 5%, calves 14 → 1%, feet 16 → 5%, shoulders 43 → 31%. What stays out is his shark
head, which rides the head bone, and the hands.

## Bust

Every body's bust (a man's chest) is raised to its rig's human's, or the female human's with `bust=female` (**Observed**: the Leoma and
Crevan women sat theirs 2.0 and 1.75 units lower, the male Leoma 1.0, the Crab Queen 1.5 below the female human's, under the clothing's chest
and the part map's bust). The bust is the middle of the quarter-unit slice, between `Spine1` and the shoulders and 0.3 to 1.8 units beside
the middle line, whose frontmost vertex is furthest forward; its top is the bottom of the first slice above whose front is back halfway to
the collar's. The front of the torso from 0.8 below the bust to its top (at least 0.2 above) rises by the whole difference, so the bust keeps
its shape. Below, the rise falls off by a smoothstep over twice the lift (at least 1.5 units); above, almost linearly up to 0.4 above the
clavicles' joint (at least 1.4 times the lift), so the upper chest is squashed evenly and the bust's top slopes down from the collar. The rise
is scaled by the vertex's torso-bone weight and a smoothstep from the spine's depth (0) to the bust's (1), so the back, arms and legs stay.
The model's vertices whose heaviest bone is the pelvis, `Spine` or a thigh don't count for its bust (**Observed**, tiefling man: his sash at
the waist read as a bust 1.5 units low and his chest rose that far into his shoulders; no other body's lift changed).
**Observed**: a narrow Gaussian folded the chest above a 2-unit lift and stretched the bust into a cone; a smoothstep fade reaching into the
neck (whose vertices ride the head) left a ledge above the bust. Then slimming runs.

## Human weights

The editor's body sliders scale the game's bones (engine docs/animation.md "Body shape sliders"): Chest scales `Spine2`, Stomach and Waist
`Spine1`, Neck `Neck`, the bust sliders the female rig's `L Boob` and `R Boob`. **Observed** (all four Meshy Leoma and Crevan bodies): the
models' weights leave `Spine2` and `Neck` empty, carrying the chest on `Spine1` and the clavicles and the neck on the head, so Stomach and
Waist dragged the chest and Chest did nothing; the Leoma tails are bound to a thigh or a toe. On the surface with uv seams
welded:

1. Tails (before slimming): a vertex carried by a leg bone, behind depth -0.6, over 0.8 units from every human vertex and over 1.5 units from every
   foot and toe joint (a heel's talon is no tail: the Owlkind man's stretched behind his walk), goes to `Bip01 Pelvis`; so do its neighbours carried by
   the same bone, behind -0.6, over 0.3 units from the human and away from the feet (the tail's root). Slimming leaves the tail alone and
   fades out within 1.5 units of it, so the back is not pulled in around the tail's root (**Observed**, male Leoma: a notch above the tail).
2. After the skin conform, each vertex carried by the pelvis, spines, neck, clavicles, upper arms, thighs or the bust bones, or by the head below the game's head
   joint, blends to the human's weights there (the six nearest human torso, neck, head, upper-limb vertices' weights by inverse distance):
   fully within 0.5 units of the human, not at all beyond 1.2. A limb vertex takes only its own limb's weights and the torso's next to it
   (an arm: `Spine1`, `Spine2`, `Neck`; a leg: `Pelvis`, `Spine`), a torso vertex the torso's and the limbs' upper bones', never a forearm's
   or calf's. **Observed** (Crab Queen, arms hanging by her hips): taking the nearest human weights of any bone gave the arms pelvis and
   thigh weights and the hips forearm weights, so walking stretched webs between arms, hips and legs.
3. The changed vertices and two rings around them are smoothed: four rounds, each halfway to the neighbours' mean.

A tail rigged as its own chain under the pelvis (extra joints whose nearest Biped ancestor is `Pelvis`) is a tail too: each vertex carried over
half by those joints is spared slimming and the skin conform like a moved tail, and goes back to `Bip01 Pelvis` alone after smoothing.
**Observed** (vulpanmale, chain `Bone_014`, `013`, `012` under `Bip001 Pelvis`): without it 72 tail vertices took up to 6% thigh weight from the
human weights' smoothing, so the tail would bend with the legs.

The bones (`L Boob` 28, `R Boob` 29) and the female rig's other handles differ from the male's (`R Clavicle` 23 against 25; the male has
`Bip01 Jaw`), so meshes are always written against their own rig's handles.

## Part map

The race's `part map male`/`female` PNG marks which body part each vertex belongs to; worn items' `hide parts` stop drawing those parts
(engine docs/characters.md "Hidden body parts"). The tool gives each fitted vertex the part of the nearest human body vertex carried by
the same bone, read from the rig's part map at that vertex's uv, and writes it at the fitted vertex's own uv (1024 × 1024,
other texels transparent). Each human part is first grown by 0.8 units (a vertex without a part takes that of the nearest marked vertex
carried by the same bone within that distance), since a bulkier body clips over a wider band. A fitted vertex more than 0.1 above every
human vertex of its part within 0.5 across takes none: a ruff or throat carried by the chest's bone stays shown, where coats open at the
collar (**Observed**, Cheropon in a Dustcoat: the hidden throat left a hole in the collar's V; the human's chest part ends 15.65 up at the
front middle, theirs reached 16.28). On the male rig the front inside a coat's open V stays shown too: from 1 below that top at the
middle, the V 0.6 wide either side at the top (`HumanRig.CollarV`), as the Dustcoat's lapels cross about 1 below it and the hidden chest
showed the coat's dark lining in the V (**Observed**, Cheropon man). The female rig has none: her coats close at her chest part's top, and
the V let the Cheropon woman's fur through the female Dustcoat's bodice. Growing across bones gave the hanging
forearms and hands the hip band, which jackets hide (**Observed**, Owlkind woman: holes at the elbows under a jacket).

**Observed** (`MaleMask_Default.png`, 256², sampled at `human_male.mesh` uvs as the game samples them): 642 of 15,504 vertices have a part:
red the upper chest and shoulder tops, white bands round the upper arms, green the belly front. `hide parts` in the base data (rebirth.mod):
Drifter's and Padded Leather Jacket 1, Sleeveless Longcoat and Dustcoat 2, Longcoat and Dustcoat 3, Ninja Gi and Rags 4, robes 5, plate
jackets, skin suits and Crab Armour 7; Holy Servant Rags, Monk Pants and hoods 0. Items with 0 hide nothing; slimming covers those.
**Observed** (`FemaleMask_Default.png` at `human_female.mesh` uvs): red the bust (1,102 vertices), white the upper-arm bands (560), green the
belly (250).

With `human`, each head part's tile of the strip is painted yellow the same way, and `_parts_bare.png` is the map before it.

## Hands

The fit turns each bone onto the game's direction but keeps its twist, so a model whose palms face forward or down in its rest pose keeps
them so (the wolves' paws faced forward). The game's hands hang palm to thigh, their breadth running front to back (**Verified** on
`human_male.mesh` and `human_female.mesh`); the skeleton has no finger bones, so a hand is one rigid shape on `Bip01 L Hand` / `R Hand`. With
`palms` each hand is turned about its forearm so the breadth of the vertices it carries (fingers included) runs front to back, the forearm taking
half the turn so neither wrist nor elbow wrings; a turn under about 30 degrees, or a hand without a clear palm, is left alone. With `palms` a
helper joint hung off the forearm in its last quarter (Meshy's thumb) follows the hand, so the thumb turns with it in the fit and in play. The
log line gives the turns and the count of such wrist joints. Crab claws are pincers, not palms: leave the option off for them.

## Wings

Meshy binds an arm wing's membrane to helper bones and the spine, which pins it to fixed points as the arm moves. With `wings`, before the
fit (`WingRig`), every vertex past an arm's shoulder (its side of the upper arm joint, above the `Spine` joint) is bound by its place along the
arm instead: the upper arm, the forearm or the hand, blended over 15% of the forearm's length either side of the elbow and the wrist, the
hand's segment reaching 0.8 forearms past the wrist for wing tips. The membrane is what hangs below the arm further than 0.7 times the reach of
the arm's skin above it at that point (measured in eight stretches along the arm).

After the fit (`WingSpread`) each membrane vertex shares its weight between its arm bones and `Bip01 Spine2`, so the membrane spans arm and
flank like a bat's: it opens as the arm rises or reaches and closes as it falls. The model shows the wing spread (arms out), the game's bind
pose has the arms down, so the vertex is placed where that blend takes it back to the model's spread wing when the game turns each arm bone
back to the model's direction. Of the blends (0 to 1 on the arm, in hundredths) each vertex takes the one that places it nearest the arm's bones, then is drawn
within 0.25 units of them: a lowered arm hides its folded membrane inside itself, and the spread wing comes back within that much of the
model's. The membrane's weights are kept through the human weights' copy, and the skin conforms leave it alone. Kenshi's skeleton has no wing
bones, so the wings move only with the arms.

In the part map the membrane up to the wrist is white (the upper-arm bands), which every sleeved item hides (jackets, coats, robes, plate
jackets, skin suits); a membrane needs no hide part of its own. Past the wrist it keeps its nearest human part (hands show).

The model's membrane must hang from the arm alone: one joined to the torso (batman-rigged's reaches the lats) keeps that part on the body.

## Headless

With `headless` the body wears the game's human head (`HumanHead`, `HeadGraft`): the vertices of the rig's human body whose uv lies below 0,
which the body shader colours from the HEAD record's texture at uv + (0, 1) (engine docs/characters.md "Shading, poses and LOD"), with their
triangles, weights and the mesh's face poses (target 1, written to the fitted mesh with offsets only, as the game's bodies store them; 23 on
`human_male.mesh`, 29 on `human_female.mesh`). After the fit:

1. The fitted vertices within 0.8 units of the head's open neck rim (the lowest loop of open edges; the eye sockets are open too) (more than a fitted triangle) move 0.05 under the closest point of the
   human's skin and take its weights there (barycentric), so the body's neck runs into the human's along the rim with no gap.
2. The other fitted vertices whose nearest human vertex is the head's are dropped with their triangles; what the cut leaves open lies under
   the head's skin.
3. The head is appended. Its vertices are left out of the part map.

With `nohair` the model's hair goes too: the hair triangles ([Skin tone](#skin-tone) sorts them) reached from the dropped head's through
other hair triangles, so long hair hanging down the back leaves with the head; a vertex another triangle keeps stays.

Hair holes: Meshy fuses long hair to the body as one shell with no skin under it, so dropping it opens the upper back and shoulders
(**Observed**, tiefling woman: one open loop of 95 edges from y 12.3 to 17.3, see-through in game). `HairHolePatch` closes them with the human's
own skin. It takes the human triangles on the torso, neck, clavicle and upper-arm bones that are bare: no body triangle lies within 0.25 of a
corner or of the centre. Only bare regions that reach within 0.85 of one of the body's open edges count, so skin under a fuller body is not
copied. They grow 3 rings into triangles the body covers from outside, sit 0.04 under the human's skin with its normals and weights, and take
one skin texel of the body's texture, which the skin-tone mask covers. The body's skin is drawn over them where they overlap. The import log
counts them ("triangles patched under the hair"); without `nohair` the import is unchanged. Without `hairback` a bare triangle also needs no body
within 0.75 inside the skin along its normal (tested every 0.25): the body sunk into a groove under it is not a hole (**Observed**, tiefling
man: a patch strip showed over his spine's groove).

With `hairback` (implies `nohair`; for a model whose hair hung down the back over a garment) the jagged strands, shards and garment back the
hair leaves around the hole are cleared too (**Observed**, tiefling woman: dark fragments over the patch in game). The model's triangles that
are not skin, hang from the upper spine, neck, clavicle or upper-arm bones (each vertex's heaviest) and lie within 0.5 of a patch triangle
facing backward (normal z below -0.3) are dropped. The patch is then found again around the wider hole and grows one ring more on the spine,
clavicle and upper-arm bones whether or not the body covers it, so it meets the waistband and sleeves with no gap. The log counts the dropped
triangles ("strays over them dropped"). It is not the default: a model whose back skin is shaded grey (the tiefling man's) would lose it.

The race then keeps the Greenlander's heads, hair and random faces and uses the face editor limits ([kenshi-races.md](kenshi-races.md#character-editor)).
The head's skin is the HEAD texture's and the body's the model's, so their tones differ at the rim unless the body is imported `skintone`.

## Ears

With `ears` the model's own ears stay (`HeadEars`): on each side, the dropped head vertices from the skull's highest point down 0.35 of the
head's height and within half that across, joined to that point through the model's surface. Their base's middle is mapped from the model's
skull (its other dropped vertices' box) to the human head's box, snapped to the head's nearest vertex and moved 0.1 inside it, and the ear is
scaled 1.4 about it, so it stands out of the skull and the hair; every ear vertex is carried by `Bip01 Head` alone. Ears fused with the
model's hair bring some of it along; hats clip them. A separate ears model is an [attachment](#attachments) instead.

## Earless

With `earless` the human head loses its ears before the graft (`HumanEars`). The game's ears are fused to the head's skin, with no uv island
or bone of their own, but meshed far finer than the skull around them: on each side the ear is the vertices reached from the head's
outermost vertex through edges shorter than 0.044 of the head's height, staying more than 0.2 of it out from the head's middle.
**Observed** (`human_male.mesh`, `human_female.mesh`): that is each whole ear and nothing else, 84 (male) or 91 (female) triangles per side
with one root loop; no face pose is an ear pose, and only `wide_cheekbones` and `narrow_cheekbones` move ear vertices (at most 0.03).

The ear's triangles go. Root vertices standing more than 0.02 out of the skull beside them (the mean of their neighbours outside the ear)
are pulled in to that, since the ear's back meets the skull along long edges. A fan of new triangles to the loop's middle closes the
hole, all of one uv, the head's under the lowest root vertex (bare skin below the lobe), so the patch shows the head's skin tone and none
of the painted ear. Its corners take the weights and face-pose offsets of the root vertices they sit on (the middle their mean), so the
face sliders move it with the skin around it. The graft then sinks the body's neck under this earless head, not under the ear that is gone.
The head's other vertices, triangles and poses are kept; the count of face poses is unchanged.

## Attachments

`attach=<part.glb>` merges a static (unskinned) model into the fitted body after the head graft (`Attachment`, `Attachments`). Its spec is
`tools/RaceImport/parts/<the file's stem>.json`, or with `attach=<part.glb>@<spec>` `parts/<spec>.json` (the same model placed
another way on another race):

| Field | Meaning |
| --- | --- |
| `bones` | Bones it rides, top to bottom: a vertex between two joints by height is weighted between them, above or below them wholly on the end one |
| `height` | The whole model's height once placed, game units |
| `split` | Two mirrored pieces split at X = 0 (default true); each is placed as the right one and mirrored for the left |
| `anchor` | The point of each piece placed: shares of its bounds, X inner (0) to outer (1), Y bottom to top, Z back to front |
| `relativeTo` | `HeadTop` (highest vertex carried most by `Bip01 Head`, centred) or a bone's joint (its X taken as 0) |
| `at` | The anchor's place from `relativeTo`: outward, up, forward |
| `roll`, `pitch`, `yaw` | Degrees about the anchor, in that order: top outward, top back, outer edge back |
| `behind` | Each piece moved front to back until its nearest point is this far behind the body vertices `bones` carry (overrides `at`'s Z) |
| `option` | The option the part is one choice of (e.g. `horns`): the mesh gets a pose `<option>_<n>_off` (n counting that option's parts from 1 in `attach` order) folding the part onto its bone's joint; the race shows one choice (kenshi-races.md [options](kenshi-races.md#options)). Such a part rides one bone |

A double-sided material's triangles are doubled facing back (the game culls back faces). The part's vertices are no body part in the
[part map](#part-map) (clothing never hides them), except a part on `Bip01 Head` (ears, horns): its vertices that `Bip01 Head` carries most
are painted yellow (0xFFFF00, `hide parts` bit 0x10), which Kenshi Races sets on every hat (kenshi-races.md
[head parts under hats](kenshi-races.md#head-parts-under-hats)), and the map without them is written beside it as `_parts_bare.png`. They have
no source vertex (-1, like the head's). The body texture becomes an atlas
twice as wide ([Textures](#textures)): the body's uvs (not the head's) move into its left half, each part's into a 1024² tile of the right
half, two by two in `attach` order. Parts: `wolfears` (on `Bip01 Head`, at the top sides of the skull, rolled out 15°; hair may clip them),
`horns` (the tieflings' short horns on `Bip01 Head`, rooted in the scalp's top sides from their inner end, rolled out 25° and tipped back 10°;
option `horns`), `ramhorns` (`ram horns 1.glb`, the tieflings' ram horns, placed as the reference `ram horns 2 example.glb`: 1.55 tall, each
spiral facing forward, rolled 19° in, tipped 37.4° back and yawed 11.8° forward (the reference's rotation), its inner end 0.4 out and 0.65
below the head's top, so the root sits in the skull's top side and the coil curls out past the temple; option `horns`) and `batwings` (folded, from the shoulder blades to the knees, 9 units tall, `Spine2` down to `Pelvis`, tipped back 10° and yawed 15° so
they hang flat over the back, 0.05 behind it: further out they read as a gap in game). `cheroponwings` places `batwings.glb` on the
Cheropon: anchored at each wing's front top corner (0.88 up, the front), which sits 3.02 above `Spine2` (about the shoulder tops, 1.1
higher than the Batfolk's), tipped 10° forward (the Batfolk's turned 20° about that corner: the tops forward, the tips back).

## Skin tone

The body shader multiplies the colour texture by the editor's `Skin Tone` colour where the race's `body mask` (red) and the HEAD's `mask map`
say skin (engine docs/characters.md "Shading, poses and LOD"). With `skintone` (`TextureClasses`, `SkinTone`):

1. Each triangle is sorted by its texels in the base colour (512², mean over the triangle): skin when its mean chroma (largest channel less
   smallest) is at least 0.07, else hair when its mean largest channel is at least 0.4, else other (clothing, hooves). **Observed**
   (tiefling-female.glb): skin and horns 0.10 to 0.13 chroma, the top and shorts 0.03 to 0.06, the hair below 0.03 and 0.45 to 0.8 light.
2. The skin triangles' texels (grown 4 px at 2048²) are repainted to the Greenlander heads' bare skin (`SkinTone.HumanSkin`) times their luma
   over the skin's median luma, keeping the model's shading.
3. `<stem>_mask.dds` (1024², BC1) is white over the final mesh's triangles whose three vertices came from skin (uv 0 to 1 only; the head takes
   its HEAD's mask), grown a texel; drawn at the final uvs, so with [attachments](#attachments) the skin lies in its left half and the parts
   stay black.

Head and body then share one base colour and one multiplier, so every slider position tints them alike. The race takes the mask with
`RaceBody.SkinTone` and the editor limits `kenshiraces_editor_tinted.xml` ([kenshi-races.md](kenshi-races.md#character-editor)).

## Relief

With `relief=<share>` (`Relief`) the skin keeps only that share of its muscle definition (**Observed**, tiefling man: abs, pecs and arm
muscles painted into his texture and normal map read as overly muscular in game; imported at 0.4). In step 2 of [Skin tone](#skin-tone) each
skin texel's luma becomes the mean luma of the skin in the 97 px square round it (at 2048²) plus the share of its difference from that mean, so
the broad shading stays and the fine detail fades. The normal map's X and Y move towards flat (128) by the share.

## Rigid

With `rigid` the fitted body skips slimming, the skin conform, the tail move and the human weights: every vertex keeps the weights of its
model's joints (each on the game bone its joint follows) and its fitted place. **Observed** (beepbot, a skeletal robot with an open rib cage on
a spring spine): the human weights gave the ribs clavicle and upper-arm weights, so an arm swung across the chest (`kr_charged_slash`) drew
the rib cage into a sheet; with `rigid` ribs and joints stay solid. The editor's Chest and Neck sliders do nothing on such a body (Meshy
leaves `Spine2` and `Neck` without vertices, [Human weights](#human-weights)), and clothing fits only as far as the body sits inside the
human's.

With `rigid conform` the body is still slimmed and [skin-conformed](#skin-conform), its own weights kept, with two changes for a shell that
does not bend with the human's skin as the clothing does: each pulled vertex ends 0.1 units under the human skin instead of 0.05 outside it
(a vertex less deep moves in too), and the torso pull also counts the neck's and clavicles' weights, so only the upper arms and forearms make a
vertex an arm's. **Observed** (chibot, a robot with a protruding chest plate and back plates; torso vertices more than 0.15 units outside the
human skin, front / back): 84 / 130 → 2 / 61, the chest at most 0.92 → 0.54 out; the plate poked through a Dustcoat in game.

## Hips

With `rigid hips` (`HipWeights`) each vertex's thigh weight is capped by its height over the hip joints: kept whole up to 0.5 units under them,
none from 0.75 over them, linear between; the cut goes to the pelvis. A tail or wing membrane is left alone. **Observed** (human bodies, front of
the belly): the man's thigh weights end 0.05 over the joints and the woman's 0.55. **Observed** (Shekdom, Meshy rig): the thighs carried the belly
up to 3 units over the joints (half their weight 1.5 over), so `kr_mounted_crossbow`'s deep crouch dragged the belly down after them and pinched
the waist; with `hips` it keeps its depth.

## Plate tone

With `platetone` (`PlateTone`) the tool writes `<stem>_mask.dds` (1024², BC1) from the base colour without repainting it: a texel's score is its
luma less 0.6 times its saturation beyond 0.25, white at 0.46 and up, black at 0.32 and down, smoothstepped between, so light plain plates take
the editor's skin tone and dark joints, rust and lights keep their colour. **Observed** (chibot texture): plate texels median saturation 0.27,
rust 0.48; 22% of the mask at least half white. The race takes the mask and `kenshiraces_editor_plates.xml`
([kenshi-races.md](kenshi-races.md#character-editor)).

## Red tone

With `redtone` (`RedTone`) the tool writes `<stem>_mask.dds` the same way over red skin: a texel's weight is how red its hue is (full within
15° of red, none beyond 25°) times how saturated it is (none at 0.3 and down, full at 0.45 and up), each smoothstepped, so the skin, face
included, takes the editor's skin tone and tan plates, cloth and dark texels keep their colour. **Observed** (Shekdom texture): skin texels at
0 to 15° with median saturation 0.79, plates and shorts at 25 to 35°; 34% of the mask at least half white. The race takes the mask and
`kenshiraces_editor_reds.xml` ([kenshi-races.md](kenshi-races.md#character-editor)).

## Hair

The game's hair colour sliders (`Hair Colour` hue, `Hair Saturation`, `Hair Brightness`) tint only a hairstyle ATTACHMENT, never the body (engine
`CharacterContent.HairMaterial`). With `hair` (`HairSplit`) the model's triangles carried at least half by its head joint that stand more than
0.5 head heights (head joint to the model's top) sideways of the head joint seed the hair, which grows along welded vertices into head
triangles more than 0.35 sideways and 0.12 behind the head joint. The body keeps the rest, its openings fanned closed; the hair is its own mesh
on the same skeleton with the model's weights. **Observed** (chibot): the skull reaches 0.43 head heights sideways, the looped braids 1.07; 459
of 4,500 triangles split off, the head closed again (no open edges).

The game draws a hairstyle as one texture channel times the hair colour, cut out by another (`hair diffuse channel`, `hair alpha channel`). So
`<stem>_hair.dds` (1024², BC1) holds each base colour texel's brightness along the hair's tint (its projection onto it, at most 1) in every
colour channel with an opaque alpha, and the log gives the tint (`0xRRGGBB`: the hair's mean base colour, scaled to a brightest channel of
1). That tint as the race's hair colour gives back the model's look ([kenshi-races.md](kenshi-races.md#hairstyles)).

## Colour bake

Meshy's rigged low poly carries only a normal map baked from its original; the original (unrigged, hundreds of thousands of triangles) has the
base colour and metallic-roughness. With `colour=<high.glb>` the import bakes them onto the low poly before the fit: every triangle mesh of the
high poly, placed by its nodes and moved so its bounds' centre meets the low poly's; each 2048² texel the low poly's uvs cover (each uv triangle
reaching 2% past its edges, so seams take colour on both sides) takes the high-poly vertex nearest its surface point, less 0.01 units per unit of
cosine its normal agrees with the texel's, and that vertex's uv's pixel; uncovered texels take their nearest covered neighbour's. The low poly's
own normal map is kept. The log gives the median gap to the chosen vertices. **Observed** (vulpanmale, 548k-triangle twin): same frame and shape
after the centring, median gap 2.9 mm.

## Tail trim

A tail rigged under the hips rides the pelvis alone ([Human weights](#human-weights)), and fur tufts at its root that wrap around the hips
poke through coats and skirts at the flanks. With `tailtrim` (`TailTrim`), after the conform, every triangle with a tail vertex more than 0.5
units from the middle line, above 2.9 under the pelvis joint (about the bottom of the seat) and within 0.6 of a body vertex is dropped; the
tail behind the spine and below the seat stays. The log gives the triangles trimmed. **Observed** (vulpanfemale): 101 triangles, the tufts
on her flanks only.

The flank fur is found before the skin conform, which spares the vertices near a tail: so the hips under the dropped tufts are pulled onto the
skin too. Dropping leaves the body open where the fur covered it (the models have no skin under their tufts). With `pulltail` (instead of
`tailtrim`) the model's own tail is not spared at all: it is pulled onto the skin like the body, so nothing is dropped. For a body that
wears a separate wagging tail ([tails](kenshi-races.md#tails)) and whose own is only fur at the seat. **Observed** (cheroponfemale):
`tailtrim` (208 triangles) and dropping the whole tail (375) both left holes in her flanks without a coat, and `tailtrim` left tufts
behind her seat in the Dustcoat; with `pulltail` the body is closed (no open edge) and in the Dustcoat only the hands hang outside.

## Tails

A tail the game's skeleton has no bones for, wagged by a code mod ([kenshi-races.md](kenshi-races.md#tails)). Two commands:

```powershell
dotnet run --project tools/RaceImport -c Release -- tail <tail.glb> <pack>/items/races <stem> [length=<units>] [steps=<n>] [bend=<degrees>]
dotnet run --project tools/RaceImport -c Release -- tailfit <body.mesh> <Kenshi folder> male|female [lift=<units>] [inset=<units>]
```

- `tail` (`TailBake`): the model is a rigged `.glb` whose root joint is the tail's base and whose longest chain of joints runs down it to the
  tip (joints off the chain ride their nearest ancestor on it). It writes `steps` (default 9) static meshes `<stem>_0.mesh` to
  `<stem>_<steps - 1>.mesh` and the base colour as `<stem>_d.dds` (BC1, square). Pose 0 curls fully to one side, the last fully to the other:
  every chain joint after the root turns an equal share of `bend` (default 30 degrees) about the forward axis through it. Each mesh's origin
  is the root joint, scaled so the tail hangs `length` (default 6.5) units below it, in the model's axes (Y up, +Z forward, which the body
  keeps). The log gives the vertices, the chain's length and the scale.
- `tailfit` (`TailFit`): where the tail hangs on a fitted body. The base is on the middle of the back (vertices within 0.35 of the middle line
  and 0.25 of the height), `lift` (default 0.6) above `Bip01 Pelvis`, sunk `inset` (default 0.2) under the back's surface so the root's cap is
  buried. It logs the base and the offset and rotation in the bone's frame to copy into the race's `RaceTail`.
- The Cheropon: `tail "spade tail.glb" KenshiRacesCheropon/items/races kenshiraces_cheropontail`, then `tailfit` on each body
  (male offset `(0.600, 0.045, 1.098)`, female `(0.600, 0.045, 1.120)`, both rotation `(-0.70711, -0.70711, 0, 0)`).
- The tieflings: the same model into `KenshiRacesTiefling/items/races kenshiraces_tieflingtail`, then `tailfit` on each human body (male
  offset `(0.600, 0.045, 0.994)`, female `(0.600, 0.045, 0.861)`, the same rotation).

## Textures

- `_d`: base colour, alpha = gloss = (255 - roughness) / 2 (roughness 200 without a map); 2048², BC3 with mips; with
  [attachments](#attachments) 4096 × 2048, the parts in the right half; a [human body](#human-body)'s 2560 × 2048, the parts in a strip at
  the right.
- `_n`: the game's character layout, X in alpha and Y in green, Y flipped from glTF's +Y up; red and blue 0.
