using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IServices;
using Shyryi.Shared.Base.IData;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;

[Route("[controller]/[action]")]
[ApiController]
public abstract class DbControllerBase<TContext> :
    OutresControllerBase,
    IDbServiceBase<TContext>
    where TContext : IDbDataContext
{
    protected TContext DbDataContext { get; }

    TContext IDbServiceBase<TContext>.DbDataContext => DbDataContext;

    protected DbControllerBase(IOutresActionResultProvider outres, TContext dbDataContext) :
        base(outres)
    {
        DbDataContext = dbDataContext;
    }
}
