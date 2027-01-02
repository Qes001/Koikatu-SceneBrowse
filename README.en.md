<h1 align="center">SD Scene Browser</h1>

<p align="center">v1.4.3 · <a href="README.md">中文</a></p>

A scene card browser for Koikatsu (CharaStudio) / Koikatsu Sunshine. It replaces the native "Settings → Load Data → Scene Cards" panel with a custom card grid, adding recursive scanning, an author/folder tree, search, sorting and filters, favorites, custom collections, and data backup. The UI supports Chinese/English and Dark/Light themes.

> **Universal build**: One `KK_SceneBrowser.dll` works for both Koikatsu and Koikatsu Sunshine (KKS). PNG decoding handles both engines (KK uses `Texture2D.LoadImage`, KKS automatically switches to `ImageConversion.LoadImage`).

## Interface

- **Header (two rows)**: Top row has the title `SD Scene Browser v1.4.3`, index status (`Indexed N cards`), and the `×` close button. Bottom row has the current path/folder stats on the left and four buttons on the right — `Lang`, `Theme`, `Settings`, `Help` — right-aligned with the close button.
- **Help window**: Opened by the `Help` button; lists usage and important notes (recommended on first use).
- **Settings window**:
  - Toggles: `Compat mode`, `Overwrite confirm`, `Stacked filter` (On = legacy behavior: clicking a folder keeps Favorite/Collection filters; Off = new behavior: clicking a folder clears them), `Refresh index`
  - Data backup: `Export`, `Import`, `Open Folder` (opens `BepInEx\config`)
- **Filter bar**: Top row has the search box (name/author mode + clear button) and thumbnail column slider (4–10 columns) on the left, sort key, sort direction, and batch buttons (`Select All / Page All / Cancel`) on the right. Bottom row has filter chips (All / ★Favorite / Recent / Version / Size / Duration / Collection).
- **Left panel**: Author / folder tree, expandable, with card counts at row ends. Hover shows a teal underline; active item is highlighted in teal. **Double-click a folder row to open it in Explorer.**
- **Center**: Card grid (thumbnail + name + size/objects/folder). Hovering fades in a teal border; selected / batch-checked cards show a teal overlay. Scrollbar and page number jump on the right.
- **Right panel**: Details card (preview, metadata, full path, cards in the same folder, Load / Import / Favorite).
- **Bottom bar**: Current selection / batch count and "page / total" statistics.

<p align="center">
  <img src="docs/images/ui-grid.png" width="880" alt="Card grid interface">
</p>

## Features

### Scanning & List
- Recursively scans `UserData\studio\scene`; top-level folder names become author names
- Adjust 4–10 columns with the slider; continuous scrolling with wheel or scrollbar
- On reopening, compares root folder modification time and PNG count before rescanning
- Remembers last author / subfolder and scroll position

### Sorting, Filtering, Search
- Sort by Modified / Created / Name / Size / Version / Duration, with ascending/descending toggle
- Stackable filters: Version, Size, Duration; toggles: Favorite, Recent
- Custom duration ranges such as `15-45`, `20-`, `-40`, `30`
- Search modes: `Name` (card name) and `Author` (author / folder / subfolder), case-insensitive

### Card Actions
- **Left-click a card** for the menu: Load, Import, Card Details, Favorite/Unfavorite, Collection actions, Delete
  - Normal view shows `Add to Collection`; inside a collection view it shows `Move to Another Collection` (adds to target and removes from source) plus `Remove from "<collection>"`
- **Right-click a card**: Author only, Open Folder, Copy Name, Copy Full Path; batch actions in batch mode
- **Double-click a card** to load directly; deleting sends the card to the Recycle Bin (`SHFileOperation` + `FOF_ALLOWUNDO`) after confirmation
- Menu items destroy the menu immediately on click, with no closing animation

### Favorites & Collections
- Favorites and collections are persisted by file path; a card can belong to multiple collections without modifying files on disk
- Collection window ("Assign to Collection"): scrollable category list on the left (status dot, name, `In category: N · Selected inside: x/y`), vertical action rail on the right, top to bottom:
  1. `Add` (or `Move` when moving from a collection view)
  2. `Remove from` (removes the current card from the selected collection)
  3. `New Collection` (does not jump to the new empty collection view)
  4. `Rename` (renames the selected collection)
  5. `Delete` (deletes the entire collection after confirmation; scene cards inside it are not deleted, and the collection window stays open)
