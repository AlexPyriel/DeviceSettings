using UnityEngine;
using UnityEngine.UI;

namespace GDF.DeviceSettings.Components
{
    /// <summary>
    /// A UGUI <see cref="Slider"/> bound to a stepped setting both ways: the slider takes the setting's scale in whole
    /// numbers, and a dragged value is snapped to the step.
    /// </summary>
    [RequireComponent(typeof(Slider))]
    [AddComponentMenu("GDF/Device Settings/Setting Slider")]
    public sealed class SettingSlider : SettingComponent<PercentSetting>
    {
        [SerializeField]
        [DeviceSettingId(typeof(PercentSetting))]
        [Tooltip("Stepped setting the slider shows and changes.")]
        private string _setting = "master_volume";

        [SerializeField]
        [Tooltip("Slider bound to the setting; the one on this object by default.")]
        private Slider _slider;

        private bool _refreshing;

        /// <inheritdoc />
        protected override string SettingId => _setting;

        /// <inheritdoc />
        protected override void OnBound() => _slider.onValueChanged.AddListener(OnSlid);

        /// <inheritdoc />
        protected override void OnUnbound() => _slider.onValueChanged.RemoveListener(OnSlid);

        /// <inheritdoc />
        protected override void Refresh()
        {
            // Changing the range makes the slider report its clamped value; that is not the player's change.
            _refreshing = true;
            try
            {
                _slider.wholeNumbers = true;
                _slider.minValue = Setting.Min;
                _slider.maxValue = Setting.Max;
                _slider.SetValueWithoutNotify(Settings.Get(Setting));
            }
            finally
            {
                _refreshing = false;
            }
        }

        private void Reset() => _slider = GetComponent<Slider>();

        private void OnSlid(float value)
        {
            if (_refreshing || Settings == null || Setting == null)
                return;

            Settings.Set(Setting, Mathf.RoundToInt(value));
            _slider.SetValueWithoutNotify(Settings.Get(Setting));
        }
    }
}
