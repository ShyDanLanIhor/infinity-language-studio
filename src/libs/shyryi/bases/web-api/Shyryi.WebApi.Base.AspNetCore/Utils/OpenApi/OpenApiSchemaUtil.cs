using Microsoft.OpenApi.Models;

namespace Shyryi.WebApi.Base.AspNetCore.Utils.OpenApi;

public static class OpenApiSchemaUtil
{
    public static OpenApiSchema Dummy(this OpenApiSchema schema) => schema;
}
