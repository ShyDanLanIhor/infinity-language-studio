using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

public interface IActionResultProvider
{
    public OkObjectResult Ok([ActionResultObjectValue] object? value = null);

    public NotFoundObjectResult NotFound([ActionResultObjectValue] object? value = null);

    public BadRequestObjectResult BadRequest([ActionResultObjectValue] object? value = null);

    public UnprocessableEntityObjectResult UnprocessableEntity([ActionResultObjectValue] object? value = null);

    public UnauthorizedObjectResult Unauthorized([ActionResultObjectValue] object? value = null);

    public ConflictObjectResult Conflict([ActionResultObjectValue] object? value = null);

    public ObjectResult FromOutres(IRunOutcome outcome);
}
