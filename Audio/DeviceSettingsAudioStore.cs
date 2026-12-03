using System;
using GDF.Audio;
using UnityEngine;
using UnityEngine.Scripting;

namespace GDF.DeviceSettings.Audio
{
    /// <summary>
    /// <see cref="IAudioSettingsStore"/> over the device settings: the bus volumes and mute flags of <c>com.gdf.audio</c>
    /// live in <see cref="StandardSettings"/>, so one record holds every setting and <c>ResetAll</c> resets sound too.
    /// Register it with <c>AudioVContainerInstaller.WithSettingsStore&lt;DeviceSettingsAudioStore&gt;()</c> and add
    /// <see cref="DeviceSettingsAudioSync"/>, which carries changes made through the device settings to the audio.
    /// </summary>
    public sealed class DeviceSettingsAudioStore : IAudioSettingsStore, IDisposable
    {
        private const float PERCENT = 100f;

        private readonly IDeviceSettings _settings;

        /// <summary>
        /// Never raised: a reset of the device settings reaches the audio setting by setting, through
        /// <see cref="DeviceSettingsAudioSync"/>.
        /// </summary>
        public event Action Cleared
        {
            add { }
            remove { }
        }

        /// <summary>Creates the store.</summary>
        /// <param name="settings">The device settings.</param>
        [Preserve]
        public DeviceSettingsAudioStore(IDeviceSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <inheritdoc />
        public bool TryLoad(out AudioSettingsData data)
        {
            data = new AudioSettingsData
            {
                MasterVolume = _settings.Get(StandardSettings.MasterVolume) / PERCENT,
                MusicVolume = _settings.Get(StandardSettings.MusicVolume) / PERCENT,
                SfxVolume = _settings.Get(StandardSettings.SfxVolume) / PERCENT,
                MasterMuted = _settings.Get(StandardSettings.MasterMuted),
                MusicMuted = _settings.Get(StandardSettings.MusicMuted),
                SfxMuted = _settings.Get(StandardSettings.SfxMuted),
            };
            return true;
        }

        /// <inheritdoc />
        public void Save(AudioSettingsData data)
        {
            if (data == null)
                return;

            _settings.Set(StandardSettings.MasterVolume, Mathf.RoundToInt(data.MasterVolume * PERCENT));
            _settings.Set(StandardSettings.MusicVolume, Mathf.RoundToInt(data.MusicVolume * PERCENT));
            _settings.Set(StandardSettings.SfxVolume, Mathf.RoundToInt(data.SfxVolume * PERCENT));
            _settings.Set(StandardSettings.MasterMuted, data.MasterMuted);
            _settings.Set(StandardSettings.MusicMuted, data.MusicMuted);
            _settings.Set(StandardSettings.SfxMuted, data.SfxMuted);
        }

        /// <summary>Nothing to release; the audio service unsubscribes itself.</summary>
        public void Dispose()
        {
        }
    }
}
