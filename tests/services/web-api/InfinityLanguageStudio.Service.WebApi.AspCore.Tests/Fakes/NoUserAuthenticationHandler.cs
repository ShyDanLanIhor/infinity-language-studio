using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;

// Never signs anybody in, so protected endpoints answer with the 401 challenge.
public sealed class NoUserAuthenticationHandler :
    AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "NoUser";

    public NoUserAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) :
        base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        => Task.FromResult(AuthenticateResult.NoResult());
}
