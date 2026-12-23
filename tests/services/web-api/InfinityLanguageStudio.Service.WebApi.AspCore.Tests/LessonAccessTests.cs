using FluentAssertions;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Queries;
using InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;
using InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;
using Shyryi.Outres.Entities.OutresBases;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests;

// Students must not read the lessons of other users.
public class LessonAccessTests
{
    private static readonly Guid StudentId = Guid.NewGuid();
    private static readonly Guid OtherUserId = Guid.NewGuid();

    [Fact]
    public void Student_CanReadOwnLessons()
        => LessonQueryHandler.GetByUserId.CanReadLessonsOf(FakeCurrentUser.WithRoles(StudentId, AppRole.Student), StudentId).Should().BeTrue();

    [Fact]
    public void Student_CannotReadLessonsOfOtherUsers()
        => LessonQueryHandler.GetByUserId.CanReadLessonsOf(FakeCurrentUser.WithRoles(StudentId, AppRole.Student), OtherUserId).Should().BeFalse();

    [Fact]
    public void AnonymousCaller_CannotReadAnyLessons()
        => LessonQueryHandler.GetByUserId.CanReadLessonsOf(FakeCurrentUser.Anonymous, OtherUserId).Should().BeFalse();

    [Theory]
    [InlineData(AppRole.Teacher)]
    [InlineData(AppRole.Administrator)]
    public void TeachersAndAdministrators_CanReadLessonsOfOtherUsers(string role)
        => LessonQueryHandler.GetByUserId.CanReadLessonsOf(FakeCurrentUser.WithRoles(Guid.NewGuid(), role), OtherUserId).Should().BeTrue();

    [Fact]
    public async Task Handler_RejectsOtherUsersIds_BeforeTouchingTheDatabase()
    {
        // Every dependency except the current user is null: the check has to come first.
        var handler = new LessonQueryHandler.GetByUserId(null!, null!, null!, null!, FakeCurrentUser.WithRoles(StudentId, AppRole.Student));

        var result = await handler.Handle(new LessonQuery.GetByUserId(OtherUserId), CancellationToken.None);

        result.Should().BeAssignableTo<UnauthorizedOutres>();
    }
}
