# Publishing to the Steam Workshop

Each package of this repo ([packages](kenshi-races.md#packages)) is its own Workshop item, so players subscribe to the races they want:

| Item | Folder (`<Mod>`) | Tag prefix (`<slug>`) | Required items on Steam |
| --- | --- | --- | --- |
| Kenshi Animations | `KenshiAnimations` | `kenshi-animations` | none |
| Kenshi Races | `KenshiRaces` | `kenshi-races` | none (Kenshi Animations is optional) |
| Each race pack, e.g. Kenshi Races: Leoma | `KenshiRacesLeoma` | `kenshi-races-leoma` | Kenshi Races |

Every race pack in `packages.json` follows the Leoma row (`folder` and `slug`). Every pack needs Kenshi Races: the loader
refuses a pack without it, and Marlo comes with Kenshi Races. Kenshi Animations adds its extra clips to the races when it is installed; leave it
off the required items.

`tools\Publish-Workshop.ps1` publishes them in one run: for each package, in `packages.json` order (a pack's required items come first), it
takes its full release with the highest version (the GitHub list is not in version order), checks its ZIP against the `.sha256`, unpacks it and uploads it with
[Workshop Watcher](https://github.com/TheIvoryDisaster/GutenStructure/blob/main/docs/workshop-watcher.md)'s steamcmd and saved Steam login. A
package the watcher already watches updates its item; any other gets a new item, which the script then adds to the watcher. After that the
watcher uploads each new release of each package to its own item on its schedule. All steps run in **Windows PowerShell** on your PC, in **the
repo's folder**, signed in to the Steam account that will own the items.

## 1. Release

1. Merge `beta` into `main`, then open and merge a PR from `main` into `release` ([Branches](../README.md#branches)).
2. Wait for the Release workflow on `release`. It releases every package whose `meitou.json` version has no release yet: tag
   `<slug>-v<version>`, assets `<Mod>-<version>.zip` and `<Mod>-<version>.zip.sha256`. A package whose version did not move releases
   nothing. If the run fails before tagging a package, `powershell -ExecutionPolicy Bypass -File tools\Tag-Release.ps1 -Slug <slug>` pushes
   its tag by hand (`-DryRun` only prints the commands). The `<slug>-beta` and `<slug>-<version>-beta.<commit>` prereleases are for testers
   and never go to the Workshop.

## 2. Install Workshop Watcher and sign in to Steam

Follow [Install](https://github.com/TheIvoryDisaster/GutenStructure/blob/main/docs/workshop-watcher.md#install) in the Workshop Watcher guide.
When it asks `Add a mod to watch now?`, answer `n`: the script adds the items.

If Workshop Watcher is already installed, replace its script with the current one, which picks each item's release by its ZIP name:

```powershell
Invoke-WebRequest https://raw.githubusercontent.com/TheIvoryDisaster/GutenStructure/main/tools/workshop-watcher/WorkshopWatcher.ps1 -OutFile "$env:LOCALAPPDATA\WorkshopWatcher\WorkshopWatcher.ps1"
```

## 3. Write the descriptions and previews

1. Edit each package's description in `docs/workshop/<Mod>.txt` and its title in `packages.json` ([Workshop
   descriptions](kenshi-races.md#workshop-descriptions)). Its bonuses restate the race's traits: check them against
   [Traits](kenshi-races.md#traits).
2. Save each new item's preview image as `$HOME\Downloads\KenshiRaces-Workshop\previews\<Mod>.png` (or `.jpg`), `<Mod>` the package's
   folder: under 1 MB, square (512 x 512 pixels works). An existing item keeps its preview unless you give a new one and run with `-Text`.
   Previews made from in-game screenshots are kept in `docs/workshop-previews/<Mod>.png` (780 x 780, HUD cropped out); pass
   `-Previews docs\workshop-previews` to use them.

## 4. Publish

Check first. This downloads and unpacks every package, writes each VDF into `$HOME\Downloads\KenshiRaces-Workshop` and uploads nothing:

```powershell
powershell -ExecutionPolicy Bypass -File tools\Publish-Workshop.ps1 -DryRun
```

Each package prints one line: `would upload to item <ID>`, `would upload to new item`, `no release yet, skipped`, or `FAILED:` and the
reason (a new item without a preview, a package without a description). Open a `.vdf` to read the description as Steam gets it. Then
publish:

```powershell
powershell -ExecutionPolicy Bypass -File tools\Publish-Workshop.ps1
```

| Parameter | What it does |
| --- | --- |
| `-Package KenshiRacesCheropon,KenshiRacesVulpan` | Only these packages (folders from `packages.json`). Default: all. |
| `-Text` | Also sets the title, description and preview (when there is one) of existing items, from step 3. Without it, an existing item gets only the new release and its change note. |
| `-Visibility 0` | A new item's visibility: `0` public, `1` friends only, `2` private (default), `3` unlisted. |
| `-Work <folder>` | Where the ZIPs are unpacked and the VDFs written. Default `$HOME\Downloads\KenshiRaces-Workshop`. |
| `-Previews <folder>` | Where the previews are. Default `<Work>\previews`. |
| `-SteamUser <account>` | The Steam account. Default: Workshop Watcher's. |
| `-DryRun` | Upload nothing and change no watcher setting. |

A package that fails does not stop the others; the script exits with code 1 when any failed. When steamcmd needs you to sign in again, the
script says so: run `powershell -ExecutionPolicy Bypass -File "$env:LOCALAPPDATA\WorkshopWatcher\WorkshopWatcher.ps1" login`, then run it
again. When steamcmd creates an item and then fails the upload, the script still adds that item to the watcher, so the next run updates it
instead of making another.

## 5. Finish each new item's page

steamcmd can't set these. On each new item's page in Steam:

1. Accept the Steam Workshop legal agreement if the page shows the banner. Until you do, only you can see the item.
2. Under **Add/Remove Required Items**, add the items in the table's last column. Subscribers are then asked to subscribe to them too.
3. Change the visibility to **Public** when the page is ready.

Then check the watcher sees every item. Each line of the dry run must say `already uploaded`:

```powershell
powershell -ExecutionPolicy Bypass -File "$env:LOCALAPPDATA\WorkshopWatcher\WorkshopWatcher.ps1" run -DryRun
```

## Each release after that

Release as in step 1. The watcher's next scheduled run uploads each new package release to its own item, with the release title and link as
the change note. To publish at once instead, or to change descriptions, run step 4 (with `-Text` for descriptions). A new race pack in
`packages.json` needs a description (step 3) and a preview; after its first release, step 4 creates its item: then do step 5 for it.
