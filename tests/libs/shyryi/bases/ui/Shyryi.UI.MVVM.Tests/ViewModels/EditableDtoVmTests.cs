using FluentAssertions;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.UI.MVVM.Base;
using Shyryi.UI.MVVM.Base.States;
using Shyryi.UI.MVVM.Tests.Fakes;

namespace Shyryi.UI.MVVM.Tests.ViewModels;

public class EditableDtoVmTests
{
    private sealed class TestEditorVm :
        EditableDtoVmBase<TestItemDto, TestItemDraft>
    {
        public Func<TestItemDto, IRunResult<TestItemDto>> Save { get; set; } = dto => new SuccessOutres<TestItemDto>(dto);

        public List<TestItemDto> Saved { get; } = new();

        protected override Task<IRunResult<TestItemDto>> LoadInternalAsync(CancellationToken cancellationToken)
            => Task.FromResult<IRunResult<TestItemDto>>(new SuccessOutres<TestItemDto>(new TestItemDto { Name = "Loaded" }));

        protected override Task<IRunResult<TestItemDto>> SaveInternalAsync(TestItemDto draft, CancellationToken cancellationToken)
        {
            Saved.Add(draft);
            return Task.FromResult(Save(draft));
        }

        protected override Task<IRunOutcome> DeleteInternalAsync(TestItemDto dto, CancellationToken cancellationToken)
            => Task.FromResult<IRunOutcome>(SuccessOutres.Empty());
    }

    private static TestEditorVm CreateEditing(out TestItemDto original)
    {
        original = new TestItemDto { Id = Guid.NewGuid(), Name = "Original", Tags = ["a"] };

        var vm = new TestEditorVm();
        vm.SetDto(original).IsSuccessed().Should().BeTrue();
        vm.BeginEdit().IsSuccessed().Should().BeTrue();

        return vm;
    }

    [Fact]
    public void BeginEdit_CreatesADraftOfTheLoadedDto()
    {
        var vm = CreateEditing(out var original);

        vm.VmState.Should().BeOfType<VmEditingState<TestItemDto>>();
        vm.Draft.Should().NotBeNull();
        vm.Draft!.Name.Should().Be("Original");
        vm.Original.Should().BeSameAs(original);
        vm.Dto.Should().BeSameAs(original, "Dto keeps the last loaded value while editing");
        vm.IsDirty.Should().BeFalse();
    }

    [Fact]
    public void EditingTheDraft_RaisesIsDirtyAndEnablesSave()
    {
        var vm = CreateEditing(out _);
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);
        var saveCanExecuteChanged = 0;
        vm.SaveCommand.CanExecuteChanged += (_, _) => saveCanExecuteChanged++;
        vm.SaveCommand.CanExecute(null).Should().BeFalse("nothing changed yet");

        vm.Draft!.Name = "Edited";

        vm.IsDirty.Should().BeTrue();
        changed.Should().Contain(nameof(vm.IsDirty));
        saveCanExecuteChanged.Should().BePositive();
        vm.SaveCommand.CanExecute(null).Should().BeTrue();
    }

    [Fact]
    public async Task SaveAsync_SavesTheDraftValues_AndReturnsToLoaded()
    {
        var vm = CreateEditing(out var original);
        vm.Draft!.Name = "Edited";

        var result = await vm.SaveAsync();

        result.IsSuccessed().Should().BeTrue();
        vm.Saved.Should().ContainSingle().Which.Name.Should().Be("Edited");
        vm.Saved[0].Should().NotBeSameAs(original);
        vm.VmState.Should().BeOfType<VmLoadedState<TestItemDto>>();
        vm.Dto!.Name.Should().Be("Edited");
        vm.Draft.Should().BeNull();
        original.Name.Should().Be("Original");
    }

    [Fact]
    public async Task FailedSave_KeepsEditingWithTheSameDraft()
    {
        var vm = CreateEditing(out _);
        vm.Save = _ => new FailureOutres<TestItemDto>("Server rejected it");
        var draft = vm.Draft!;
        draft.Name = "Edited";

        var result = await vm.SaveAsync();

        result.IsFailed().Should().BeTrue();
        vm.VmState.Should().BeOfType<VmEditingState<TestItemDto>>();
        vm.Draft.Should().BeSameAs(draft);
        vm.IsDirty.Should().BeTrue();
    }

    [Fact]
    public void CancelEdit_DropsTheDraftChanges()
    {
        var vm = CreateEditing(out var original);
        vm.Draft!.Name = "Edited";

        vm.CancelEdit().IsSuccessed().Should().BeTrue();

        vm.VmState.Should().BeOfType<VmLoadedState<TestItemDto>>();
        vm.Dto.Should().BeSameAs(original);
        vm.IsDirty.Should().BeFalse();
    }

    [Fact]
    public void CommandsFollowTheState()
    {
        var vm = new TestEditorVm();
        vm.SetDto(new TestItemDto { Name = "Original" });

        vm.BeginEditCommand.CanExecute(null).Should().BeTrue();
        vm.CancelEditCommand.CanExecute(null).Should().BeFalse();
        vm.DeleteCommand.CanExecute(null).Should().BeTrue();

        vm.BeginEditCommand.Execute(null);

        vm.BeginEditCommand.CanExecute(null).Should().BeFalse();
        vm.CancelEditCommand.CanExecute(null).Should().BeTrue();
    }

    [Fact]
    public async Task LoadCommand_LoadsTheDto()
    {
        var vm = new TestEditorVm();

        await vm.LoadCommand.ExecuteAsync();

        vm.VmState.Should().BeOfType<VmLoadedState<TestItemDto>>();
        vm.Dto!.Name.Should().Be("Loaded");
        vm.LoadCommand.CanExecute(null).Should().BeTrue();
    }
}
