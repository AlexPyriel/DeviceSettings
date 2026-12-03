using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace GDF.DeviceSettings.Editor
{
    /// <summary>Draws a <see cref="DeviceSettingIdAttribute"/> field as a list of the declared settings of its kind.</summary>
    [CustomPropertyDrawer(typeof(DeviceSettingIdAttribute))]
    public sealed class DeviceSettingIdDrawer : PropertyDrawer
    {
        /// <inheritdoc />
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.String)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            DeviceSettingIdAttribute settingId = (DeviceSettingIdAttribute)attribute;
            List<string> ids = new();
            foreach (DeviceSetting setting in DeviceSettingRegistry.All)
            {
                if (settingId.Kind == null || settingId.Kind.IsInstanceOfType(setting))
                    ids.Add(setting.Id);
            }

            ids.Sort(System.StringComparer.Ordinal);
            string current = property.stringValue;
            if (!string.IsNullOrEmpty(current) && !ids.Contains(current))
                ids.Insert(0, current + " (unknown)");

            int index = Mathf.Max(0, ids.FindIndex(id => id == current || id == current + " (unknown)"));
            EditorGUI.BeginProperty(position, label, property);
            int chosen = EditorGUI.Popup(position, label.text, index, ids.ToArray());
            if (chosen != index && chosen >= 0 && chosen < ids.Count && !ids[chosen].EndsWith(" (unknown)"))
                property.stringValue = ids[chosen];

            EditorGUI.EndProperty();
        }
    }
}
