using System.Collections.Generic;
using GDF.DeviceSettings.Data;
using GDF.DeviceSettings.Internal;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GDF.DeviceSettings.Tests.EditMode
{
    /// <summary>Defaults, scales, enums, the game's own settings, saving, unknown values, resets and the frame rate.</summary>
    public sealed class DeviceSettingsServiceTests
    {
        private InMemoryStorage _storage;
        private DeviceSettingsService _settings;
        private int _frameRateBefore;

        [SetUp]
        public void SetUp()
        {
            _frameRateBefore = Application.targetFrameRate;
            _storage = new InMemoryStorage();
            _settings = new DeviceSettingsService(_storage);
        }

        [TearDown]
        public void TearDown()
        {
            _settings.Dispose();
            Application.targetFrameRate = _frameRateBefore;
        }

        [Test]
        public void UnchangedSettings_ReadTheirDefaults()
        {
            Assert.That(_settings.Get(StandardSettings.Vibration), Is.True);
            Assert.That(_settings.Get(StandardSettings.TextScale), Is.EqualTo(100));
            Assert.That(_settings.Get(StandardSettings.FrameRate), Is.EqualTo(EFrameRate.Thirty));
            Assert.That(_settings.Get(GameSettings.ColorMode), Is.EqualTo(EColorMode.Normal));
        }

        [Test]
        public void PercentValues_SnapToTheScale()
        {
            _settings.Set(StandardSettings.TextScale, 87);
            Assert.That(_settings.Get(StandardSettings.TextScale), Is.EqualTo(90));

            _settings.Set(StandardSettings.TextScale, 400);
            Assert.That(_settings.Get(StandardSettings.TextScale), Is.EqualTo(150));
        }

        [Test]
        public void EnumValues_SetAndRefuseUndefined()
        {
            _settings.Set(GameSettings.ColorMode, EColorMode.Protanopia);
            LogAssert.Expect(LogType.Warning, "[GDF.DeviceSettings] 7 is not a value of 'test_color_mode'; ignored.");

            _settings.Set(GameSettings.ColorMode, (EColorMode)7);

            Assert.That(_settings.Get(GameSettings.ColorMode), Is.EqualTo(EColorMode.Protanopia));
        }

        [Test]
        public void Changed_IsRaisedOncePerRealChange()
        {
            List<DeviceSetting> changes = new();
            _settings.Changed += changes.Add;

            _settings.Set(GameSettings.LeftHanded, true);
            _settings.Set(GameSettings.LeftHanded, true);

            Assert.That(changes, Is.EqualTo(new DeviceSetting[] { GameSettings.LeftHanded }));
        }

        [Test]
        public void Flush_SavesText_AndANewServiceReadsIt()
        {
            _settings.Set(GameSettings.HudScale, 120);
            _settings.Set(GameSettings.ColorMode, EColorMode.Deuteranopia);
            _settings.Flush();

            Assert.That(_storage.TryLoad(out DeviceSettingsData data), Is.True);
            Assert.That(data.Values["test_hud_scale"], Is.EqualTo("120"));
            Assert.That(data.Values["test_color_mode"], Is.EqualTo("Deuteranopia"));
            using DisposableSettings reloaded = new(new DeviceSettingsService(_storage));
            Assert.That(reloaded.Service.Get(GameSettings.HudScale), Is.EqualTo(120));
            Assert.That(reloaded.Service.Get(GameSettings.ColorMode), Is.EqualTo(EColorMode.Deuteranopia));
        }

        [Test]
        public void UnknownAndUnreadableValues_AreKeptOnSave()
        {
            _storage.Save(new DeviceSettingsData { Values = { ["from_a_newer_build"] = "abc", ["text_scale"] = "big" } });
            using DisposableSettings settings = new(new DeviceSettingsService(_storage));

            Assert.That(settings.Service.Get(StandardSettings.TextScale), Is.EqualTo(100));
            settings.Service.Set(StandardSettings.Vibration, false);
            settings.Service.Flush();

            Assert.That(_storage.TryLoad(out DeviceSettingsData data), Is.True);
            Assert.That(data.Values["from_a_newer_build"], Is.EqualTo("abc"));
            Assert.That(data.Values["text_scale"], Is.EqualTo("big"));
            Assert.That(data.Values["vibration"], Is.EqualTo("false"));
        }

        [Test]
        public void ResetAll_ReturnsDefaults_AndReportsWhatChanged()
        {
            _settings.Set(StandardSettings.HighContrast, true);
            _settings.Set(StandardSettings.TextScale, 120);
            List<DeviceSetting> changes = new();
            _settings.Changed += changes.Add;

            _settings.ResetAll();

            Assert.That(_settings.Get(StandardSettings.HighContrast), Is.False);
            Assert.That(_settings.Get(StandardSettings.TextScale), Is.EqualTo(100));
            Assert.That(changes, Is.EquivalentTo(new DeviceSetting[] { StandardSettings.HighContrast, StandardSettings.TextScale }));
        }

        [Test]
        public void ClearedStorage_ReturnsDefaults()
        {
            _settings.Set(StandardSettings.ReduceMotion, true);

            _storage.DeleteAll();

            Assert.That(_settings.Get(StandardSettings.ReduceMotion), Is.False);
        }

        [Test]
        public void FrameRate_IsApplied()
        {
            _settings.Set(StandardSettings.FrameRate, EFrameRate.Sixty);
            Assert.That(Application.targetFrameRate, Is.EqualTo(60));

            _settings.Reset(StandardSettings.FrameRate);
            Assert.That(Application.targetFrameRate, Is.EqualTo(30));
        }

        [Test]
        public void Registry_FindsTheGamesSettingsByIdAndRefusesADuplicateId()
        {
            Assert.That(DeviceSettingRegistry.TryFind("test_hud_scale", out DeviceSetting found), Is.True);
            Assert.That(found, Is.SameAs(GameSettings.HudScale));

            LogAssert.Expect(LogType.Error, "[GDF.DeviceSettings] Two settings share the ID 'vibration'; the first one is kept.");
            BoolSetting duplicate = new("vibration", false);

            Assert.That(DeviceSettingRegistry.TryFind("vibration", out DeviceSetting kept) && kept != duplicate, Is.True);
        }

        [Test]
        public void Vibration_PulsesOnlyWhenOn()
        {
            DeviceVibration vibration = new(_settings);
            int pulses = 0;
            vibration.Vibrate = () => pulses++;

            vibration.Pulse();
            _settings.Set(StandardSettings.Vibration, false);
            vibration.Pulse();

            Assert.That(pulses, Is.EqualTo(1));
        }

        private sealed class DisposableSettings : System.IDisposable
        {
            public DisposableSettings(DeviceSettingsService service) => Service = service;

            public DeviceSettingsService Service { get; }

            public void Dispose() => Service.Dispose();
        }
    }
}
