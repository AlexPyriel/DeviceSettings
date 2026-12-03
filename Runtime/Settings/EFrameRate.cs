namespace GDF.DeviceSettings
{
    /// <summary>Frame rate the game aims at; the value is the target in frames a second.</summary>
    public enum EFrameRate
    {
        /// <summary>30 frames a second: cooler and longer on battery.</summary>
        Thirty = 30,

        /// <summary>60 frames a second: smoother on devices that hold it.</summary>
        Sixty = 60,
    }
}
