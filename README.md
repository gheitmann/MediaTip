# MediaTip for MediaPortal 1.39

A clean-room AnyCPU media report plugin for MediaPortal 1.

## Features

- Scans configured folders
- Counts videos, music, pictures and other files
- Total size and per-folder size
- Largest files
- Possible duplicates by file name + size
- Broad skin support: DefaultWideHD, Backdrop, Titan, Apollo, PureVisionHD plus generic fallback

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\MediaTip.dll` to `<MediaPortal>\plugins\windows`.
3. The MPE1 installs the skin files and generic fallback.
4. Enable **MediaTip** and open its setup to choose folders.

## Keys

- `REC` / `INFO`: rescan
- `MENU`: folders
- `BACK`: leave the window

## Scope

This is a compact report, not a full MediaTip port. Database integrity checks,
metadata validation, per-file repair and historical reports are not included in
1.0.0. Duplicates are detected by name and size, not by content hash.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

## Licence

GNU GPL v3. See `LICENSE`.
