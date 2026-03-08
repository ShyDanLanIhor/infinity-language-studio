using Microsoft.AspNetCore.Mvc;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;

[ApiController]
public abstract class OutresControllerBase :
    ControllerBase
{
    protected IOutresActionResultProvider Outres { get; }

    public OutresControllerBase(IOutresActionResultProvider outres)
    {
        Outres = outres;
    }
}
