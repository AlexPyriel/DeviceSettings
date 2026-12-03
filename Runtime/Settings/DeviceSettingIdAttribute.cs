using System;
using UnityEngine;

namespace GDF.DeviceSettings
{
    /// <summary>Shows a string field as a list of the declared settings of one kind in the inspector.</summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
    public sealed class DeviceSettingIdAttribute : PropertyAttribute
    {
        /// <summary>Creates the attribute.</summary>
        /// <param name="kind">Kind of setting the list shows: <see cref="BoolSetting"/>, <see cref="PercentSetting"/> or a closed <see cref="EnumSetting{TEnum}"/>.</param>
        public DeviceSettingIdAttribute(Type kind)
        {
            Kind = kind;
        }

        /// <summary>Kind of setting the list shows.</summary>
        public Type Kind { get; }
    }
}
