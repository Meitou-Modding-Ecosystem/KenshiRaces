<#
.SYNOPSIS
Publishes or updates the Steam Workshop item of every package of this repo, or of the ones named, in one run (docs/steam-workshop.md).

.DESCRIPTION
For each package in packages.json order (a pack's required items come first), the script:
- takes the package's newest full release (tag <slug>-v<version>);
- downloads <Mod>-<version>.zip, checks it against its .sha256 file and unpacks it into <Work>\<Mod>;
- writes <Work>\<Mod>.vdf and uploads it with Workshop Watcher's steamcmd.

The item to update is the one Workshop Watcher watches for that package (asset <Mod>-*.zip). A package without one gets a new item,
which the script then adds to the watcher.

A new item gets the title, description, preview and visibility. An existing one gets the new content and change note, plus the title,
description and preview with -Text. Titles and descriptions come from docs/kenshi-races.md "Workshop descriptions". Previews are
<Previews>\<Mod>.png (or .jpg), each under 1 MB.

.PARAMETER Package
The packages' folders (e.g. KenshiRacesLeoma). Default: every package in packages.json.

.PARAMETER Text
Also set the title, description and preview of existing items.

.PARAMETER Work
Where the ZIPs are unpacked and the VDFs written.

.PARAMETER Previews
Where the preview images are, one <Mod>.png or <Mod>.jpg per package. Default: <Work>\previews.

.PARAMETER SteamUser
The Steam account that owns the items. Default: Workshop Watcher's.

.PARAMETER Visibility
A new item's visibility: 0 public, 1 friends only, 2 private (default), 3 unlisted.

.PARAMETER DryRun
Download, unpack and write the VDFs, and print what would be uploaded; upload nothing and change no watcher setting.

.EXAMPLE
powershell -ExecutionPolicy Bypass -File tools\Publish-Workshop.ps1 -DryRun

.EXAMPLE
powershell -ExecutionPolicy Bypass -File tools\Publish-Workshop.ps1 -Package KenshiRacesCheropon,KenshiRacesVulpan -Text
#>
[CmdletBinding()]
param(
    [string[]]$Package,
    [switch]$Text,
    [string]$Work = (Join-Path $HOME 'Downloads\KenshiRaces-Workshop'),
    [string]$Previews,
    [string]$SteamUser,
    [ValidateRange(0, 3)][int]$Visibility = 2,
    [switch]$DryRun
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

#region Values

# Kenshi's Steam app ID.
$AppId = 233860
$Repo = 'Meitou-Modding-Ecosystem/KenshiRaces'
$Root = Split-Path $PSScriptRoot -Parent
$WatcherDir = Join-Path $env:LOCALAPPDATA 'WorkshopWatcher'
$Watcher = Join-Path $WatcherDir 'WorkshopWatcher.ps1'
$SteamCmd = Join-Path $WatcherDir 'steamcmd\steamcmd.exe'

#endregion

#region Descriptions

# The packages' titles and descriptions: each "### <title> (`<folder>`)" section of docs/kenshi-races.md "Workshop descriptions".
function Get-WorkshopTexts {
    param([Parameter(Mandatory)][string]$Path)

    $texts = @{}
    $inSection = $false
    $current = $null
    foreach ($line in Get-Content $Path -Encoding UTF8) {
        if ($line -match '^## ') {
            $inSection = $line -eq '## Workshop descriptions'
            $current = $null
            continue
        }

        if (-not $inSection) { continue }

        if ($line -match '^### (.+) \(`([A-Za-z]+)`\)\s*$') {
            $current = [pscustomobject]@{ Title = $Matches[1]; Lines = [System.Collections.Generic.List[string]]::new() }
            $texts[$Matches[2]] = $current
            continue
        }

        if ($current) { $current.Lines.Add($line) }
    }

    return $texts
}

# A description's Markdown as Steam's BBCode: paragraphs, "- " lists and **bold**.
function ConvertTo-BBCode {
    param([string[]]$Lines)

    # Join each paragraph's or list item's wrapped lines first: Steam keeps every line break.
    $blocks = [System.Collections.Generic.List[string]]::new()
    $open = $false
    foreach ($line in $Lines) {
        $line = $line.Trim()
        if (-not $line) { $blocks.Add(''); $open = $false; continue }
        if ($open -and $line -notmatch '^- ') { $blocks[$blocks.Count - 1] += " $line"; continue }

        $blocks.Add($line)
        $open = $true
    }

    $out = [System.Collections.Generic.List[string]]::new()
    $inList = $false
    foreach ($block in $blocks) {
        $text = $block -replace '\*\*(.+?)\*\*', '[b]$1[/b]'
        if ($text -match '^- (.*)$') {
            if (-not $inList) { $out.Add('[list]') }
            $out.Add("[*]$($Matches[1])")
            $inList = $true
            continue
        }

        if ($inList) { $out.Add('[/list]') }
        $inList = $false
        $out.Add($text)
    }

    if ($inList) { $out.Add('[/list]') }
    return (($out -join "`n") -replace "`n{3,}", "`n`n").Trim()
}

#endregion

#region Releases

# Every release of the repo, newest first.
function Get-Releases {
    $all = @()
    for ($page = 1; $page -le 10; $page++) {
        $batch = @(Invoke-RestMethod "https://api.github.com/repos/$Repo/releases?per_page=100&page=$page")
        $all += $batch
        if ($batch.Count -lt 100) { break }
    }

    return $all
}

# A package's newest full release (prereleases are for testers).
function Select-PackageRelease {
    param([object[]]$Releases, [string]$Slug)

    # The API's order is not by version (a later release can follow an earlier one), so pick the highest version.
    $prefix = "$Slug-v"
    return $Releases |
        Where-Object { -not $_.prerelease -and $_.tag_name -match "^$([regex]::Escape($prefix))\d+\.\d+\.\d+$" } |
        Sort-Object { [version]$_.tag_name.Substring($prefix.Length) } -Descending |
        Select-Object -First 1
}

# Downloads the release's ZIP, checks its SHA-256 and unpacks it into $Work; the unpacked package's folder.
function Get-PackageContent {
    param($Release, [string]$Mod, [string]$Version)

    $zipName = "$Mod-$Version.zip"
    $zipAsset = $Release.assets | Where-Object name -eq $zipName
    $shaAsset = $Release.assets | Where-Object name -eq "$zipName.sha256"
    if (-not $zipAsset -or -not $shaAsset) { throw "$($Release.tag_name) has no $zipName with its .sha256." }

    $zip = Join-Path $Work $zipName
    Invoke-WebRequest $zipAsset.browser_download_url -OutFile $zip -UseBasicParsing
    $sha = "$zip.sha256"
    Invoke-WebRequest $shaAsset.browser_download_url -OutFile $sha -UseBasicParsing
    $expected = ((Get-Content $sha -Raw).Trim() -split '\s+')[0].ToLowerInvariant()
    Remove-Item $sha
    $actual = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($actual -ne $expected) { throw "$zipName SHA-256 is $actual, expected $expected." }

    $content = Join-Path $Work $Mod
    if (Test-Path $content) { Remove-Item $content -Recurse -Force }
    Expand-Archive $zip -DestinationPath $Work -Force
    Remove-Item $zip
    if (-not (Test-Path (Join-Path $content 'meitou.json'))) { throw "$zipName did not unpack into $content." }

    return $content
}

#endregion

#region Workshop

# Workshop Watcher's settings: the Steam account and the watched items.
function Get-WatcherConfig {
    $path = Join-Path $WatcherDir 'config.json'
    if (-not (Test-Path $path)) { throw "Workshop Watcher is not installed ($path). Install it first (docs/steam-workshop.md, step 2)." }

    return Get-Content $path -Raw | ConvertFrom-Json
}

# The item the watcher updates from a package's ZIPs; 0 when it watches none.
function Get-ItemId {
    param($Config, [string]$Mod)

    $item = @($Config.items) | Where-Object { $_.repo -eq $Repo -and $_.asset -eq "$Mod-*.zip" } | Select-Object -First 1
    if ($item) { return [long]$item.itemId }

    return [long]0
}

# A value for a VDF: steamcmd reads it up to the next double quote and keeps its line breaks, so a double quote becomes a single one and a
# backslash a forward slash (paths take forward slashes anyway).
function ConvertTo-VdfString {
    param([string]$Value)

    return $Value.Replace('"', "'").Replace('\', '/').Replace("`r", '')
}

# The VDF that creates (item 0) or updates an item; title, description and preview only when given.
function New-ItemVdf {
    param([long]$ItemId, [string]$Content, [string]$Note, [string]$Title, [string]$Description, [string]$Preview, [int]$NewVisibility)

    $lines = @(
        '"workshopitem"', '{',
        "    `"appid`" `"$AppId`"",
        "    `"publishedfileid`" `"$ItemId`"",
        "    `"contentfolder`" `"$(ConvertTo-VdfString $Content.Replace('\', '/'))`"",
        "    `"changenote`" `"$(ConvertTo-VdfString $Note)`""
    )
    if ($Title) { $lines += "    `"title`" `"$(ConvertTo-VdfString $Title)`"" }
    if ($Description) { $lines += "    `"description`" `"$(ConvertTo-VdfString $Description)`"" }
    if ($Preview) { $lines += "    `"previewfile`" `"$(ConvertTo-VdfString $Preview.Replace('\', '/'))`"" }
    if ($ItemId -eq 0) { $lines += "    `"visibility`" `"$NewVisibility`"" }
    $lines += '}'
    return $lines -join "`r`n"
}

# Has Workshop Watcher update a new item from the package's releases, its current one counted as uploaded.
function Add-WatchedItem {
    param([string]$Mod, [string]$ItemId)

    & powershell -ExecutionPolicy Bypass -File $Watcher add-item -Repo $Repo -AppId $AppId -ItemId $ItemId -Asset "$Mod-*.zip"
    if ($LASTEXITCODE) { throw "Workshop Watcher did not add item $ItemId for ${Mod}: add it by hand (docs/steam-workshop.md)." }
}

# Uploads a VDF with the watcher's steamcmd and saved login; steamcmd's output. Throws on failure.
function Invoke-Upload {
    param([string]$Vdf, [string]$Account)

    $script = Join-Path $Work 'upload.txt'
    $lines = @('@ShutdownOnFailedCommand 1', '@NoPromptForPassword 1', "login $Account", "workshop_build_item `"$($Vdf.Replace('\', '/'))`"", 'quit')
    Set-Content $script -Value $lines -Encoding ASCII
    $output = (& $SteamCmd '+runscript' $script 2>&1 | Out-String)
    if ($output -match 'Cached credentials not found|password:|Steam Guard|Login Failure|Expired login') {
        throw "steamcmd needs you to sign in again: powershell -ExecutionPolicy Bypass -File `"$Watcher`" login"
    }

    if ($output -notmatch 'Success\.' -or $output -match 'ERROR!') { throw "steamcmd failed:`n$output" }

    return $output
}

#endregion

#region Run

# One package: its VDF written and, unless a dry run, uploaded; a new item added to the watcher. A line for the summary.
function Publish-Package {
    param($Entry, $Releases, $Config, $Texts)

    $mod = $Entry.folder
    $release = Select-PackageRelease -Releases $Releases -Slug $Entry.slug
    if (-not $release) { return "$mod`: no release yet, skipped" }

    $version = $release.tag_name.Substring("$($Entry.slug)-v".Length)
    $itemId = Get-ItemId -Config $Config -Mod $mod
    $isNew = $itemId -eq 0
    $text = $Texts[$mod]
    if (($isNew -or $Text) -and -not $text) { throw "docs/kenshi-races.md has no Workshop description for $mod." }

    $preview = @('png', 'jpg') | ForEach-Object { Join-Path $Previews "$mod.$_" } | Where-Object { Test-Path $_ } | Select-Object -First 1
    if ($isNew -and -not $preview) { throw "A new item needs a preview: $(Join-Path $Previews "$mod.png")." }
    if ($preview -and (Get-Item $preview).Length -ge 1MB) { throw "$preview is 1 MB or more." }

    $content = Get-PackageContent -Release $release -Mod $mod -Version $version
    $vdfArgs = @{ ItemId = $itemId; Content = $content; Note = "$mod $version"; NewVisibility = $Visibility }
    if ($isNew -or $Text) {
        $vdfArgs.Title = "[Meitou] $($text.Title)"
        $vdfArgs.Description = ConvertTo-BBCode $text.Lines
        $vdfArgs.Preview = $preview
    }

    $vdf = Join-Path $Work "$mod.vdf"
    [IO.File]::WriteAllText($vdf, (New-ItemVdf @vdfArgs), [Text.UTF8Encoding]::new($false))
    $what = if ($isNew) { "new item" } else { "item $itemId" }
    if ($DryRun) { return "$mod $version`: would upload to $what ($vdf)" }

    try { $output = Invoke-Upload -Vdf $vdf -Account $SteamUser }
    catch {
        # steamcmd can create the item and then fail the upload: watch that item, so the next run updates it rather than making another.
        if (-not $isNew -or $_.Exception.Message -notmatch 'PublishFileID (\d+)') { throw }

        Add-WatchedItem -Mod $mod -ItemId $Matches[1]
        throw "steamcmd created item $($Matches[1]) for $mod, then failed; it is watched now, so run again with -Package $mod -Text once the cause is fixed.`n$($_.Exception.Message)"
    }

    if (-not $isNew) { return "$mod $version`: uploaded to item $itemId" }
    if ($output -notmatch 'PublishFileID (\d+)') { throw "steamcmd created an item for $mod but printed no ID:`n$output" }

    $newId = $Matches[1]
    Add-WatchedItem -Mod $mod -ItemId $newId
    return "$mod $version`: created item $newId (finish its page: docs/steam-workshop.md, Finish each new item's page)"
}

$packages = Get-Content (Join-Path $Root 'packages.json') -Raw | ConvertFrom-Json
if ($Package) {
    $Package = $Package -split ',' | ForEach-Object Trim | Where-Object { $_ }
    $unknown = $Package | Where-Object { $_ -notin $packages.folder }
    if ($unknown) { throw "Not a package of packages.json: $($unknown -join ', ')" }

    $packages = $packages | Where-Object folder -in $Package
}

if (-not $Previews) { $Previews = Join-Path $Work 'previews' }
$config = Get-WatcherConfig
if (-not $SteamUser) { $SteamUser = $config.steamAccount }
if (-not $SteamUser) { throw 'No Steam account: pass -SteamUser or set one in Workshop Watcher.' }
if (-not $DryRun -and -not (Test-Path $SteamCmd)) { throw "No steamcmd at ${SteamCmd}: install Workshop Watcher first." }

[void](New-Item -ItemType Directory -Force $Work)
$texts = Get-WorkshopTexts -Path (Join-Path $Root 'docs\kenshi-races.md')
$releases = Get-Releases
$failed = 0
foreach ($entry in $packages) {
    try {
        Write-Host (Publish-Package -Entry $entry -Releases $releases -Config $config -Texts $texts)
    }
    catch {
        $failed++
        Write-Host "$($entry.folder): FAILED: $($_.Exception.Message)" -ForegroundColor Red
    }
}

if ($failed -gt 0) { exit 1 }

#endregion
