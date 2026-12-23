using FluentAssertions;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.UI.MVVM.Base.Attributes;

namespace InfinityLanguageStudio.Client.Core.Tests.Drafts;

[DtoDraft(typeof(LessonDto))]
public partial class LessonDraft
{
}

[DtoDraft(typeof(AppUserDto))]
public partial class AppUserDraft
{
}

[DtoDraft(typeof(WeekDayDto))]
public partial class WeekDayDraft
{
}

// The generator against the real DTOs: non-virtual members, nested infos, List<T>, ICollection<T>, int ids.
public class IlsDraftTests
{
    [Fact]
    public void LessonDraft_TracksScalarsAndCollections_AndKeepsTheOriginal()
    {
        var teacher = new PersonNamingIdInfo<Guid> { Id = Guid.NewGuid() };
        var original = new LessonDto
        {
            Id = Guid.NewGuid(),
            Name = "Grammar",
            PlannedStartDateTime = new DateTime(2026, 10, 5, 9, 0, 0),
            Owner = teacher,
            OwnerId = teacher.Id,
            Teachers = [teacher],
        };

        var draft = LessonDraft.Create(original);
        draft.Name = "Grammar II";
        draft.Students.Add(new PersonNamingIdInfo<Guid> { Id = Guid.NewGuid() });

        draft.DirtyProperties.Should().BeEquivalentTo(nameof(LessonDto.Name), nameof(LessonDto.Students));

        var dto = draft.ToDto();
        dto.Id.Should().Be(original.Id);
        dto.Name.Should().Be("Grammar II");
        dto.Owner.Should().BeSameAs(teacher);
        dto.Teachers.Should().Equal(teacher).And.NotBeSameAs(original.Teachers);
        dto.Students.Should().ContainSingle();

        original.Name.Should().Be("Grammar");
        original.Students.Should().BeEmpty();
    }

    [Fact]
    public void AppUserDraft_ExposesRolesAsAnObservableCollection()
    {
        var draft = AppUserDraft.Create(new AppUserDto { UserName = "teacher", Roles = ["Teacher"] });

        draft.Roles.Add("Administrator");

        draft.IsPropertyDirty(nameof(AppUserDto.Roles)).Should().BeTrue();
        draft.ToDto().Roles.Should().Equal("Teacher", "Administrator");
    }

    [Fact]
    public void WeekDayDraft_CopiesTheIntId()
    {
        var draft = WeekDayDraft.Create(new WeekDayDto { Id = 3 });

        draft.Id.Should().Be(3);
        draft.ToDto().Id.Should().Be(3);
    }
}
