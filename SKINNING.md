# Skinning MediaTip

MediaTip uses two windows:

- `MediaTip.xml` – window ID `7980` (library summary)
- `MediaTipOverlay.xml` – window ID `79800` (current media metadata)

The plugin publishes all data as `#MediaTip.*` properties, so a skin only has
to place labels, an image and the action buttons.

## Installation strategy

The MPE1 installs:

- polished files for **Backdrop**, **Titan** and **Apollo**
- per-skin layouts for all 26 selectable MediaPortal 1.39 skins
  (`Skins\<skin>\MediaTip.xml` and `MediaTipOverlay.xml`, scaled from the
  generic layout to the skin reference resolution; stock skin-local files on
  DefaultWideHD, LCARS, PureVisionHD 1080 and PureVisionHD 1080 XMAS 2026 are
  installed `NeverOverwrite`; aMPed includes `aMPed.settings.xml`)
- a **generic fallback** via `GenericSkinFile` into every other installed skin
- generic media assets into every supported skin

The fallback files are installed with `NeverOverwrite`, so skin-specific files
always win. All included layouts use only `font10`, `font11`, `font12`,
`font14` and `font16`, which are present in all supported skins.

## Controls – MediaTip.xml (7980)

| ID | Type | Purpose |
| --- | --- | --- |
| 2 | `button` | refresh information |
| 3 | `button` | reorganize/rebuild music information |
| 3 | `textboxscrollup` | full report (`#MediaTip.ReportText`) |
| 0 | `label` | any label bound to `#MediaTip.*` properties |

## Controls – MediaTipOverlay.xml (79800)

| ID | Type | Purpose |
| --- | --- | --- |
| 10 | `fadelabel` | headline |
| 11 | `image` | headline image (`#MediaTip.HeadlineImage`) |
| 20 | `label` | file name, size and date |
| 21 | `label` | track, title and album |
| 22 | `label` | artist and year |
| 23 | `label` | genre |
| 24 | `label` | audio metadata |
| 25 | `image` | cover (`#MediaTip.Cover`) |
| 26 | `label` | video metadata |
| 27 | `label` | picture metadata |

## Properties

Library summary:

```
#MediaTip.MusicHeadline
#MediaTip.MusicSongCount
#MediaTip.MusicArtistCount
#MediaTip.MusicAlbumArtistCount
#MediaTip.MusicGenreCount
#MediaTip.MusicDirectory0Name
#MediaTip.MusicDirectoryFileCount
#MediaTip.MusicDirectorySize
#MediaTip.MusicGenre0..19Name
#MediaTip.MusicGenre0..19Count
#MediaTip.MusicGenre0..19Name.png

#MediaTip.VideoHeadline
#MediaTip.VideoCount
#MediaTip.VideoGenreCount
#MediaTip.VideoDirectory0Name
#MediaTip.VideoDirectoryFileCount
#MediaTip.VideoDirectorySize
#MediaTip.VideoGenre0..9Name
#MediaTip.VideoGenre0..9Count
#MediaTip.VideoGenre0..9Name.png

#MediaTip.PictureHeadline
#MediaTip.PictureDirectory0Name
#MediaTip.PictureDirectoryFileCount
#MediaTip.PictureDirectorySize

#MediaTip.AdditionalDirectory0..9Name
#MediaTip.AdditionalDirectory0..9Headline
#MediaTip.AdditionalDirectory0..9FileCount
#MediaTip.AdditionalDirectory0..9Size
```

Current media:

```
#MediaTip.Headline
#MediaTip.HeadlineImage
#MediaTip.Title
#MediaTip.Artist
#MediaTip.Album
#MediaTip.Track
#MediaTip.Year
#MediaTip.Genre
#MediaTip.Cover
#MediaTip.FileName
#MediaTip.FileSize
#MediaTip.Date
#MediaTip.Station
#MediaTip.DirectoryName
#MediaTip.DirectorySize
#MediaTip.DirectoryFileCount
#MediaTip.AudioCodec
#MediaTip.AudioType
#MediaTip.AudioBitRate
#MediaTip.AudioSamplingRate
#MediaTip.VideoCodec
#MediaTip.VideoBitRate
#MediaTip.AspectRatio
#MediaTip.FrameRate
#MediaTip.Resolution
#MediaTip.Dimension
#MediaTip.Geometry
#MediaTip.CameraModel
#MediaTip.CameraEquipment
#MediaTip.ExposureTime
#MediaTip.ExposureCompensation
#MediaTip.FStop
#MediaTip.FlashMode
#MediaTip.MeteringMode
#MediaTip.Orientation
#MediaTip.ShutterSpeed
```

Descriptions and status:

```
#MediaTip.DescriptionTitle
#MediaTip.DescriptionArtist
#MediaTip.DescriptionAlbum
#MediaTip.DescriptionTrack
#MediaTip.DescriptionYear
#MediaTip.DescriptionGenre
#MediaTip.DescriptionDimension
#MediaTip.DescriptionGeometry
#MediaTip.DescriptionCameraModel
#MediaTip.DescriptionExposureTime
#MediaTip.DescriptionExposureCompensation
#MediaTip.DescriptionFStop
#MediaTip.DescriptionFlashMode
#MediaTip.DescriptionMeteringMode
#MediaTip.DescriptionOrientation
#MediaTip.DescriptionShutterSpeed
#MediaTip.DescriptionDirectoryFileCount
#MediaTip.DescriptionDirectorySize
#MediaTip.Action
#MediaTip.RefreshAction
#MediaTip.ReorganizeAction
#MediaTip.TotalFiles
#MediaTip.TotalSize
#MediaTip.Duplicates
#MediaTip.ZeroByteFiles
#MediaTip.MissingTags
#MediaTip.IntegrityStatus
#MediaTip.ReportText
#MediaTip.FooterText
```

## Customising

1. Copy `Skins\Generic\MediaTip.xml` and `MediaTipOverlay.xml` into your skin
   folder.
2. Adjust positions, fonts and textures.
3. Keep the control IDs and types unchanged.
4. Do not change the window IDs.

The included layout uses `black.png` as background and does not depend on
skin-specific MediaTip media.
