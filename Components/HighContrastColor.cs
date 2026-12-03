using UnityEngine;
using UnityEngine.UI;

namespace GDF.DeviceSettings.Components
{
    /// <summary>
    /// Gives a UGUI <see cref="Graphic"/> another color while an on/off setting is on, <see cref="StandardSettings.HighContrast"/>
    /// by default; the color set in the inspector shows otherwise.
    /// </summary>
    [RequireComponent(typeof(Graphic))]
    [AddComponentMenu("GDF/Device Settings/High Contrast Color")]
    public sealed class HighContrastColor : SettingComponent<BoolSetting>
    {
        [SerializeField]
        [DeviceSettingId(typeof(BoolSetting))]
        [Tooltip("On/off setting that switches the color.")]
        private string _setting = "high_contrast";

        [SerializeField]
        [Tooltip("Graphic to color; the one on this object by default.")]
        private Graphic _graphic;

        [SerializeField]
        [Tooltip("Color while the setting is on.")]
        private Color _contrastColor = Color.white;

        private Color _normalColor;
        private bool _captured;

        /// <inheritdoc />
        protected override string SettingId => _setting;

        /// <inheritdoc />
        protected override void Refresh()
        {
            if (!_captured)
            {
                _normalColor = _graphic.color;
                _captured = true;
            }

            _graphic.color = Settings.Get(Setting) ? _contrastColor : _normalColor;
        }

        private void Reset() => _graphic = GetComponent<Graphic>();
    }
}
