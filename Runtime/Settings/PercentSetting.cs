using System;
using System.Globalization;

namespace GDF.DeviceSettings
{
    /// <summary>
    /// A setting on a stepped scale of whole numbers: a volume, a text size, a panel opacity. A value is clamped into the
    /// scale and snapped to its step from the minimum, so a saved value never drifts off a step.
    /// </summary>
    public sealed class PercentSetting : DeviceSetting
    {
        /// <summary>Declares the setting.</summary>
        /// <param name="id">ID in the save.</param>
        /// <param name="defaultValue">Value until the player changes it; snapped to the scale.</param>
        /// <param name="min">Smallest value.</param>
        /// <param name="max">Largest value.</param>
        /// <param name="step">Step from the minimum; above zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">A step of zero or less, or a maximum below the minimum.</exception>
        public PercentSetting(string id, int defaultValue, int min = 0, int max = 100, int step = 1)
            : base(id)
        {
            if (step <= 0)
                throw new ArgumentOutOfRangeException(nameof(step), step, "The step must be above zero.");

            if (max < min)
                throw new ArgumentOutOfRangeException(nameof(max), max, "The maximum cannot be below the minimum.");

            Min = min;
            Max = max;
            Step = step;
            Default = Snap(defaultValue);
        }

        /// <summary>Value until the player changes it.</summary>
        public int Default { get; }

        /// <summary>Smallest value.</summary>
        public int Min { get; }

        /// <summary>Largest value.</summary>
        public int Max { get; }

        /// <summary>Step from the minimum.</summary>
        public int Step { get; }

        internal override int DefaultValue => Default;

        /// <summary>The nearest value of the scale.</summary>
        /// <param name="value">Any value.</param>
        /// <returns>The value clamped into the scale and snapped to its step.</returns>
        public int Snap(int value)
        {
            int clamped = Math.Clamp(value, Min, Max);
            int steps = (int)Math.Round((clamped - Min) / (double)Step, MidpointRounding.AwayFromZero);
            return Math.Min(Max, Min + steps * Step);
        }

        internal override int Normalize(int value) => Snap(value);

        internal override string ToText(int value) => value.ToString(CultureInfo.InvariantCulture);

        internal override bool TryParse(string text, out int value) =>
            int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }
}
