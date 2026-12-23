using FluentAssertions;
using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Shared.IServices;
using InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.IServices;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.WebApi.Base.AspNetCore.Entities.Access;
using Shyryi.WebApi.Base.AspNetCore.Entities.Options;
using Shyryi.WebApi.Base.AspNetCore.Utils;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests;

public class WebApiServiceEndpointOptionsTests
{
    public interface IPersonWithHelperService :
        IEntityReadService<PersonDto, Guid>
    {
        // A default implementation is a helper on top of the endpoints, not an endpoint itself.
        public Task<IRunResult<PersonDto[]>> RetrieveEveryone(CancellationToken cancellationToken = default)
            => RetrieveAll(new(), cancellationToken);
    }

    [Fact]
    public void MethodRule_OfAnInheritedMethod_ReplacesTheServiceRule()
    {
        var endpoints = Map<IPersonService>(service =>
        {
            service.Access = WebApiAccess.Anonymous;
            service.Method(people => people.RetrieveAll, WebApiAccess.Roles("Administrator"));
        });

        var retrieveAll = endpoints.Single(endpoint => endpoint.RoutePattern.RawText!.EndsWith("person/retrieve-all", StringComparison.Ordinal));
        retrieveAll.Metadata.GetMetadata<IAllowAnonymous>().Should().BeNull();
        retrieveAll.Metadata.GetOrderedMetadata<IAuthorizeData>().Should().ContainSingle().Which.Roles.Should().Be("Administrator");

        endpoints.Except([retrieveAll])
                 .Should().OnlyContain(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() != null);
    }

    [Fact]
    public void SecondRuleForTheSameMethod_Throws()
    {
        var options = new WebApiServiceEndpointOptions<ILessonService>();
        options.Method(lessons => lessons.GetByUserId, WebApiAccess.Authenticated);

        var act = () => options.Method(lessons => lessons.GetByUserId, WebApiAccess.Anonymous);

        act.Should().Throw<InvalidOperationException>().WithMessage("*already has an access rule*");
    }

    [Fact]
    public void RuleWithoutAMethodGroup_Throws()
    {
        var options = new WebApiServiceEndpointOptions<ILessonService>();

        var act = () => options.Method(lessons => (Delegate)null!, WebApiAccess.Authenticated);

        act.Should().Throw<ArgumentException>().WithMessage("*method group*");
    }

    [Fact]
    public void RuleForAMethodWithoutEndpoint_FailsAtStartup()
    {
        var act = () => Map<IPersonWithHelperService>(service => service.Method(people => people.RetrieveEveryone, WebApiAccess.Anonymous));

        act.Should().Throw<InvalidOperationException>().WithMessage("*without an endpoint*RetrieveEveryone*");
    }

    private static IReadOnlyList<RouteEndpoint> Map<TService>(Action<WebApiServiceEndpointOptions<TService>> configure)
        where TService : IWebApiService
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Services.AddIlsHandlers();
        builder.Services.AddOutresActionResultProvider();
        builder.Services.AddAuthorization();

        var app = builder.Build();
        app.MapWebApiService(configure);

        return ((IEndpointRouteBuilder)app).DataSources
                                           .SelectMany(dataSource => dataSource.Endpoints)
                                           .OfType<RouteEndpoint>()
                                           .ToList();
    }
}
