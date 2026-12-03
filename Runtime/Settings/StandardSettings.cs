namespace GDF.DeviceSettings
{
    /// <summary>
    /// Settings almost every mobile game has. A game declares its own settings the same way, in its own static class:
    /// <c>public static readonly BoolSetting LeftHanded = new("left_handed", false);</c>
    /// </summary>
    public static class StandardSettings
    {
        /// <summary>Overall volume, percent; 100 by default.</summary>
        public static readonly PercentSetting MasterVolume = new("master_volume", 100);

        /// <summary>Music volume, percent; 100 by default.</summary>
        public static readonly PercentSetting MusicVolume = new("music_volume", 100);

        /// <summary>Effects volume, percent; 100 by default.</summary>
        public static readonly PercentSetting SfxVolume = new("sfx_volume", 100);

        /// <summary>Whether all sound is muted.</summary>
        public static readonly BoolSetting MasterMuted = new("master_muted", false);

        /// <summary>Whether music is muted.</summary>
        public static readonly BoolSetting MusicMuted = new("music_muted", false);

        /// <summary>Whether effects are muted.</summary>
        public static readonly BoolSetting SfxMuted = new("sfx_muted", false);

        /// <summary>Whether short haptic pulses play; on by default.</summary>
        public static readonly BoolSetting Vibration = new("vibration", true);

        /// <summary>Frame rate the game aims at; 30 by default. Applied to <c>Application.targetFrameRate</c>.</summary>
        public static readonly EnumSetting<EFrameRate> FrameRate = new("frame_rate", EFrameRate.Thirty);

        /// <summary>Size of the texts, percent: 80–150 in steps of 10, 100 by default.</summary>
        public static readonly PercentSetting TextScale = new("text_scale", 100, 80, 150, 10);

        /// <summary>Whether high contrast is on.</summary>
        public static readonly BoolSetting HighContrast = new("high_contrast", false);

        /// <summary>Whether reduce motion is on: fewer camera moves, shakes and animated backgrounds.</summary>
        public static readonly BoolSetting ReduceMotion = new("reduce_motion", false);
    }
}
