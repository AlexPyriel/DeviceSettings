using UnityEngine;
using UnityEngine.UI;

namespace GDF.DeviceSettings.Components
{
    /// <summary>A UGUI <see cref="Toggle"/> bound to an on/off setting both ways.</summary>
    [RequireComponent(typeof(Toggle))]
    [AddComponentMenu("GDF/Device Settings/Setting Toggle")]
    public sealed class SettingToggle : SettingComponent<BoolSetting>
    {
        [SerializeField]
        [DeviceSettingId(typeof(BoolSetting))]
        [Tooltip("On/off setting the toggle shows and changes.")]
        private string _setting = "vibration";

        [SerializeField]
        [Tooltip("Toggle bound to the setting; the one on this object by default.")]
        private Toggle _toggle;

        /// <inheritdoc />
        protected override string SettingId => _setting;

        /// <inheritdoc />
        protected override void OnBound() => _toggle.onValueChanged.AddListener(OnToggled);

        /// <inheritdoc />
        protected override void OnUnbound() => _toggle.onValueChanged.RemoveListener(OnToggled);

        /// <inheritdoc />
        protected override void Refresh() => _toggle.SetIsOnWithoutNotify(Settings.Get(Setting));

        private void Reset() => _toggle = GetComponent<Toggle>();

        private void OnToggled(bool value)
        {
            if (Settings != null && Setting != null)
                Settings.Set(Setting, value);
        }
    }
}
