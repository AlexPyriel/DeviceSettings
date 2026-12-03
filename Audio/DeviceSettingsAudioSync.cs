using System;
using GDF.Audio;
using UnityEngine.Scripting;

namespace GDF.DeviceSettings.Audio
{
    /// <summary>
    /// Carries changes of the sound settings made through <see cref="IDeviceSettings"/> (a <c>SettingSlider</c>, a reset)
    /// to <see cref="IAudioSettingsService"/>, so the playing sound follows at once. Changes made through the audio
    /// service already reach the device settings through <see cref="DeviceSettingsAudioStore"/>. Create it once after
    /// the container is built, for example with <c>RegisterBuildCallback</c>.
    /// </summary>
    public sealed class DeviceSettingsAudioSync : IDisposable
    {
        private const float PERCENT = 100f;

        private readonly IDeviceSettings _settings;
        private readonly IAudioSettingsService _audio;

        /// <summary>Starts following the sound settings.</summary>
        /// <param name="settings">The device settings.</param>
        /// <param name="audio">The audio settings.</param>
        [Preserve]
        public DeviceSettingsAudioSync(IDeviceSettings settings, IAudioSettingsService audio)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _audio = audio ?? throw new ArgumentNullException(nameof(audio));
            _settings.Changed += OnChanged;
        }

        /// <summary>Stops following.</summary>
        public void Dispose() => _settings.Changed -= OnChanged;

        private void OnChanged(DeviceSetting setting)
        {
            if (ReferenceEquals(setting, StandardSettings.MasterVolume))
                _audio.SetVolume(EAudioBus.Master, _settings.Get(StandardSettings.MasterVolume) / PERCENT);
            else if (ReferenceEquals(setting, StandardSettings.MusicVolume))
                _audio.SetVolume(EAudioBus.Music, _settings.Get(StandardSettings.MusicVolume) / PERCENT);
            else if (ReferenceEquals(setting, StandardSettings.SfxVolume))
                _audio.SetVolume(EAudioBus.Sfx, _settings.Get(StandardSettings.SfxVolume) / PERCENT);
            else if (ReferenceEquals(setting, StandardSettings.MasterMuted))
                _audio.SetMuted(EAudioBus.Master, _settings.Get(StandardSettings.MasterMuted));
            else if (ReferenceEquals(setting, StandardSettings.MusicMuted))
                _audio.SetMuted(EAudioBus.Music, _settings.Get(StandardSettings.MusicMuted));
            else if (ReferenceEquals(setting, StandardSettings.SfxMuted))
                _audio.SetMuted(EAudioBus.Sfx, _settings.Get(StandardSettings.SfxMuted));
        }
    }
}
