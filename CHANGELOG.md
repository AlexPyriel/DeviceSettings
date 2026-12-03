# Changelog

## [1.0.0] - 2026-12-03

First release: typed device settings in com.gdf.local-data-storage, standard ones and the game's own declared the
same way, with UGUI components and a bridge to com.gdf.audio.

### Added

- `BoolSetting`, `PercentSetting` (a stepped scale) and `EnumSetting<TEnum>` (saved by name), declared as static
  fields; `StandardSettings`: volumes and mutes, vibration, 30/60 fps, text size, high contrast, reduce motion.
- `IDeviceSettings`: `Get`, `Set`, `Changed`, `Reset`, `ResetAll`; one record in local data storage, written once a
  change settles and on focus loss; values of other builds kept.
- `Application.targetFrameRate` follows the frame-rate setting; `IVibration.Pulse` respects vibration.
- `DeviceSettingsAudioStore` and `DeviceSettingsAudioSync` (compiled with com.gdf.audio 5.0.0): the bus volumes live
  in the device settings and changes go both ways.
- `SettingToggle`, `SettingSlider`, `ScaledText`, `HighContrastColor` with a setting picker in the inspector.
  VContainer installer.
