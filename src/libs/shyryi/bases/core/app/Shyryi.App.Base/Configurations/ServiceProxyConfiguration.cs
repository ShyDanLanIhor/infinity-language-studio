using Shyryi.Extras.TextFormatting.Impl;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Shyryi.WebApi.Base.AspNetCore.Configurations;

public static class ServiceProxyConfiguration
{
    public const string ServiceProxyHttpClientKey = "ServiceProxyHttpClient";

    public static JsonSerializerOptions JsonSerializerOptions => new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        ReferenceHandler = null,
        MaxDepth = 128,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
    };

    public const string ControllerTemplate = "[controller]/[action]";
    public static TextFormat ControllerNameFormat => TextFormat.Existing.LowerCaseKebabCase;
    public static TextFormat ActionNameFormat => TextFormat.Existing.LowerCaseKebabCase;
}
