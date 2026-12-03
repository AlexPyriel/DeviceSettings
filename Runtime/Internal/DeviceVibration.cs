using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace GDF.DeviceSettings.Internal
{
    /// <summary>Default <see cref="IVibration"/>: <c>Handheld.Vibrate</c> on iOS and Android when vibration is on.</summary>
    public sealed class DeviceVibration : IVibration
    {
        private readonly IDeviceSettings _settings;

        /// <summary>Creates the vibration.</summary>
        /// <param name="settings">Settings with <see cref="StandardSettings.Vibration"/>.</param>
        [Preserve]
        public DeviceVibration(IDeviceSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>What a pulse does; tests replace it.</summary>
        internal Action Vibrate { get; set; } = VibrateDevice;

        /// <inheritdoc />
        public void Pulse()
        {
            if (_settings.Get(StandardSettings.Vibration))
                Vibrate();
        }

        private static void VibrateDevice()
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
    }
}
