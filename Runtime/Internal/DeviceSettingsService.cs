using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GDF.DeviceSettings.Data;
using GDF.LocalDataStorage;
using UnityEngine;
using UnityEngine.Scripting;

namespace GDF.DeviceSettings.Internal
{
    /// <summary>
    /// Default <see cref="IDeviceSettings"/> over <see cref="ILocalDataStorage"/>. Values live in memory as whole numbers;
    /// reads allocate nothing. A change is written once it has settled for half a second, so dragging a slider writes
    /// once; a pending write is flushed when the application loses focus, quits, or the service is disposed. A failed
    /// write keeps the change for the session and is logged. Applies <see cref="StandardSettings.FrameRate"/> to
    /// <see cref="Application.targetFrameRate"/>.
    /// </summary>
    public sealed class DeviceSettingsService : IDeviceSettings, IDisposable
    {
        private const string LOG_PREFIX = "[GDF.DeviceSettings]";
        private const int SAVE_DELAY_MILLISECONDS = 500;

        private readonly ILocalDataStorage _storage;
        private readonly Dictionary<string, int> _values = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _foreign = new(StringComparer.Ordinal);
        private CancellationTokenSource _pendingSave;
        private bool _disposed;

        /// <inheritdoc />
        public event Action<DeviceSetting> Changed;

        /// <summary>Loads the stored settings and applies the frame rate.</summary>
        /// <param name="storage">Storage that holds <see cref="DeviceSettingsData"/>.</param>
        [Preserve]
        public DeviceSettingsService(ILocalDataStorage storage)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            Load();
            ApplyFrameRate();

            _storage.AllDeleted += OnStorageReset;
            _storage.DataDeleted += OnDataDeleted;
            Application.focusChanged += OnFocusChanged;
            Application.quitting += Flush;
        }

        /// <inheritdoc />
        public bool Get(BoolSetting setting) => Read(setting) != 0;

        /// <inheritdoc />
        public int Get(PercentSetting setting) => Read(setting);

        /// <inheritdoc />
        public TEnum Get<TEnum>(EnumSetting<TEnum> setting) where TEnum : struct, Enum => EnumSetting<TEnum>.FromInt(Read(setting));

        /// <inheritdoc />
        public void Set(BoolSetting setting, bool value) => Write(setting, value ? 1 : 0);

        /// <inheritdoc />
        public void Set(PercentSetting setting, int value) => Write(setting, value);

        /// <inheritdoc />
        public void Set<TEnum>(EnumSetting<TEnum> setting, TEnum value) where TEnum : struct, Enum =>
            Write(setting, EnumSetting<TEnum>.ToInt(value));

        /// <inheritdoc />
        public void Reset(DeviceSetting setting)
        {
            if (setting == null)
                throw new ArgumentNullException(nameof(setting));

            int before = Read(setting);
            if (!_values.Remove(setting.Id))
                return;

            ScheduleSave();
            if (before != setting.DefaultValue)
                Raise(setting);
        }

        /// <inheritdoc />
        public void ResetAll()
        {
            List<DeviceSetting> changed = ChangedSettings();
            _values.Clear();
            _foreign.Clear();
            ScheduleSave();
            foreach (DeviceSetting setting in changed)
                Raise(setting);
        }

        /// <summary>Writes a pending change and stops listening to the storage and the application.</summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            Flush();
            _disposed = true;
            _storage.AllDeleted -= OnStorageReset;
            _storage.DataDeleted -= OnDataDeleted;
            Application.focusChanged -= OnFocusChanged;
            Application.quitting -= Flush;
        }

        private int Read(DeviceSetting setting)
        {
            if (setting == null)
                throw new ArgumentNullException(nameof(setting));

            return _values.TryGetValue(setting.Id, out int value) ? value : setting.DefaultValue;
        }

        private void Write(DeviceSetting setting, int value)
        {
            if (setting == null)
                throw new ArgumentNullException(nameof(setting));

            if (!setting.IsValid(value))
            {
                Debug.LogWarning($"{LOG_PREFIX} {value} is not a value of '{setting.Id}'; ignored.");
                return;
            }

            int normalized = setting.Normalize(value);
            if (Read(setting) == normalized)
                return;

            _values[setting.Id] = normalized;
            ScheduleSave();
            Raise(setting);
        }

        private void Raise(DeviceSetting setting)
        {
            if (ReferenceEquals(setting, StandardSettings.FrameRate))
                ApplyFrameRate();

            Changed?.Invoke(setting);
        }

        private void ApplyFrameRate() => Application.targetFrameRate = (int)Get(StandardSettings.FrameRate);

        private void Load()
        {
            _values.Clear();
            _foreign.Clear();
            if (!_storage.TryLoad(out DeviceSettingsData data) || data.Values == null)
                return;

            foreach (KeyValuePair<string, string> pair in data.Values)
            {
                if (pair.Key == null)
                    continue;

                // A setting of another build, or a value this build cannot read, is kept as it is and written back.
                if (DeviceSettingRegistry.TryFind(pair.Key, out DeviceSetting setting) && setting.TryParse(pair.Value, out int value))
                    _values[pair.Key] = setting.Normalize(value);
                else
                    _foreign[pair.Key] = pair.Value;
            }
        }

        private List<DeviceSetting> ChangedSettings()
        {
            List<DeviceSetting> changed = new();
            foreach (KeyValuePair<string, int> pair in _values)
            {
                if (DeviceSettingRegistry.TryFind(pair.Key, out DeviceSetting setting) && pair.Value != setting.DefaultValue)
                    changed.Add(setting);
            }

            return changed;
        }

        private void ScheduleSave()
        {
            if (_disposed)
                return;

            CancelPendingSave();
            _pendingSave = new CancellationTokenSource();
            SaveLaterAsync(_pendingSave.Token).Forget();
        }

        private async UniTaskVoid SaveLaterAsync(CancellationToken token)
        {
            bool cancelled = await UniTask.Delay(SAVE_DELAY_MILLISECONDS, DelayType.Realtime, PlayerLoopTiming.Update, token)
                .SuppressCancellationThrow();
            if (!cancelled)
                Flush();
        }

        /// <summary>Writes a pending change now.</summary>
        internal void Flush()
        {
            if (_disposed || _pendingSave == null)
                return;

            CancelPendingSave();
            DeviceSettingsData data = new();
            foreach (KeyValuePair<string, string> pair in _foreign)
                data.Values[pair.Key] = pair.Value;

            foreach (KeyValuePair<string, int> pair in _values)
            {
                if (DeviceSettingRegistry.TryFind(pair.Key, out DeviceSetting setting))
                    data.Values[pair.Key] = setting.ToText(pair.Value);
            }

            try
            {
                _storage.Save(data);
            }
            catch (Exception exception)
            {
                Debug.LogError($"{LOG_PREFIX} Could not save the settings: {exception.Message}");
            }
        }

        private void CancelPendingSave()
        {
            if (_pendingSave == null)
                return;

            _pendingSave.Cancel();
            _pendingSave.Dispose();
            _pendingSave = null;
        }

        private void OnFocusChanged(bool focused)
        {
            if (!focused)
                Flush();
        }

        private void OnStorageReset()
        {
            CancelPendingSave();
            List<DeviceSetting> changed = ChangedSettings();
            _values.Clear();
            _foreign.Clear();
            foreach (DeviceSetting setting in changed)
                Raise(setting);
        }

        private void OnDataDeleted(Type type)
        {
            if (type == typeof(DeviceSettingsData))
                OnStorageReset();
        }
    }
}
