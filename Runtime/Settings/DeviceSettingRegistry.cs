using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace GDF.DeviceSettings
{
    /// <summary>
    /// Every declared setting by ID, so components and the inspector can name a setting by its ID. A setting registers
    /// itself when its declaring class is first used; a lookup of an unknown ID first touches every static setting field
    /// of the loaded assemblies once.
    /// </summary>
    internal static class DeviceSettingRegistry
    {
        private static readonly Dictionary<string, DeviceSetting> Settings = new(StringComparer.Ordinal);
        private static bool _scanned;

        public static IReadOnlyCollection<DeviceSetting> All
        {
            get
            {
                Scan();
                return Settings.Values;
            }
        }

        public static void Add(DeviceSetting setting)
        {
            if (Settings.TryGetValue(setting.Id, out DeviceSetting existing) && !ReferenceEquals(existing, setting))
            {
                Debug.LogError($"[GDF.DeviceSettings] Two settings share the ID '{setting.Id}'; the first one is kept.");
                return;
            }

            Settings[setting.Id] = setting;
        }

        public static bool TryFind(string id, out DeviceSetting setting)
        {
            if (string.IsNullOrEmpty(id))
            {
                setting = null;
                return false;
            }

            if (Settings.TryGetValue(id, out setting))
                return true;

            Scan();
            return Settings.TryGetValue(id, out setting);
        }

        private static void Scan()
        {
            if (_scanned)
                return;

            _scanned = true;
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic || IsFramework(assembly.GetName().Name))
                    continue;

                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException exception)
                {
                    types = exception.Types;
                }

                foreach (Type type in types)
                {
                    if (type == null || type.IsGenericTypeDefinition)
                        continue;

                    foreach (FieldInfo field in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (typeof(DeviceSetting).IsAssignableFrom(field.FieldType))
                            field.GetValue(null);
                    }
                }
            }
        }

        private static bool IsFramework(string name) =>
            name.StartsWith("Unity", StringComparison.Ordinal) || name.StartsWith("System", StringComparison.Ordinal)
            || name.StartsWith("mscorlib", StringComparison.Ordinal) || name.StartsWith("Mono.", StringComparison.Ordinal)
            || name.StartsWith("nunit", StringComparison.Ordinal) || name.StartsWith("netstandard", StringComparison.Ordinal);
    }
}
