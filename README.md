# MediaTip for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/music/mediatip
- Original author(s): Alexander Gola (Micropolis)
- Licence: No licence information was published in the original extension listing; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

A clean-room AnyCPU media library dashboard for MediaPortal 1. It summarises
music, video and picture libraries, publishes current playback metadata and
runs file/tag integrity checks. It keeps the original `#MediaTip.*` properties,
so existing MediaTip skins keep working.

## Features

- **Music summary:** song count, artists, album artists, genres, directory
  count/size.
- **Video summary:** video count, folder-based genres, directory count/size.
- **Picture summary:** picture count, directory count/size.
- **Additional directories:** up to ten configured roots with type, file count
  and size.
- **Current media metadata:** title, artist, album, track, year, genre, cover,
  file name/size/date, audio/video codec, bitrates, sample rate, resolution,
  aspect ratio, frame rate and picture metadata, read from the standard
  `#Play.Current.*` properties.
- **Integrity checks:**
  - content-hash duplicate detection (same size + MD5, different names
    included)
  - zero-byte files
  - music files with missing title/artist/album/genre tags
  - largest files and per-directory report
- **Actions:** refresh information, reorganize/rebuild music information.
- **Overlay window** (`INFO`) with current media metadata and cover.
- **Window IDs 7980 and 79800**, so existing MediaTip skins keep working.
- **Settings** (`MENU`) for folders, tag reading and auto-refresh.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual
installation.

1. Close MediaPortal.
2. Copy `Plugins\Windows\MediaTip.dll` to
   `<MediaPortal>\plugins\windows\MediaTip.dll`.
3. Use a skin that provides `MediaTip.xml` and `MediaTipOverlay.xml` (Titan,
   DefaultWideHD and the other maintained MediaPortal 1.39 skins do;
   third-party skins can add their own layouts using the control contract in
   `SKINNING.md`).
4. Enable **MediaTip** in the MediaPortal plugins list and open it from the
   home or plugins menu.
5. Open `MENU` and add the folders to scan.

TagLibSharp is part of MediaPortal 1.39 and is used for music tag reading; the
MPE1 declares a MediaPortal 1.39 dependency.

## Keys

- `REC` / `INFO` (in the main window): refresh information
- `INFO` (in the main window): open the overlay
- `MENU` / `CONTEXT MENU`: folder and option settings
- `OK` / `SELECT`: activate the focused action button
- `BACK`: leave the window or overlay

## Properties

Library summary:

```
#MediaTip.MusicHeadline, MusicSongCount, MusicArtistCount,
MusicAlbumArtistCount, MusicGenreCount
#MediaTip.MusicDirectory0Name, MusicDirectoryFileCount, MusicDirectorySize
#MediaTip.MusicGenre0..19Name, MusicGenre0..19Count, MusicGenre0..19Name.png
#MediaTip.VideoHeadline, VideoCount, VideoGenreCount
#MediaTip.VideoDirectory0Name, VideoDirectoryFileCount, VideoDirectorySize
#MediaTip.VideoGenre0..9Name, VideoGenre0..9Count, VideoGenre0..9Name.png
#MediaTip.PictureHeadline
#MediaTip.PictureDirectory0Name, PictureDirectoryFileCount, PictureDirectorySize
#MediaTip.AdditionalDirectory0..9Name, Headline, FileCount, Size
#MediaTip.Action, RefreshAction, ReorganizeAction
```

Current media:

```
#MediaTip.Headline, HeadlineImage
#MediaTip.Title, Artist, Album, Track, Year, Genre, Cover
#MediaTip.FileName, FileSize, Date
#MediaTip.AudioCodec, AudioType, AudioBitRate, AudioSamplingRate
#MediaTip.VideoCodec, VideoBitRate, AspectRatio, FrameRate, Resolution,
Dimension
#MediaTip.Geometry, CameraModel, CameraEquipment, ExposureTime,
ExposureCompensation, FStop, FlashMode, MeteringMode, Orientation,
ShutterSpeed
#MediaTip.DescriptionTitle, DescriptionArtist, DescriptionAlbum,
DescriptionTrack, DescriptionYear, DescriptionGenre, DescriptionDimension,
DescriptionGeometry, DescriptionCameraModel, DescriptionExposureTime,
DescriptionExposureCompensation, DescriptionFStop, DescriptionFlashMode,
DescriptionMeteringMode, DescriptionOrientation, DescriptionShutterSpeed,
DescriptionDirectoryFileCount, DescriptionDirectorySize
```

Additional properties provided by this rebuild:

```
#MediaTip.TotalFiles, TotalSize, Duplicates, ZeroByteFiles, MissingTags,
IntegrityStatus, ReportText, FooterText
```

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

Requires Windows, .NET Framework 4.x and MediaPortal 1.39 (TagLibSharp is
provided by MediaPortal).

The build writes `dist\MediaTip-2.1.2-AnyCPU.zip` and
`dist\MediaTip-2.1.2.mpe1` plus SHA256 files.

## Version

- Package: `2.1.2` (the package ships only `Plugins\Windows\MediaTip.dll`,
  no `%Skin%` files; the window layouts are maintained in the skin projects)

## Scope

This is a clean-room implementation. It performs file-level and tag-level
integrity checks. Database-specific checks and repairs for MovingPictures,
TVSeries or MyVideos are not included; those databases have plugin-specific
schemas and are outside this rebuild.

## Licence

GNU GPL v3. See `LICENSE`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (MediaTip, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![MediaTip - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![MediaTip - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![MediaTip - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![MediaTip - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
