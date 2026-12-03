# Publishing to the Steam Workshop

Each package of this repo ([packages](kenshi-races.md#packages)) is its own Workshop item, so players subscribe to the races they want:

| Item | `$Mod` (folder) | `$Slug` (tag prefix) | Required items on Steam |
| --- | --- | --- | --- |
| Kenshi Animations | `KenshiAnimations` | `kenshi-animations` | none |
| Kenshi Races | `KenshiRaces` | `kenshi-races` | none (Kenshi Animations is optional) |
| Each race pack, e.g. Kenshi Races: Leoma | `KenshiRacesLeoma` | `kenshi-races-leoma` | Kenshi Races |

Every race pack in `packages.json` follows the Leoma row (`folder` and `slug`). Every pack needs Kenshi Races: the loader
refuses a pack without it, and Marlo comes with Kenshi Races. Kenshi Animations adds its extra clips to the races when it is installed; leave it
off the required items.

You create each item once, by hand, from its release ZIP, in the table's order (a pack's required items must exist first). After that,
[Workshop Watcher](https://github.com/TheIvoryDisaster/GutenStructure/blob/main/docs/workshop-watcher.md) on your Windows PC uploads each new
release of each package to its own item. All steps run in **Windows PowerShell** on your PC, signed in to the Steam account that will own the
items.

## Values

Set these once per PowerShell window:

```powershell
$Repo = "Meitou-Modding-Ecosystem/KenshiRaces"
$Work = "$HOME\Downloads\KenshiRaces-Workshop"
$Watcher = "$env:LOCALAPPDATA\WorkshopWatcher\WorkshopWatcher.ps1"
$SteamUser = "your Steam account name"
```

Set these for each package, from its row of the table or `packages.json`:

```powershell
$Mod = "KenshiAnimations"
$Slug = "kenshi-animations"
```

`$Version` is that package's newest release. Each package has its own version (`version` in `$Mod\meitou.json`); this reads it from GitHub:

```powershell
$Tag = (Invoke-RestMethod "https://api.github.com/repos/$Repo/releases?per_page=100" | ForEach-Object { $_ } |
    Where-Object { -not $_.prerelease -and $_.tag_name -like "$Slug-v*" } | Select-Object -First 1).tag_name
$Version = $Tag.Substring("$Slug-v".Length)
$Version
```

It must print a version such as `0.21.0`. A package's release tag is `$Slug-v$Version` and its ZIP is `$Mod-$Version.zip`. The
`<slug>-beta` and `<slug>-<version>-beta.<commit>` prereleases are for testers and never go to the Workshop.

## 1. Release

1. Merge `beta` into `main`, then open and merge a PR from `main` into `release` ([Branches](../README.md#branches)).
2. Wait for the Release workflow on `release`. It releases every package whose `meitou.json` version has no release yet: tag
   `<slug>-v<version>`, assets `<Mod>-<version>.zip` and `<Mod>-<version>.zip.sha256`. A package whose version did not move releases
   nothing. If the run fails before tagging a package, `powershell -ExecutionPolicy Bypass -File tools\Tag-Release.ps1 -Slug $Slug` pushes its
   tag by hand (`-DryRun` only prints the commands).

## 2. Install Workshop Watcher and sign in to Steam

Follow [Install](https://github.com/TheIvoryDisaster/GutenStructure/blob/main/docs/workshop-watcher.md#install) in the Workshop Watcher guide.
When it asks `Add a mod to watch now?`, answer `n`: the items don't exist yet.

If Workshop Watcher is already installed, replace its script with the current one, which picks each item's release by its ZIP name (older
copies only update an item when its package released last):

```powershell
Invoke-WebRequest https://raw.githubusercontent.com/TheIvoryDisaster/GutenStructure/main/tools/workshop-watcher/WorkshopWatcher.ps1 -OutFile $Watcher
```

## 3. Create one item

Repeat this step for each package, in the table's order, after setting `$Mod`, `$Slug` and `$Version`.

1. Download the release ZIP and unpack it into `$Work`:

   ```powershell
   New-Item -ItemType Directory -Force $Work
   $ProgressPreference = "SilentlyContinue"
   Invoke-WebRequest "https://github.com/$Repo/releases/download/$Slug-v$Version/$Mod-$Version.zip" -OutFile "$Work\$Mod.zip"
   Expand-Archive "$Work\$Mod.zip" -DestinationPath $Work -Force
   ```

   `$Work\$Mod` now holds `$Mod.dll`, `meitou.json`, `$Mod.mod` and (a race pack) `items\races`.
2. Save the item's preview image as `$Work\$Mod.png`: PNG or JPG, under 1 MB, square (512 x 512 pixels works).
3. Check both paths. Each line must print `True`:

   ```powershell
   Test-Path "$Work\$Mod\meitou.json"
   Test-Path "$Work\$Mod.png"
   ```

4. Write the VDF. Edit `title` and `description` first:

   ```powershell
   $Dir = $Work.Replace('\', '/')
   @"
   "workshopitem"
   {
       "appid"           "233860"
       "publishedfileid" "0"
       "contentfolder"   "$Dir/$Mod"
       "previewfile"     "$Dir/$Mod.png"
       "visibility"      "2"
       "title"           "[Meitou] Kenshi Races: Leoma"
       "description"     "Leoma for the character editor. Requires MeitouClient and Kenshi Races."
       "changenote"      "$Mod $Version"
   }
   "@ | Set-Content "$Work\$Mod.vdf" -Encoding ASCII
   ```

5. Create the item:

   ```powershell
   & "$env:LOCALAPPDATA\WorkshopWatcher\steamcmd\steamcmd.exe" +login $SteamUser +workshop_build_item "$Work\$Mod.vdf" +quit
   ```

   steamcmd prints `Create new workshop item ( PublishFileID <item ID>)` and ends with `Success.`. Note the item ID next to the package. If
   it asks for a password or Steam Guard code, run `powershell -ExecutionPolicy Bypass -File $Watcher login`, then run it again.
6. Watch the item, with the package's own ZIP name so it takes only that package's releases:

   ```powershell
   powershell -ExecutionPolicy Bypass -File $Watcher add-item -Repo $Repo -AppId 233860 -ItemId <item ID> -Asset "$Mod-*.zip"
   ```

   It prints `Current release $Slug-v$Version is treated as already uploaded.`

| VDF key | Value |
| --- | --- |
| `appid` | `233860`, Kenshi's Steam app ID. |
| `publishedfileid` | `0` creates a new item. Any other number updates that existing item. |
| `contentfolder` | Full path to the package's folder from the ZIP, not its parent. |
| `previewfile` | Full path to the preview image. |
| `visibility` | `0` public, `1` friends only, `2` private, `3` unlisted. Start with `2` and change it on the item's page. |
| `title` | The item's name on the Workshop: `[Meitou]` and the package's name (`Kenshi Animations`, `Kenshi Races`, `Kenshi Races: <Race>`). |
| `description` | One line of text, naming the required items. Write the full description on the item's page afterwards (Steam's BBCode). |
| `changenote` | The first entry of the item's Change Notes tab. |

Write paths with forward slashes, a double quote inside a value as `\"`, and keep the file ASCII. If steamcmd fails after printing the item
ID (`ERROR! Failed to update workshop item (File Not Found)`: `contentfolder` or `previewfile` does not exist), the item already exists: fix
the cause, put the item ID after `publishedfileid` in step 4 and run steps 4 and 5 again. With `0`, it creates another item.

## 4. Finish each item's page

On each item's page in Steam:

1. Accept the Steam Workshop legal agreement if the page shows the banner. Until you do, only you can see the item.
2. Write the full description, with the required items and the load order: Kenshi Animations (optional), Kenshi Races, then the race packs.
3. Under **Add/Remove Required Items**, add the items in the table's last column. Subscribers are then asked to subscribe to them too.
4. Change the visibility to **Public** when the page is ready.

Then check the watcher sees every item. Each line of the dry run must say `already uploaded`:

```powershell
powershell -ExecutionPolicy Bypass -File $Watcher run -DryRun
```

Remove `$Work` once it does.

## Each release after that

Release as in step 1. The watcher's next scheduled run uploads each new package release to its own item, with the release title and link as
the change note; items whose package did not release stay as they are. It never changes an item's title, description, preview, required
items or visibility: change those on the item's page. `powershell -ExecutionPolicy Bypass -File $Watcher status` shows the schedule, the next
run and the last upload of each item.

A new race pack in `packages.json` needs its own item: after its first release, run step 3 and step 4 for it.