- Instant feedback at the bottom of the left pane (e.g. `Added to collection: xxx`)
- Batch mode: `Ctrl+click` multi-select, `Shift+click` range select, `Esc` to exit; bottom bar offers `Select All / Page All / Cancel`
- Recently loaded: up to 40 entries in memory

### Version & Blocking
- By default filters to the running game's version (KK → 1.0.x, KKS → 1.1.x); cross-version load asks for confirmation
- `Compat mode: On` disables all blocking: no version-mismatch prompt, version filter returns to "All", loading behaves like the native panel. Useful for multi-repack setups or mixed KK / KKS environments
- `Overwrite confirm` controls whether "Overwrite Data" asks for confirmation first

### Data Backup (new in v1.4)
- Settings window exports/imports a backup file at `BepInEx\config\kk.scene.browser.backup.txt`
- Includes: language, theme, compat mode, overwrite confirm, grid columns, recursive scan, save-to-author-folder, favorites, and all collections with their paths
- Useful for backup before reinstall / moving machines, or sharing favorites and collections; `Open Folder` jumps directly to the backup file's directory

### Other
- Adds "Overwrite Data" under Studio "Save Data" to write the current scene back to the last loaded card
- Saving a card defaults to the author folder of the last loaded card (configurable)
- Background thumbnail decoding with per-frame budget and LRU cache; index cache `kk.scene.browser.index.txt` only re-parses changed cards
- Popups use a consistent rounded bordered card + teal primary button, with scale-in/out animations and theme support

## Installation

1. Put `KK_SceneBrowser.dll` in `<Game Root>\BepInEx\plugins\`
2. Launch `CharaStudio.exe` and open "Settings → Load Data → Scene Cards"
3. Verify in `BepInEx\LogOutput.log` that `KK Scene Browser` loaded

Loads only inside `CharaStudio.exe`, requires BepInEx 5.4.x (x64). The same DLL works for KK and KKS.

## Keyboard Shortcuts

| Key | Action |
|---|---|
| `↑` `↓` `←` `→` | Move selection in the grid |
| `PageUp` / `PageDown` | Jump three rows |
| `Home` / `End` | First / last card |
| `Enter` | Load selected card |
| `Ctrl+Click` / `Shift+Click` | Multi-select / range select |
| `Esc` | Close popups / exit batch / clear search / close panel |

## Data & Configuration

Plain text files under `BepInEx\config\`; delete to reset:

| File | Contents |
|---|---|
| `kk.scene.browser.favs.txt` | Favorites |
| `kk.scene.browser.collections.txt` | Collections (`#Collection Name` + one path per line) |
| `kk.scene.browser.state.txt` | Last browsing position, duration preset, custom range |
| `kk.scene.browser.index.txt` | Index cache (version / object count / duration) |
| `kk.scene.browser.backup.txt` | Exported/imported backup of settings + favorites + collections |

`kk.scene.browser.cfg`:

| Key | Default | Description |
|---|---|---|
| `General / Enabled` | true | Master switch |
| `General / Recursive scan` | true | Recursive scan |
| `General / Compatibility mode (no blocking)` | false | Compat mode (synced with Settings window) |
| `General / Keep double filter on folder click` | false | Stacked filter: On = legacy behavior (clicking a folder keeps Favorite/Collection filters), Off = new behavior (clears them) |
| `Performance / Thumbnail budget per frame (ms)` | 6 | Per-frame thumbnail decoding budget |
| `UI / Grid columns` | 4 | Cards per row (4–10) |
| `UI / Hide BrowserFolders bottom menu` | true | Hide BrowserFolders bottom bar while panel is open |
| `UI / Hide native scene panel` | true | Hide native scene panel drawing while panel is open |
| `UI / Light theme` | false | Light theme (synced with header toggle) |
| `UI / Language` | zh | UI language: `zh` / `en` (synced with header toggle) |
| `Save / Save scene to current author folder` | true | Save card into current author folder |
| `Save / Confirm before overwrite` | true | Confirm before overwriting data (synced with Settings window) |

## Building from Source

