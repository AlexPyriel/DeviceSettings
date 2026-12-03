using GDF.DeviceSettings.Components;
using GDF.DeviceSettings.Internal;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace GDF.DeviceSettings.Tests.Components
{
    /// <summary>The UGUI components show their setting and change it.</summary>
    public sealed class SettingComponentsTests
    {
        private DeviceSettingsService _settings;
        private GameObject _go;

        [SetUp]
        public void SetUp()
        {
            _settings = new DeviceSettingsService(new InMemoryStorage());
            _go = new GameObject("gdf-test-setting");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_go);
            _settings.Dispose();
        }

        [Test]
        public void Toggle_ShowsAndChangesTheSetting()
        {
            Toggle toggle = _go.AddComponent<Toggle>();
            SettingToggle binding = Bind<SettingToggle>("_toggle", toggle, "high_contrast");

            Assert.That(toggle.isOn, Is.False);
            toggle.isOn = true;
            Assert.That(_settings.Get(StandardSettings.HighContrast), Is.True);

            _settings.Set(StandardSettings.HighContrast, false);
            Assert.That(toggle.isOn, Is.False);
            Assert.That(binding, Is.Not.Null);
        }

        [Test]
        public void Slider_TakesTheScale_AndSnapsADraggedValue()
        {
            Slider slider = _go.AddComponent<Slider>();
            Bind<SettingSlider>("_slider", slider, "text_scale");

            Assert.That(slider.minValue, Is.EqualTo(80f));
            Assert.That(slider.maxValue, Is.EqualTo(150f));
            Assert.That(slider.value, Is.EqualTo(100f));

            slider.value = 117f;

            Assert.That(_settings.Get(StandardSettings.TextScale), Is.EqualTo(120));
            Assert.That(slider.value, Is.EqualTo(120f));
        }

        [Test]
        public void ScaledText_ScalesTheInspectorSize()
        {
            TextMeshProUGUI text = _go.AddComponent<TextMeshProUGUI>();
            text.fontSize = 20f;
            Bind<ScaledText>("_text", text, "text_scale");

            _settings.Set(StandardSettings.TextScale, 150);

            Assert.That(text.fontSize, Is.EqualTo(30f));
        }

        private T Bind<T>(string field, Object control, string settingId) where T : MonoBehaviour
        {
            T component = _go.AddComponent<T>();
            SerializedObject so = new(component);
            so.FindProperty(field).objectReferenceValue = control;
            so.FindProperty("_setting").stringValue = settingId;
            so.ApplyModifiedPropertiesWithoutUndo();
            (component as SettingComponent<BoolSetting>)?.Construct(_settings);
            (component as SettingComponent<PercentSetting>)?.Construct(_settings);
            return component;
        }
    }
}
