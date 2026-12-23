using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shyryi.UI.MVVM.Avalonia.Notifications;
using Shyryi.UI.MVVM.Avalonia.Threading;
using Shyryi.UI.MVVM.Base.Notifications;
using Shyryi.UI.MVVM.Base.Threading;

namespace Shyryi.UI.MVVM.Avalonia.Utils;

public static class AvaloniaMvvmUtil
{
    // Registers the Avalonia implementations of the MVVM ports; VmFactory then injects them into view models.
    public static IServiceCollection AddAvaloniaMvvm(this IServiceCollection services)
    {
        services.TryAddSingleton<IUiDispatcher, AvaloniaUiDispatcher>();

        services.TryAddSingleton<AvaloniaNotificationService>();
        services.TryAddSingleton<INotificationService>(serviceProvider => serviceProvider.GetRequiredService<AvaloniaNotificationService>());

        return services;
    }
}