The repository does not contain game assemblies. `tools/build.ps1` compiles directly with the bundled Roslyn (`_tools\roslyn`) against the game's Managed / BepInEx assemblies — no .NET SDK needed:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\build.ps1 -Deploy
```

- Default game root is `E:\game\GDAkk\Koikatu`; override with `-GameRoot "<game root>"`
- Output: `out\KK_SceneBrowser.dll` (with `.pdb`); `-Deploy` backs up and copies to `BepInEx\plugins\`

```
src\KK_SceneBrowser\      Plugin source
  SceneBrowserPlugin.cs   Main logic + all UI construction
  UiTheme.cs              Palettes + runtime rounded sprite generation
  UiLang.cs               Chinese / English UI string table
  SceneBrowserImGui.cs    IMGUI floating window (kept as backup, disabled by default)
  PngAssist.cs            PNG trailing metadata reader
  CellClick.cs / ScrollCatcher.cs / ScrollTrackDrag.cs / SliderDrag.cs
tools\build.ps1           Compile + optional deploy
```

`_tools\roslyn\` (csc.exe), `_decompiled\` (local decompilation reference), and `out\` build artifacts are not committed. Place Roslyn under `_tools\roslyn\` before building, or use a .NET SDK csc.

## Theme Plugin API

Install separate theme plugin DLLs to choose a theme group in Settings (`Default`, `Endfield`, `Blue Archive`, etc.); groups with multiple palettes expose a `Palette ▾` dropdown. Two theme plugins are available: `KK_SceneBrowser.EndfieldTheme.dll` (Signal Yellow / Industrial Gold / Warm Orange) and `KK_SceneBrowser.BATheme.dll` (Sky / Yellow / Pale), both installable together. Third-party theme development is documented in [THEME_API.md](docs/THEME_API.md).

## Known Limitations

- Loads only inside `CharaStudio.exe`
- Version / object count / duration come from PNG trailing metadata; cards without it do not display or filter on those fields
- Only the current game's version is listed by default; enable `Compat mode` for cross-version loading
- "Overwrite Data" requires having loaded a card first
- Favorites and collections are path-based; entries become invalid if cards are moved or renamed
- Plugin UI text is skipped when XUnity.AutoTranslator is present

## Changelog

**v1.4.3**
- Fixed the loading spinner and render the overlay before starting the native loader.
- Track the scene-loading coroutine until completion.
- Synced the main plugin and both theme plugins to 1.4.3.


**v1.4.2**
- Added a second standalone theme plugin `KK_SceneBrowser.BATheme.dll` (Blue Archive theme: Sky / Yellow / Pale), installable alongside the Endfield theme; `ThemeApi` gained `BaDecor` components (yellow title line, cyan edge with triangle foot, button shine, blue progress bar)
- Theme tabs in Settings now share the available width evenly, fixing overflow with multiple theme groups
- Fixed low-contrast pale-on-pale text: secondary accent buttons and active theme tabs now use the accent fill with dark text
- Synced all three DLLs to version 1.4.2

**v1.4.1**
- Added public theme extension API `ThemeApi` (see [THEME_API.md](docs/THEME_API.md)) and a separate `KK_SceneBrowser.EndfieldTheme.dll`: the default theme stays unchanged; install the theme DLL to switch theme groups in Settings, with a dropdown for `Signal Yellow / Industrial Gold / Warm Orange`
- Endfield theme also ports UI components: engineering grid, top signal strip and ruler, hatched loading bar with segmented meter, preview corner brackets, and button hover wipe
- Settings toggles rearranged into a 2×2 grid with fixed English text clipping; theme switching refreshes in place without closing Settings
- Header day/night toggle disabled for non-default themes (light/dark comes from the theme's own palettes); dark text used on bright accent backgrounds
- Fixed leftover dot from side-tree hover underline and hover color not following the active theme
- Synced BepInEx metadata and internal version to 1.4.1

**v1.4**
- Header reworked into two rows: title/index status/close on top; path and `Lang / Theme / Settings / Help` buttons below, right-aligned with the close button
- Added a Help window covering usage and important notes
- Added a Settings window housing compat mode, overwrite confirm, and refresh index, plus export/import backup of settings + favorites + collections and an Open Folder button
- Collection window redesigned as a scrollable left category list + vertical right action rail; distinguishes `Remove from` (remove card from collection) from `Delete` (delete the whole collection, with confirmation); creating a collection no longer jumps to an empty view; actions show instant feedback
- Popups gained borders and scale animations; menu clicks destroy menus immediately; category/rename/delete no longer accidentally close the window
- Added `Stacked filter` toggle (off by default): clicking an author/folder in the left tree clears Favorite/Collection filters to avoid double-filtered empty lists; turn it on to restore legacy behavior
- Fixed multiple text overflow, misalignment, and English button clipping issues

**v1.3.2 / v1.3.1 / v1.3 / v1.2 / v1.1**
- See Git commit history for earlier releases
