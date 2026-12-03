using System;
using Unity.Collections.LowLevel.Unsafe;

namespace GDF.DeviceSettings
{
    /// <summary>
    /// A setting that is one of the values of an enum: a frame rate, a color mode. The save keeps the value's name, so
    /// reordering the enum keeps old saves; a name this build does not know falls back to the default.
    /// </summary>
    /// <typeparam name="TEnum">Enum with an <see cref="int"/> underlying type.</typeparam>
    public sealed class EnumSetting<TEnum> : DeviceSetting
        where TEnum : struct, Enum
    {
        /// <summary>Declares the setting.</summary>
        /// <param name="id">ID in the save.</param>
        /// <param name="defaultValue">Value until the player changes it.</param>
        /// <exception cref="ArgumentException"><typeparamref name="TEnum"/> is not based on <see cref="int"/>.</exception>
        public EnumSetting(string id, TEnum defaultValue)
            : base(id)
        {
            if (Enum.GetUnderlyingType(typeof(TEnum)) != typeof(int))
                throw new ArgumentException($"{typeof(TEnum).Name} must be based on int.", nameof(defaultValue));

            Default = defaultValue;
        }

        /// <summary>Value until the player changes it.</summary>
        public TEnum Default { get; }

        internal override int DefaultValue => ToInt(Default);

        internal static int ToInt(TEnum value) => UnsafeUtility.As<TEnum, int>(ref value);

        internal static TEnum FromInt(int value) => UnsafeUtility.As<int, TEnum>(ref value);

        internal override bool IsValid(int value) => Enum.IsDefined(typeof(TEnum), FromInt(value));

        internal override int Normalize(int value) => IsValid(value) ? value : DefaultValue;

        internal override string ToText(int value) => FromInt(value).ToString();

        internal override bool TryParse(string text, out int value)
        {
            bool parsed = Enum.TryParse(text, false, out TEnum named) && Enum.IsDefined(typeof(TEnum), named);
            value = parsed ? ToInt(named) : DefaultValue;
            return parsed;
        }
    }
}
