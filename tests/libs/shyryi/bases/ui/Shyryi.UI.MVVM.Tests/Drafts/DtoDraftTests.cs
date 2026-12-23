using FluentAssertions;
using Shyryi.UI.MVVM.Tests.Fakes;
using System.ComponentModel;

namespace Shyryi.UI.MVVM.Tests.Drafts;

public class DtoDraftTests
{
    private static TestItemDto CreateOriginal() => new()
    {
        Id = Guid.NewGuid(),
        Name = "Original",
        Count = 3,
        ParentId = Guid.NewGuid(),
        Tags = ["a", "b"],
        Scores = [1, 2],
        OptionalLinks = null,
    };

    [Fact]
    public void Create_CopiesEveryProperty_IncludingInheritedId()
    {
        var original = CreateOriginal();

        var draft = TestItemDraft.Create(original);

        draft.Id.Should().Be(original.Id);
        draft.Name.Should().Be("Original");
        draft.Count.Should().Be(3);
        draft.ParentId.Should().Be(original.ParentId);
        draft.Tags.Should().Equal("a", "b");
        draft.Scores.Should().Equal(1, 2);
        draft.OptionalLinks.Should().BeEmpty();
        draft.IsDirty.Should().BeFalse();
        draft.HasName.Should().BeTrue();
    }

    [Fact]
    public void ChangingAProperty_MarksItDirty_AndRestoringTheValueCleansIt()
    {
        var draft = TestItemDraft.Create(CreateOriginal());
        var changed = new List<string?>();
        draft.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        draft.Name = "Edited";

        draft.IsDirty.Should().BeTrue();
        draft.IsPropertyDirty(nameof(TestItemDto.Name)).Should().BeTrue();
        draft.DirtyProperties.Should().Equal(nameof(TestItemDto.Name));
        changed.Should().Contain([nameof(TestItemDto.Name), nameof(TestItemDraft.IsDirty)]);

        changed.Clear();
        draft.Name = "Original";

        draft.IsDirty.Should().BeFalse();
        changed.Should().Contain(nameof(TestItemDraft.IsDirty));
    }

    [Fact]
    public void SettingTheSameValue_RaisesNothing()
    {
        var draft = TestItemDraft.Create(CreateOriginal());
        var raised = false;
        draft.PropertyChanged += (_, _) => raised = true;

        draft.Count = 3;

        raised.Should().BeFalse();
        draft.IsDirty.Should().BeFalse();
    }

    [Fact]
    public void CollectionChanges_AreTracked()
    {
        var draft = TestItemDraft.Create(CreateOriginal());

        draft.Tags.Add("c");
        draft.IsPropertyDirty(nameof(TestItemDto.Tags)).Should().BeTrue();

        draft.Tags.Remove("c");
        draft.IsDirty.Should().BeFalse();
    }

    [Fact]
    public void ToDto_ReturnsANewDtoWithNewCollections_AndLeavesTheOriginalUntouched()
    {
        var original = CreateOriginal();
        var draft = TestItemDraft.Create(original);

        draft.Name = "Edited";
        draft.Tags.Add("c");
        draft.Scores.Add(3);

        var dto = draft.ToDto();

        dto.Should().NotBeSameAs(original);
        dto.Id.Should().Be(original.Id);
        dto.Name.Should().Be("Edited");
        dto.Tags.Should().Equal("a", "b", "c").And.NotBeSameAs(original.Tags);
        dto.Scores.Should().Equal(1, 2, 3);
        dto.OptionalLinks.Should().BeNull("an untouched null collection stays null");

        original.Name.Should().Be("Original");
        original.Tags.Should().Equal("a", "b");
        original.Scores.Should().Equal(1, 2);
    }

    [Fact]
    public void AcceptChanges_MakesTheCurrentValuesTheOriginal()
    {
        var draft = TestItemDraft.Create(CreateOriginal());
        draft.Name = "Edited";
        draft.Tags.Add("c");

        draft.AcceptChanges();

        draft.IsDirty.Should().BeFalse();
        draft.Original.Name.Should().Be("Edited");
        draft.Original.Tags.Should().Equal("a", "b", "c");

        draft.Name = "Original";
        draft.IsDirty.Should().BeTrue("the accepted value is the new baseline");
    }

    [Fact]
    public void RejectChanges_RestoresTheOriginalValues()
    {
        var draft = TestItemDraft.Create(CreateOriginal());
        draft.Name = "Edited";
        draft.Count = 10;
        draft.Tags.Clear();

        draft.RejectChanges();

        draft.IsDirty.Should().BeFalse();
        draft.Name.Should().Be("Original");
        draft.Count.Should().Be(3);
        draft.Tags.Should().Equal("a", "b");
    }

    [Fact]
    public void Draft_IsObservableForBindings()
    {
        var draft = TestItemDraft.Create(CreateOriginal());

        draft.Should().BeAssignableTo<INotifyPropertyChanged>();
    }
}
