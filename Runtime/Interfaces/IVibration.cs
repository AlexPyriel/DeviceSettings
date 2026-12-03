namespace GDF.DeviceSettings
{
    /// <summary>Short haptic pulses that respect <see cref="StandardSettings.Vibration"/>.</summary>
    public interface IVibration
    {
        /// <summary>Plays one short pulse when vibration is on, on a device that has it.</summary>
        public void Pulse();
    }
}
