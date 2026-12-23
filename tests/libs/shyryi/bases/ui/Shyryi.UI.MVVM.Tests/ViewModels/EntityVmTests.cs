using FluentAssertions;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Commands;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Queries;
using Shyryi.UI.MVVM.Base.States;
using Shyryi.UI.MVVM.Cqrs;
using Shyryi.UI.MVVM.Tests.Fakes;

namespace Shyryi.UI.MVVM.Tests.ViewModels;

public class EntityVmTests
{
    private readonly Dictionary<Guid, TestItemDto> _store = new();

    private FakeSender CreateSender() => new FakeSender()
        .On<EntityQuery<TestItemDto, Guid>.RetrieveById, IRunResult<TestItemDto?>>(query =>
            _store.TryGetValue(query.Id, out var dto)
                ? new SuccessOutres<TestItemDto?>(dto)
                : new NotFoundOutres<TestItemDto?>("Not found"))
        .On<EntityCommand<TestItemDto, Guid>.Create, IRunOutcome>(command =>
        {
            _store[command.Data.Id] = command.Data;
            return SuccessOutres.Empty();
        })
        .On<EntityCommand<TestItemDto, Guid>.Patch, IRunOutcome>(command =>
        {
            if (!_store.TryGetValue(command.Id, out var stored)) return NotFoundOutres.WithMessage("Not found");

            command.Data.ApplyTo(stored);
            return SuccessOutres.Empty();
        })
        .On<EntityCommand<TestItemDto, Guid>.DeleteById, IRunOutcome>(command =>
        {
            _store.Remove(command.Id);
            return SuccessOutres.Empty();
        })
        .On<EntityQuery<TestItemDto, Guid>.RetrieveAll, IRunResult<TestItemDto[]>>(_ => new SuccessOutres<TestItemDto[]>(_store.Values.ToArray()))
        .On<EntityQuery<TestItemDto, Guid>.RetrieveInfoAll<NamedIdInfo<Guid>>, IRunResult<NamedIdInfo<Guid>[]>>(_ =>
            new SuccessOutres<NamedIdInfo<Guid>[]>(_store.Values.Select(dto => new NamedIdInfo<Guid> { Id = dto.Id, Name = dto.Name ?? string.Empty }).ToArray()));

    [Fact]
    public async Task LoadAsync_SendsRetrieveById()
    {
        var item = new TestItemDto { Id = Guid.NewGuid(), Name = "Stored" };
        _store[item.Id] = item;
        var sender = CreateSender();
        var vm = new EntityVm<TestItemDto, Guid>(sender);

        var result = await vm.LoadAsync(item.Id);

        result.IsSuccessed().Should().BeTrue();
        vm.Dto.Should().BeSameAs(item);
        sender.Sent.Should().ContainSingle().Which.Should().Be(new EntityQuery<TestItemDto, Guid>.RetrieveById(item.Id));
    }

    [Fact]
    public async Task LoadAsync_KeepsTheNotFoundKind()
    {
        var vm = new EntityVm<TestItemDto, Guid>(CreateSender());

        var result = await vm.LoadAsync(Guid.NewGuid());

        result.Should().BeOfType<NotFoundOutres<TestItemDto>>();
        vm.VmState.Should().BeOfType<VmIdleState>();
    }

    [Fact]
    public async Task BeginCreate_ThenSave_CreatesWithAClientIdAndReloads()
    {
        var sender = CreateSender();
        var vm = new EditableEntityVm<TestItemDto, Guid, TestItemDraft>(sender);

        vm.BeginCreate().IsSuccessed().Should().BeTrue();
        vm.Draft!.Name = "New item";
        var result = await vm.SaveAsync();

        result.IsSuccessed().Should().BeTrue();
        vm.EntityId.Should().NotBe(Guid.Empty);
        _store.Should().ContainKey(vm.EntityId).WhoseValue.Name.Should().Be("New item");
        sender.Sent.Select(request => request.GetType()).Should().Equal(
            typeof(EntityCommand<TestItemDto, Guid>.Create),
            typeof(EntityQuery<TestItemDto, Guid>.RetrieveById));
        vm.VmState.Should().BeOfType<VmLoadedState<TestItemDto>>();
    }

    [Fact]
    public async Task EditExisting_ThenSave_PatchesOnlyTheChangedProperties()
    {
        var item = new TestItemDto { Id = Guid.NewGuid(), Name = "Stored", Count = 3 };
        _store[item.Id] = item;
        var sender = CreateSender();
        var vm = new EditableEntityVm<TestItemDto, Guid, TestItemDraft>(sender);
        await vm.LoadAsync(item.Id);

        vm.BeginEdit().IsSuccessed().Should().BeTrue();
        vm.Draft!.Name = "Renamed";
        var result = await vm.SaveAsync();

        result.IsSuccessed().Should().BeTrue();
        var patch = sender.Sent.OfType<EntityCommand<TestItemDto, Guid>.Patch>().Should().ContainSingle().Subject;
        patch.Id.Should().Be(item.Id);
        patch.Data.GetPatchingPropertyNames().Should().Equal(nameof(TestItemDto.Name));
        _store[item.Id].Name.Should().Be("Renamed");
        _store[item.Id].Count.Should().Be(3);
        vm.VmState.Should().BeOfType<VmLoadedState<TestItemDto>>();
    }

    [Fact]
    public async Task DeleteAsync_SendsDeleteById()
    {
        var item = new TestItemDto { Id = Guid.NewGuid(), Name = "Stored" };
        _store[item.Id] = item;
        var vm = new EditableEntityVm<TestItemDto, Guid, TestItemDraft>(CreateSender());
        await vm.LoadAsync(item.Id);

        var result = await vm.DeleteAsync();

        result.IsSuccessed().Should().BeTrue();
        _store.Should().BeEmpty();
        vm.VmState.Should().BeOfType<VmIdleState>();
    }

    [Fact]
    public async Task ListAndInfoListVms_LoadEverything()
    {
        var item = new TestItemDto { Id = Guid.NewGuid(), Name = "Stored" };
        _store[item.Id] = item;
        var sender = CreateSender();
        var listVm = new EntityListVm<TestItemDto, Guid>(sender);
        var infoListVm = new EntityInfoListVm<TestItemDto, Guid, NamedIdInfo<Guid>>(sender);

        await listVm.LoadAsync();
        await infoListVm.LoadAsync();

        listVm.Items.Should().ContainSingle().Which.Should().BeSameAs(item);
        infoListVm.Items.Should().ContainSingle().Which.Name.Should().Be("Stored");
    }
}
