using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Dtos;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;
using Shyryi.WebApi.Client.Attributes;

namespace Shyryi.WebApi.Client.Tests.Fakes;

public class TestItemDto :
    IdDtoBase<Guid>
{
    public string? Name { get; set; }
}

public class TestDayDto :
    EnumedIdDtoBase<int, DayOfWeek>
{
}

public sealed record GetTestItemsByOwner(Guid OwnerId) :
    IQuery<IRunResult<TestItemDto[]>>;

// Mapped by hand, to a server that expects an IdRequest body.
public sealed record GetLegacyTestItems(Guid OwnerId) :
    IQuery<IRunResult<TestItemDto[]>>;

public sealed record UnmappedQuery :
    IQuery<IRunResult<int>>;

public interface ITestItemService :
    IEntityCrudService<TestItemDto, Guid>,
    INamedIdInfoService<TestItemDto, Guid>
{
    public Task<IRunResult<TestItemDto[]>> GetByOwner(GetTestItemsByOwner request, CancellationToken cancellationToken = default);
}

public interface ITestDayService :
    IEntityReadService<TestDayDto, int>,
    IProvidedNameEnumedIdInfoService<TestDayDto, int, DayOfWeek>
{
}

[WebApiClients(typeof(ITestItemService), typeof(ITestDayService))]
public static partial class TestWebApiClients
{
}
