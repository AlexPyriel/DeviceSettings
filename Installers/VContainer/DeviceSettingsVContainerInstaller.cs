using GDF.DeviceSettings.Internal;
using VContainer;
using VContainer.Unity;

namespace GDF.DeviceSettings.Installers.VContainer
{
    /// <summary>
    /// Registers <see cref="IDeviceSettings"/> and <see cref="IVibration"/> in a VContainer scope, usually the root one;
    /// <c>ILocalDataStorage</c> must be registered in the same or a parent scope.
    /// </summary>
    public sealed class DeviceSettingsVContainerInstaller : IInstaller
    {
        /// <inheritdoc />
        public void Install(IContainerBuilder builder)
        {
            builder
                .Register<DeviceSettingsService>(Lifetime.Singleton)
                .As<IDeviceSettings>();

            builder
                .Register<DeviceVibration>(Lifetime.Singleton)
                .As<IVibration>();
        }
    }
}
