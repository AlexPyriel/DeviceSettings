using GDF.Audio;
using GDF.Audio.Internal;
using GDF.DeviceSettings.Audio;
using GDF.DeviceSettings.Internal;
using NUnit.Framework;

namespace GDF.DeviceSettings.Tests.Audio
{
    /// <summary>The audio settings live in the device settings, and changes go both ways.</summary>
    public sealed class DeviceSettingsAudioTests
    {
        private DeviceSettingsService _settings;
        private AudioSettingsService _audio;
        private DeviceSettingsAudioSync _sync;

        [SetUp]
        public void SetUp()
        {
            _settings = new DeviceSettingsService(new InMemoryStorage());
            _settings.Set(StandardSettings.MusicVolume, 40);
            _audio = new AudioSettingsService(new DeviceSettingsAudioStore(_settings));
            _sync = new DeviceSettingsAudioSync(_settings, _audio);
        }

        [TearDown]
        public void TearDown()
        {
            _sync.Dispose();
            _audio.Dispose();
            _settings.Dispose();
        }

        [Test]
        public void Audio_StartsFromTheDeviceSettings()
        {
            Assert.That(_audio.GetVolume(EAudioBus.Music), Is.EqualTo(0.4f).Within(0.001f));
            Assert.That(_audio.GetVolume(EAudioBus.Master), Is.EqualTo(1f));
        }

        [Test]
        public void DeviceSettingChanges_ReachTheAudio()
        {
            _settings.Set(StandardSettings.SfxVolume, 25);
            _settings.Set(StandardSettings.MasterMuted, true);

            Assert.That(_audio.GetVolume(EAudioBus.Sfx), Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(_audio.IsMuted(EAudioBus.Master), Is.True);
        }

        [Test]
        public void AudioChanges_ReachTheDeviceSettings()
        {
            _audio.SetVolume(EAudioBus.Music, 0.7f);
            _audio.Dispose();

            Assert.That(_settings.Get(StandardSettings.MusicVolume), Is.EqualTo(70));
        }

        [Test]
        public void ResetAll_ResetsTheSound()
        {
            _settings.ResetAll();

            Assert.That(_audio.GetVolume(EAudioBus.Music), Is.EqualTo(1f));
        }
    }
}
