using System;

namespace GDF.DeviceSettings
{
    /// <summary>
    /// One setting of the device: an ID that names it in the save and its default value. Declare each setting once, as a
    /// <c>static readonly</c> field, with <see cref="BoolSetting"/>, <see cref="PercentSetting"/> or
    /// <see cref="EnumSetting{TEnum}"/>; the standard ones are in <see cref="StandardSettings"/>. Values are kept as
    /// whole numbers in memory and as text in the save.
    /// </summary>
    public abstract class DeviceSetting
    {
        /// <summary>Declares the setting and makes it findable by its ID.</summary>
        /// <param name="id">ID in the save; never change it once a build with it has shipped.</param>
        /// <exception cref="ArgumentException">The ID is empty.</exception>
        protected DeviceSetting(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("A setting needs an ID.", nameof(id));

            Id = id.Trim();
            DeviceSettingRegistry.Add(this);
        }

        /// <summary>ID in the save.</summary>
        public string Id { get; }

        /// <summary>Default value as a whole number.</summary>
        internal abstract int DefaultValue { get; }

        /// <summary>Whether a value can be set at all; an enum setting refuses an undefined value.</summary>
        internal virtual bool IsValid(int value) => true;

        /// <summary>The nearest valid value.</summary>
        internal abstract int Normalize(int value);

        /// <summary>Value as stored in the save.</summary>
        internal abstract string ToText(int value);

        /// <summary>Reads a stored value; <see langword="false"/> for text this build does not understand.</summary>
        internal abstract bool TryParse(string text, out int value);

        /// <inheritdoc />
        public override string ToString() => Id;
    }
}
