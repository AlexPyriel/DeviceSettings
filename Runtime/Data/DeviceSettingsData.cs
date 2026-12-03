using System;
using System.Collections.Generic;
using GDF.LocalDataStorage;

namespace GDF.DeviceSettings.Data
{
    /// <summary>The device's settings as stored: values by setting ID, as text. Values of settings this build does not know are kept.</summary>
    [Serializable]
    public sealed class DeviceSettingsData : LocalData
    {
        /// <summary>Values the player changed, by setting ID.</summary>
        public Dictionary<string, string> Values = new();
    }
}
