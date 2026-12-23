using Shyryi.Shared.Base.Entities.Dtos;
using Shyryi.UI.MVVM.Base.Attributes;

namespace Shyryi.UI.MVVM.Tests.Fakes;

public class TestItemDto :
    IdDtoBase<Guid>
{
    public string? Name { get; set; }

    public int Count { get; set; }

    public Guid? ParentId { get; set; }

    public List<string> Tags { get; set; } = new();

    public int[] Scores { get; set; } = [];

    public List<string>? OptionalLinks { get; set; }

    public string DisplayName => $"{Name} ({Count})";
}

[DtoDraft(typeof(TestItemDto))]
public partial class TestItemDraft
{
    // Drafts are partial, so screen-specific members can live next to the generated ones.
    public bool HasName => !string.IsNullOrWhiteSpace(Name);
}
