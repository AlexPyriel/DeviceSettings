# GDF Device Settings

Typed settings of the device for Unity, kept in `com.gdf.local-data-storage`: the standard ones almost every mobile
game has, and the game's own, declared the same way and stored in the same record. UGUI components show and change
them; the frame rate and vibration follow them; the sound settings of `com.gdf.audio` can live here too.

Package name: `com.gdf.device-settings`
Assembly names: `GDF.DeviceSettings`, `GDF.DeviceSettings.Audio`, `GDF.DeviceSettings.Components`,
`GDF.DeviceSettings.Installers.VContainer`, `GDF.DeviceSettings.Editor`

## Features

- Three kinds of setting: `BoolSetting` (on or off), `PercentSetting` (a stepped scale of whole numbers; a value is
  clamped and snapped) and `EnumSetting<TEnum>` (saved by name, so reordering the enum keeps old saves).
- `StandardSettings`: master, music and effects volume and mute, vibration, 30/60 fps, text size (80–150 %), high
  contrast, reduce motion. The game declares its own settings the same way.
- `IDeviceSettings`: `Get` and `Set` without allocation on reads, `Changed`, `Reset`, `ResetAll`. A setting the player
  never changed reads its default.
- One record in local data storage, written half a second after the last change (a dragged slider writes once), when
  the application loses focus, quits, or the service is disposed. Values of settings another build wrote are kept.
- `Application.targetFrameRate` follows `StandardSettings.FrameRate`; `IVibration.Pulse` plays only when vibration is on.
- With `com.gdf.audio` 5.0.0: the bus volumes and mutes live in the device settings and changes go both ways.
- UGUI components: `SettingToggle`, `SettingSlider`, `ScaledText`, `HighContrastColor`, with a list of the declared
  settings in the inspector.

## Requirements

- Unity `6000.0+`
- `com.gdf.local-data-storage` `6.0.0+`, `com.cysharp.unitask`, `com.unity.ugui` `2.0.0` (TextMeshPro)
- `jp.hadashikick.vcontainer` for the installer and the components
- `com.gdf.audio` `5.0.0+` for the sound bridge (optional)

## Installation (UPM via Git)

Add the package and its git-hosted dependencies to `Packages/manifest.json`. Package Manager reads only version
numbers from a package's own `dependencies`, so it cannot fetch git-hosted ones by itself; skip lines the project
already has:

```json
"com.gdf.device-settings": "https://github.com/AlexPyriel/DeviceSettings.git#v1.0.0",
"com.gdf.local-data-storage": "https://github.com/AlexPyriel/LocalDataStorage.git#v6.0.0",
"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask#2.5.11"
```

For development tracking (not recommended for production), use `#main` instead of a tag.

## Declaring settings

```csharp
public static class GameSettings
{
    public static readonly BoolSetting LeftHanded = new("left_handed", defaultValue: false);
    public static readonly PercentSetting HudScale = new("hud_scale", defaultValue: 100, min: 80, max: 140, step: 10);
    public static readonly EnumSetting<EColorMode> ColorMode = new("color_mode", EColorMode.Normal);
}
```

- The ID names the setting in the save: never change it once a build with it has shipped. Two settings with one ID
  are an error; the first one is kept.
- An enum setting needs an `int`-based enum.
- The inspector and the components find a setting by its ID. Keep the declaring class referenced from code, or mark
  it `[Preserve]`, so IL2CPP does not strip it.

## Reading and changing

```csharp
new LocalDataStorageVContainerInstaller().Install(builder);
new DeviceSettingsVContainerInstaller().Install(builder);

bool leftHanded = _settings.Get(GameSettings.LeftHanded);
_settings.Set(StandardSettings.TextScale, 120);
_settings.Changed += setting => { if (setting == GameSettings.HudScale) Relayout(); };
_settings.ResetAll();   // every setting back to its default
```

A change applies at once and raises `Changed`; setting the same value again does nothing. An undefined enum value is
ignored with a warning.

## UI

Add a component next to its UGUI control and pick the setting in the inspector:

| Component | Control | Setting |
|---|---|---|
| `SettingToggle` | `Toggle` | `BoolSetting`, both ways |
| `SettingSlider` | `Slider` | `PercentSetting`, both ways: the slider takes the scale, a dragged value snaps to the step |
| `ScaledText` | `TMP_Text` | `PercentSetting` (`text_scale` by default): the inspector size is 100 % |
| `HighContrastColor` | `Graphic` | `BoolSetting` (`high_contrast` by default): another color while it is on |

The components receive `IDeviceSettings` through VContainer: keep them in a scene of a lifetime scope with
auto-injection, or instantiate the prefab through the container. Other containers call `Construct` by hand.

## Sound through com.gdf.audio

With `com.gdf.audio` 5.0.0 or later the bridge assembly compiles, and the bus volumes and mutes live in
`StandardSettings`:

```csharp
new AudioVContainerInstaller().WithSettingsStore<DeviceSettingsAudioStore>().Install(builder);
builder.Register<DeviceSettingsAudioSync>(Lifetime.Singleton);
builder.RegisterBuildCallback(resolver => resolver.Resolve<DeviceSettingsAudioSync>());
```

The store makes the audio read and save its volumes here; the sync carries changes made through the device settings
(a `SettingSlider`, `ResetAll`) to the playing sound at once.

## Frame rate and vibration

The service applies `StandardSettings.FrameRate` to `Application.targetFrameRate` at start and on every change.
Watching whether a device holds 60 and falling back to 30 is the game's decision. `IVibration.Pulse()` calls
`Handheld.Vibrate` on iOS and Android while vibration is on.

## Using with Zenject / Reflex

The package ships only a VContainer installer. Other containers bind the public types:

```csharp
Container.Bind<IDeviceSettings>().To<GDF.DeviceSettings.Internal.DeviceSettingsService>().AsSingle();
Container.Bind<IVibration>().To<GDF.DeviceSettings.Internal.DeviceVibration>().AsSingle();
```

```csharp
builder.AddSingleton(typeof(GDF.DeviceSettings.Internal.DeviceSettingsService), typeof(IDeviceSettings));
builder.AddSingleton(typeof(GDF.DeviceSettings.Internal.DeviceVibration), typeof(IVibration));
```

Both assume `ILocalDataStorage` is bound as the `com.gdf.local-data-storage` README shows.

## Assembly Definition Notes

- `GDF.DeviceSettings` — the settings, the service and vibration.
- `GDF.DeviceSettings.Audio` — the sound bridge; compiles only with `com.gdf.audio` 5.0.0 or later.
- `GDF.DeviceSettings.Components` — the UGUI components; compiles only with VContainer.
- `GDF.DeviceSettings.Installers.VContainer` — the installer; compiles only with VContainer.
- `GDF.DeviceSettings.Editor` — the setting picker of the inspector.

## License

MIT. See `LICENSE.md`.
