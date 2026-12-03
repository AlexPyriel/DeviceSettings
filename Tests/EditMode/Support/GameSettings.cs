namespace GDF.DeviceSettings.Tests.EditMode
{
    /// <summary>Settings a game declares itself, the same way as the standard ones.</summary>
    internal static class GameSettings
    {
        public static readonly BoolSetting LeftHanded = new("test_left_handed", false);

        public static readonly PercentSetting HudScale = new("test_hud_scale", 100, 80, 140, 10);

        public static readonly EnumSetting<EColorMode> ColorMode = new("test_color_mode", EColorMode.Normal);
    }
}
