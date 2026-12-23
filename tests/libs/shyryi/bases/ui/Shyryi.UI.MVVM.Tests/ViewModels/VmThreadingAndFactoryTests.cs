using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.UI.MVVM.Base;
using Shyryi.UI.MVVM.Base.Threading;
using Shyryi.UI.MVVM.Infra;
using Shyryi.UI.MVVM.Tests.Fakes;

namespace Shyryi.UI.MVVM.Tests.ViewModels;

public class VmThreadingAndFactoryTests
{
    public sealed class TestViewerVm :
        ReadOnlyDtoVmBase<TestItemDto>
    {
        protected override Task<IRunResult<TestItemDto>> LoadInternalAsync(CancellationToken cancellationToken)
            => Task.FromResult<IRunResult<TestItemDto>>(new SuccessOutres<TestItemDto>(new TestItemDto()));
    }

    [Fact]
    public void WithoutUiThreadAccess_NotificationsArePostedToTheDispatcher()
    {
        var dispatcher = new FakeUiDispatcher { HasAccess = false };
        var vm = new TestViewerVm { UiDispatcher = dispatcher };
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        vm.SetDto(new TestItemDto());

        changed.Should().BeEmpty("nothing may be raised off the UI thread");
        dispatcher.PostedCount.Should().BePositive();

        dispatcher.RunPosted();

        changed.Should().Contain([nameof(vm.VmState), nameof(vm.Dto)]);
    }

    [Fact]
    public void OnTheUiThread_NotificationsAreRaisedInline()
    {
        var dispatcher = new FakeUiDispatcher { HasAccess = true };
        var vm = new TestViewerVm { UiDispatcher = dispatcher };
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        vm.SetDto(new TestItemDto());

        changed.Should().Contain(nameof(vm.VmState));
        dispatcher.PostedCount.Should().Be(0);
    }

    [Fact]
    public void VmFactory_InjectsTheRegisteredDispatcher()
    {
        var dispatcher = new FakeUiDispatcher();
        using var services = new ServiceCollection().AddSingleton<IUiDispatcher>(dispatcher).BuildServiceProvider();

        var vm = VmFactory.Create<TestViewerVm>(services);

        vm.UiDispatcher.Should().BeSameAs(dispatcher);
    }

    [Fact]
    public void VmFactory_LeavesOptionalServicesNull_WhenNotRegistered()
    {
        using var services = new ServiceCollection().BuildServiceProvider();

        var vm = VmFactory.Create<TestViewerVm>(services);

        vm.UiDispatcher.Should().BeNull();
    }
}
