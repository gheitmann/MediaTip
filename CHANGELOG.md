# Changelog

## 2.1.2 – 2026-12-25

### Changed

- The package ships only `Plugins\Windows\MediaTip.dll`; all `%Skin%` entries
  were removed because the maintained skins own `MediaTip.xml` and
  `MediaTipOverlay.xml`.

## 2.1.1 – 2026-12-23

### Added

- Per-skin `MediaTip.xml` and `MediaTipOverlay.xml` layouts for all 26
  selectable MediaPortal 1.39 skins, scaled to each skin reference resolution.
  Existing stock skin-local files on DefaultWideHD, LCARS and PureVisionHD
  variants are protected with `NeverOverwrite`; aMPed imports
  `aMPed.settings.xml` so its skin defines resolve.
- `tools/generate_skins.py` and XML escaping in `tools/build_mpe1.py` for skin
  names containing `&`.

## 2.1.0 – 2026-12-10

### Fixed

- The library scan runs on a worker thread and is published back to the UI
  thread with `GUIWindowManager.SendThreadCallback`. Enumerating every media
  folder on the render thread froze MediaPortal for seconds to minutes on a
  real library.
- A scan that is still running when the window closes no longer touches the
  destroyed window.

### Added

- `#MediaTip.Station` – TV channel or radio station of the current playback.
- `#MediaTip.DirectoryName`, `#MediaTip.DirectorySize`,
  `#MediaTip.DirectoryFileCount` – folder of the currently playing file. These
  three were referenced by the original MediaTip overlay but never published.
  The folder is enumerated once and cached until the playing file changes.
- Log line `MediaTip: scan finished, N song(s), ...` for support requests.
- `packaging/mpe1.json` and `tools/build_mpe1.py` / `tools/verify_mpe1.py`, so
  the package is built from the repository like the other plugins.

### Changed

- The window opens immediately and shows `Aktualisiere...` / `Refreshing...`
  until the scan completes.
