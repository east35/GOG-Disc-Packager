# GOG Disc Packager

Turn games you own on GOG into custom physical editions for CD, DVD, Blu-ray,
or USB.

GOG Disc Packager can either put the original DRM-free offline installers on
the media or create lightweight **GOG Key Media** that downloads your owned
game when you install it.

**[Download for Windows](https://github.com/east35/GOG-Disc-Packager/releases/latest)** ·
**[Watch the video](https://youtu.be/HWElimyy0rs?si=kwxalTj4uyCF9lfO)** ·
**[Figma artwork template](https://www.figma.com/design/CBR9nICUoNR4Km00Dc8Nui/GOG-Disc-Packager?node-id=0-1&t=9PPg85pr21azP88F-1)**

> GOG Disc Packager is an independent preservation tool. It is not affiliated
> with or endorsed by GOG, CD Projekt, or any publisher. You must own the games
> you package and provide your own installers and artwork.

Covers use a 2:3 frame, matching 600×900 SteamGridDB artwork. Optional launcher
music loops while the launcher is open; use **More → Mute music** to mute it.
Key Media extras support **Select all** and **Deselect all**, and remember your
choices per product, including when you close the picker without downloading.
For installed games with multiple GOG game launch tasks, **Play** opens a menu
of available games or expansions and preserves their launch arguments.

To preview the launcher pickers without a GOG account or an installed game, run
`LauncherPayload\Launch.exe --preview-extras` or
`LauncherPayload\Launch.exe --preview-play-targets` from a published build.
Preview selections do not download files or launch games.

## Choose a package type

| | Offline installer discs | GOG Key Media |
|---|---|---|
| Stores the game on the media | Yes | No |
| Installs without internet | Yes | No |
| Requires a GOG account | No | Yes |
| Best for | A durable offline copy | A small physical token for a digital game |

Key Media can optionally download and keep GOG's current offline installers,
turning the installation into a reusable offline backup.

## Make offline installer discs

1. Download and extract the [latest release](https://github.com/east35/GOG-Disc-Packager/releases/latest), then run `GOG Disc Packager.exe`.
2. Choose **Offline installer media** and select the game's original GOG `setup_*.exe`. Matching `.bin` files are found automatically.
3. The media picker defaults to **Use my disc inventory**. Manage or clear saved blank-media quantities in a separate window, or choose a fixed disc type or custom capacity instead. After scanning, choose among valid layouts by disc count, case capacity, media combination, and unused space. Once a build succeeds, the app can deduct the selected blanks with your confirmation.
4. Optionally add extras, custom background, cover, and icon artwork, and MP3/WAV launcher music.
5. Choose an output folder, select **Scan package**, review the proposed layout, then select **Build disc folders**.
6. Burn the **contents** of each generated disc folder—not the folder itself—to its own disc or ISO. A single disc is named after the game; a set is named `Title - Disc 1`, `Title - Disc 2`, and so on.

Blank-media inventory is user data stored under Local AppData, outside the installation and test-build folders, so application updates keep it intact.

Use UDF 2.50 or later, give each disc a distinct label ending in its disc
number, and enable verify-after-write. Mount and test ISOs before burning them.

Windows may ignore `autorun.inf`. If nothing opens automatically, run
`Launch.exe` from the disc.

### Put multiple games on one disc (nightly)

Choose **Game Collection Backup**, then select a parent folder organized like
this:

```text
Collection/
  Game Name/
    Base Game/
      setup_game.exe
      setup_game-1.bin
    Extras/
      manual.zip
```

That layout is a suggestion. Each game folder needs exactly one stock
`setup_*.exe` family, in any subfolder (or loose); only `Extras` is excluded
from the search. Setup and `.bin` files inside `Extras` are not packaged.
`Extras` is optional and may contain nested folders. The collection launcher
offers to install the whole collection on first run, or lets you pick games one
at a time; each opens its normal install, play, extras, and uninstall screen.

The initial nightly implementation builds one collection disc only. It rejects
a collection that does not fit the selected medium; multi-disc collections and
per-game artwork are not yet supported.

## Make GOG Key Media

1. Choose **GOG Key Media**.
2. Select **Sign in to GOG**. The packager keeps its own sign-in: being signed in
   to GOG Galaxy or the GOG website does not sign in this app. Signing in lets the
   packager search your library, list the add-ons you own, and confirm GOG can
   actually deliver the product before anything is burned.
3. Enter a game title or paste its GOG store URL and select the matching product.
4. Build the package.
5. Burn or copy the **contents** of the generated `Title (Game Key)` folder to any filesystem-based CD, DVD, Blu-ray, or USB drive.

During installation, the launcher opens GOG's browser sign-in and confirms that
the account owns the game. Credentials, tokens, installers, and temporary
download links are never stored on the physical media.

By default, Key Media downloads the current Windows Galaxy build directly into
the game folder. Enable **Keep an offline backup** to save the current GOG
`.exe` and `.bin` installers and install from those instead. GOG Galaxy is not
required.

## What the packager handles

- CD-R, DVD, Blu-ray, BDXL, custom capacities, and mixed-media inventories
- Installer families containing a setup executable and numbered `.bin` files
- Safe splitting and reassembly of files that are larger than one disc
- Optional manuals, soundtracks, art books, wallpapers, and other extras
- SHA-256 verification and protection against inserting a disc from the wrong set
- Resumable multi-disc staging followed by the untouched GOG installer
- Play, Uninstall, and Extras actions after an installed game is detected

Incremental `patch_*.exe` files are excluded from automatic installation but can
be kept as archival extras. Package base games and DLC separately.

## Requirements and troubleshooting

The release is a self-contained 64-bit Windows application. The target computer
does not need .NET installed.

Multi-disc installation temporarily needs roughly twice the installer size:
one copy for staging and one for the installed game. Verified staging can resume
after cancellation or a read error. Runtime data and logs are stored in:

```text
%LocalAppData%\GOG Disc Tool
```

For implementation details about Key Media, see
[GOG Key Media architecture](docs/GOG-KEY-MEDIA.md). For Windows trust warnings
and release signing, see [Code signing and reputation](docs/CODE-SIGNING.md).

## Build from source

The Linux companion preview opens existing offline discs, stages and verifies
installers, and runs them through umu/Proton. It includes a saved game library,
game icons and shortcuts, extras, logs, and installation management. Look Outside
has been confirmed working from disc insertion through gameplay on the initial
Bazzite machine; physical multi-disc testing is deferred. See the
[Linux companion guide and validation plan](docs/LINUX-COMPANION.md) for usage,
preview limitations, and test status.

With a .NET 8 SDK, inspect an automatically discovered mounted package or stage
and verify its installer files:

```bash
dotnet run --project src/GogDisc.Companion -- inspect
dotnet run --project src/GogDisc.Companion -- stage
```

Use `--disc /path/to/mount` when automatic discovery is unavailable and
`--staging /path/to/folder` to override the XDG cache location.

Build and install the graphical Linux companion (the publish script uses Podman
automatically when the host has no .NET SDK):

```bash
./publish-linux.sh
./install-linux.sh
```

The installed per-user application starts at login, watches for newly mounted
GOG Disc Tool media, and opens the install prompt automatically. It stages and
verifies offline installers before launching them through `umu-run`. Open it from
the application menu to manage saved games without a disc. The publish script
also creates a preview tar archive with an installer and SHA-256 checksum.

Building the Windows packager and launcher requires Windows 10 or 11, the .NET
8 SDK, and PowerShell.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\publish.ps1
```

Builds go to `%LOCALAPPDATA%\GOG Disc Packager\Builds\GOGDiscTool-<timestamp>`,
outside the repository. Pass `-OutputDirectory` to choose another location.

Run the self-tests with:

```powershell
dotnet run --project .\tests\GogDisc.SelfTests\GogDisc.SelfTests.csproj -c Release
```

## Nightly test builds

Work that needs real-disc testing before a stable release goes on the `nightly`
branch. Every push to that branch, as well as the daily scheduled run, replaces
the rolling **Nightly** GitHub prerelease with a signed Windows ZIP and checksum.
These builds may be unstable and should not be presented as the normal download.

Start new test work by bringing `nightly` up to date with `main`, commit and push
changes to `nightly`, then download the result from the Nightly prerelease. Once
the changes have passed testing, merge `nightly` into `main`; a stable release is
still created only by pushing a semantic version tag such as `v1.2.3`.

Every stable tag must have user-facing release notes at
`docs/releases/<tag>.md` (for example, `docs/releases/v1.3.4.md`). The release
workflow publishes that file verbatim and fails if it is missing.

## License

GOG Disc Packager is licensed under the [GNU GPLv3](LICENSE).
