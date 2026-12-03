using TMPro;
using UnityEngine;

namespace GDF.DeviceSettings.Components
{
    /// <summary>
    /// Scales a TextMeshPro label by a percent setting, <see cref="StandardSettings.TextScale"/> by default: the size set
    /// in the inspector is 100 %.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    [AddComponentMenu("GDF/Device Settings/Scaled Text")]
    public sealed class ScaledText : SettingComponent<PercentSetting>
    {
        private const float PERCENT = 100f;

        [SerializeField]
        [DeviceSettingId(typeof(PercentSetting))]
        [Tooltip("Percent setting that scales the label.")]
        private string _setting = "text_scale";

        [SerializeField]
        [Tooltip("Label to scale; the one on this object by default.")]
        private TMP_Text _text;

        [SerializeField]
        [Tooltip("Font size at 100 %. Taken from the label when left at zero.")]
        private float _baseSize;

        /// <inheritdoc />
        protected override string SettingId => _setting;

        /// <inheritdoc />
        protected override void Refresh()
        {
            if (_baseSize <= 0f)
                _baseSize = _text.fontSize;

            _text.fontSize = _baseSize * Settings.Get(Setting) / PERCENT;
        }

        private void Reset() => _text = GetComponent<TMP_Text>();
    }
}
