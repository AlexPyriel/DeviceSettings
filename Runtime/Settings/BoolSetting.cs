namespace GDF.DeviceSettings
{
    /// <summary>A setting that is on or off: vibration, high contrast, the left-handed layout.</summary>
    public sealed class BoolSetting : DeviceSetting
    {
        /// <summary>Declares the setting.</summary>
        /// <param name="id">ID in the save.</param>
        /// <param name="defaultValue">Value until the player changes it.</param>
        public BoolSetting(string id, bool defaultValue)
            : base(id)
        {
            Default = defaultValue;
        }

        /// <summary>Value until the player changes it.</summary>
        public bool Default { get; }

        internal override int DefaultValue => Default ? 1 : 0;

        internal override int Normalize(int value) => value != 0 ? 1 : 0;

        internal override string ToText(int value) => value != 0 ? "true" : "false";

        internal override bool TryParse(string text, out int value)
        {
            bool parsed = bool.TryParse(text, out bool flag);
            value = flag ? 1 : 0;
            return parsed;
        }
    }
}
