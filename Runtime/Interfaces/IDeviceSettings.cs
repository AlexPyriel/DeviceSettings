using System;

namespace GDF.DeviceSettings
{
    /// <summary>
    /// The device's settings: read, change and reset any declared setting. A change applies at once and is saved once it
    /// has settled. A setting the player never changed reads its default.
    /// </summary>
    public interface IDeviceSettings
    {
        /// <summary>Raised after a setting's value changed, with the setting.</summary>
        public event Action<DeviceSetting> Changed;

        /// <summary>Reads an on/off setting.</summary>
        /// <param name="setting">The setting.</param>
        /// <returns>Its value.</returns>
        public bool Get(BoolSetting setting);

        /// <summary>Reads a stepped setting.</summary>
        /// <param name="setting">The setting.</param>
        /// <returns>Its value, on its scale.</returns>
        public int Get(PercentSetting setting);

        /// <summary>Reads an enum setting.</summary>
        /// <typeparam name="TEnum">Enum of the setting.</typeparam>
        /// <param name="setting">The setting.</param>
        /// <returns>Its value.</returns>
        public TEnum Get<TEnum>(EnumSetting<TEnum> setting) where TEnum : struct, Enum;

        /// <summary>Changes an on/off setting.</summary>
        /// <param name="setting">The setting.</param>
        /// <param name="value">New value.</param>
        public void Set(BoolSetting setting, bool value);

        /// <summary>Changes a stepped setting; the value is clamped into the scale and snapped to its step.</summary>
        /// <param name="setting">The setting.</param>
        /// <param name="value">New value.</param>
        public void Set(PercentSetting setting, int value);

        /// <summary>Changes an enum setting; an undefined value is ignored.</summary>
        /// <typeparam name="TEnum">Enum of the setting.</typeparam>
        /// <param name="setting">The setting.</param>
        /// <param name="value">New value.</param>
        public void Set<TEnum>(EnumSetting<TEnum> setting, TEnum value) where TEnum : struct, Enum;

        /// <summary>Returns one setting to its default.</summary>
        /// <param name="setting">The setting.</param>
        public void Reset(DeviceSetting setting);

        /// <summary>Returns every setting to its default.</summary>
        public void ResetAll();
    }
}
