using Microsoft.Extensions.DependencyInjection.Extensions;
using Shyryi.App.Base.IServices;
using Shyryi.WebApi.Base.AspNetCore.Services;

namespace Shyryi.WebApi.Base.AspNetCore.Utils;

public static class CurrentUserUtil
{
    public static IServiceCollection AddHttpContextCurrentUser(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.TryAddScoped<ICurrentUser, HttpContextCurrentUser>();

        return services;
    }
}
