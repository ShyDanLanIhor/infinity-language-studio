using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Shyryi.App.Base.Configurations;

namespace Shyryi.WebApi.Base.AspNetCore.Filters;

public class ReturnTypeHeaderFilter :
    IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executedContext = await next();

        object? value = null;

        switch (executedContext.Result)
        {
            case ObjectResult objectResult:
                value = objectResult.Value;
                break;

            case JsonResult jsonResult:
                value = jsonResult.Value;
                break;

            default:
                var type = executedContext.Result?.GetType();
                if (type != null && type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ActionResult<>))
                {
                    var valueProperty = type.GetProperty("Value");
                    if (valueProperty != null)
                    {
                        value = valueProperty.GetValue(executedContext.Result);
                    }
                }
                break;
        }

        if (value != null)
        {
            context.HttpContext.Response.Headers[ActionFilterConfiguration.ReturnTypeHeaderKey] = value.GetType().AssemblyQualifiedName;
        }
    }
}
