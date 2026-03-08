using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Shyryi.WebApi.Base.AspNetCore.EFCore.HostedServices;

public class DbWarmupHostedService<TContext> :
    IHostedService
    where TContext : DbContext
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DbWarmupHostedService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();

        await WarmupDbAsync(db, scope, cancellationToken);
    }

    public virtual async Task WarmupDbAsync(TContext dbContext, IServiceScope scope, CancellationToken cancellationToken)
    {
        await dbContext.Database.ExecuteSqlRawAsync("SELECT 1", cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
