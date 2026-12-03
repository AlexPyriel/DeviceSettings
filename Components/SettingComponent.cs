using UnityEngine;
using VContainer;

namespace GDF.DeviceSettings.Components
{
    /// <summary>
    /// Base of the components that follow one setting: finds the setting by its ID, receives <see cref="IDeviceSettings"/>
    /// through VContainer, and refreshes on enable and on every change of that setting.
    /// </summary>
    /// <typeparam name="TSetting">Kind of setting the component follows.</typeparam>
    public abstract class SettingComponent<TSetting> : MonoBehaviour
        where TSetting : DeviceSetting
    {
        private bool _subscribed;

        /// <summary>The settings; <see langword="null"/> until <see cref="Construct"/>.</summary>
        protected IDeviceSettings Settings { get; private set; }

        /// <summary>The followed setting; <see langword="null"/> when its ID is unknown.</summary>
        protected TSetting Setting { get; private set; }

        /// <summary>ID of the followed setting, as serialized.</summary>
        protected abstract string SettingId { get; }

        /// <summary>Receives the settings; VContainer calls it, other containers call it by hand.</summary>
        /// <param name="settings">The settings.</param>
        [Inject]
        public void Construct(IDeviceSettings settings)
        {
            Unsubscribe();
            Settings = settings;
            if (isActiveAndEnabled)
                Subscribe();
        }

        /// <summary>Shows the current value.</summary>
        protected abstract void Refresh();

        /// <summary>Called when the component starts following the setting, before the first <see cref="Refresh"/>.</summary>
        protected virtual void OnBound()
        {
        }

        /// <summary>Called when the component stops following the setting.</summary>
        protected virtual void OnUnbound()
        {
        }

        /// <summary>Subscribes and shows the value.</summary>
        protected virtual void OnEnable() => Subscribe();

        /// <summary>Stops following.</summary>
        protected virtual void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (Settings == null || _subscribed)
                return;

            if (Setting == null)
            {
                if (!DeviceSettingRegistry.TryFind(SettingId, out DeviceSetting found) || !(found is TSetting typed))
                {
                    Debug.LogError($"[GDF.DeviceSettings] {name}: no {typeof(TSetting).Name} '{SettingId}'.", this);
                    return;
                }

                Setting = typed;
            }

            Settings.Changed += OnChanged;
            _subscribed = true;
            OnBound();
            Refresh();
        }

        private void Unsubscribe()
        {
            if (!_subscribed)
                return;

            Settings.Changed -= OnChanged;
            _subscribed = false;
            OnUnbound();
        }

        private void OnChanged(DeviceSetting setting)
        {
            if (ReferenceEquals(setting, Setting))
                Refresh();
        }
    }
}
