using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.OutcomeResult.Utils;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Providers;

public class DefaultOutresActionResultProvider :
    IOutresActionResultProvider
{
    public virtual OkObjectResult Ok([ActionResultObjectValue] object? value = null)
    {
        return new OkObjectResult(GetObjectResultValue(OutcomeState.Success, value));
    }

    public virtual NotFoundObjectResult NotFound([ActionResultObjectValue] object? value = null)
    {
        return new NotFoundObjectResult(GetObjectResultValue(OutcomeState.Failure, value));
    }

    public virtual BadRequestObjectResult BadRequest([ActionResultObjectValue] object? value = null)
    {
        return new BadRequestObjectResult(GetObjectResultValue(OutcomeState.Failure, value));
    }

    public virtual UnprocessableEntityObjectResult UnprocessableEntity([ActionResultObjectValue] object? value = null)
    {
        return new UnprocessableEntityObjectResult(GetObjectResultValue(OutcomeState.Failure, value));
    }

    public virtual UnauthorizedObjectResult Unauthorized([ActionResultObjectValue] object? value = null)
    {
        return new UnauthorizedObjectResult(GetObjectResultValue(OutcomeState.Failure, value));
    }

    public virtual ConflictObjectResult Conflict([ActionResultObjectValue] object? value = null)
    {
        return new ConflictObjectResult(GetObjectResultValue(OutcomeState.Failure, value));
    }

    public virtual ObjectResult FromOutres(IRunOutcome outcome)
    {
        var objResValue = GetObjectResultValue(outcome.State, outcome);

        switch (objResValue)
        {
            case SuccessOutres:
                return new OkObjectResult(objResValue);
            case FailureOutres:
                return new BadRequestObjectResult(objResValue);
            case NotFoundOutres:
                return new NotFoundObjectResult(objResValue);
            case InvalidOutres:
                return new UnprocessableEntityObjectResult(objResValue);
            case ErrorOutres:
                return new ObjectResult(objResValue) { StatusCode = 500 };
            case UnauthorizedOutres:
                return new UnauthorizedObjectResult(objResValue);
            default:
                return outcome.IsSuccessed()
                     ? new OkObjectResult(objResValue)
                     : new BadRequestObjectResult(objResValue);
        }
    }

    private IRunOutcome GetObjectResultValue(OutcomeState state, object? value = null)
    {
        var objValue = value switch
        {
            string message => new RunOutcome
            {
                State = state,
                Message = message,
            },
            IRunOutcome outcome => outcome,
            null => new RunOutcome
            {
                State = state,
            },
            _ => new RunResult<object>
            {
                State = state,
                Value = value,
            },
        };

        return objValue;
    }
}
