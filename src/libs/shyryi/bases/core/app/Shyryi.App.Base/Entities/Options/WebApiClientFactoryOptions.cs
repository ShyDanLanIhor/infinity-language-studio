using Shyryi.Extras.TextFormatting.Impl;
using Shyryi.WebApi.Base.AspNetCore.Configurations;

namespace Shyryi.App.Base.Entities.Options;

public class WebApiClientFactoryOptions
{
    public string? BaseUrl { get; set; }
    public string ControllerTemplate { get; set; } = ServiceProxyConfiguration.ControllerTemplate;
    public TextFormat ControllerNameFormat { get; set; } = ServiceProxyConfiguration.ControllerNameFormat;
    public TextFormat ActionNameFormat { get; set; } = ServiceProxyConfiguration.ActionNameFormat;
}
