using InfinityLanguageStudio.Host.Shared;
using Microsoft.AspNetCore.Mvc;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ApiController]
[Route("key-provider")]
public class KeyProviderController :
    OutresControllerBase
{
    public KeyProviderController(IOutresActionResultProvider outres) :
        base(outres)
    {
    }

    [HttpGet("get-google-maps-api-key")]
    public ActionResult<IRunResult<string>> GetGoogleMapsApiKey()
    {
        var apiKey = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Google.JSMaps.ApiKey.EnvVarName);

        if (apiKey is null)
        {
            return NotFound("Could not find google api key");
        }

        var result = SuccessOutres.WithValue(apiKey);
        return Outres.FromOutres(result);
    }
}
