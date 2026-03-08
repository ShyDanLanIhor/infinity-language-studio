using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;
using Shyryi.WebApi.Base.AspNetCore.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Utils;

public static class ActionResultProviderUtil
{
    public static IServiceCollection AddOutresActionResultProvider(this IServiceCollection services)
        => services.AddSingleton<IOutresActionResultProvider, DefaultOutresActionResultProvider>();

    public static IServiceCollection AddOutresActionResultProvider<TProvider>(this IServiceCollection services)
        where TProvider : class, IOutresActionResultProvider
        => services.AddSingleton<IOutresActionResultProvider, TProvider>();
}
