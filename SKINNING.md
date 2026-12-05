# Skinning MediaTip

The plugin loads `GUIGraphicsContext.Skin + "\\MediaTip.xml"`.

## Installation strategy

The MPE1 installs polished files for DefaultWideHD, Backdrop, Titan, Apollo and
PureVisionHD 1080 (+ XMAS), and a generic fallback via `GenericSkinFile` into
every other installed skin. Generic files use `NeverOverwrite`.

The generic fallback uses `font12` and `MediaTip_panel.png` / `MediaTip_focus.png`.

## Window ID

`3366`

## Controls

- `3` `listcontrol` – report rows
- `4` `textboxscrollup` – details
- `5` `label` – header
- `6` `label` – status

## Customising

Copy `Skins\Generic\MediaTip.xml` into the skin folder, adjust positions/fonts/
textures, and keep the control IDs and types unchanged.
