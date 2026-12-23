using FluentAssertions;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;
using Shyryi.Essentials.Enums;
using System.Net;
using System.Text.Json;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests;

// From the database to the JSON. Every part had passed alone, and together the answer was empty and the process ended.
public sealed class ReadFromDatabaseTests :
    IClassFixture<ReadFromDatabaseTests.ServerWithRecords>
{
    private const string RetrieveAll = "/retrieve-all";

    private readonly IlsServer _server;

    public ReadFromDatabaseTests(ServerWithRecords fixture)
    {
        _server = fixture.Server;
    }

    public static TheoryData<string> Services => new(File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "api-endpoints.txt"))
                                                         .Select(line => line.Split(' '))
                                                         .Where(parts => parts.Length > 1 && parts[1].EndsWith(RetrieveAll, StringComparison.Ordinal))
                                                         .Select(parts => parts[1][..^RetrieveAll.Length]));

    [Theory]
    [MemberData(nameof(Services))]
    public async Task RetrieveAll_RecordInTheDatabase_ComesWithItsId(string service)
    {
        var token = await _server.SignInAsync(IlsServer.AdministratorName, IlsServer.AdministratorPassword);

        var response = await _server.GetAsync($"{service}{RetrieveAll}", token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var ids = json.RootElement.GetProperty("value").EnumerateArray().Select(record => record.GetProperty("id").ToString()).ToArray();

        ids.Should().NotBeEmpty().And.NotContain([Guid.Empty.ToString(), "0"]);
    }

    [Fact]
    public async Task RetrieveById_Lesson_ComesWithItsPeopleGroupAndTemplate()
    {
        var teacher = new Person { Id = Guid.NewGuid(), FirstName = "Ada", LastName = "Byron" };
        var student = new Person { Id = Guid.NewGuid(), FirstName = "Alan", LastName = "Turing" };
        var lesson = new Lesson
        {
            Id = Guid.NewGuid(),
            Name = "Past simple",
            Owner = teacher,
            Teachers = [teacher],
            LearningGroups = [new LearningGroup { Id = Guid.NewGuid(), Name = "B1", Students = [student] }],
            Template = new LessonTemplate { Id = Guid.NewGuid(), Name = "Grammar", Owner = teacher },
        };
        await _server.AddToDatabaseAsync(lesson);
        var token = await _server.SignInAsync(IlsServer.AdministratorName, IlsServer.AdministratorPassword);

        var response = await _server.RetrieveByIdAsync("lesson", lesson.Id, token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var value = json.RootElement.GetProperty("value");
        var group = value.GetProperty("learningGroups").EnumerateArray().Single();

        value.GetProperty("name").GetString().Should().Be("Past simple");
        value.GetProperty("owner").GetProperty("lastName").GetString().Should().Be("Byron");
        value.GetProperty("teachers").EnumerateArray().Single().GetProperty("lastName").GetString().Should().Be("Byron");
        value.GetProperty("template").GetProperty("name").GetString().Should().Be("Grammar");
        group.GetProperty("name").GetString().Should().Be("B1");
        group.GetProperty("students").EnumerateArray().Single().GetProperty("lastName").GetString().Should().Be("Turing");
    }

    // One record of each kind, added once for all cases. The administrator, the roles and a publication are there from the start.
    public sealed class ServerWithRecords :
        IAsyncLifetime
    {
        public IlsServer Server { get; } = new();

        public async Task InitializeAsync()
        {
            await Server.InitializeAsync();
            await Server.AddToDatabaseAsync(NewRecords());
        }

        public Task DisposeAsync() => Server.DisposeAsync();
    }

    private static object[] NewRecords()
    {
        var owner = new Person { Id = Guid.NewGuid(), FirstName = "Ada", LastName = "Byron" };
        var template = new LessonTemplate { Id = Guid.NewGuid(), Name = "Grammar", Owner = owner };
        var weekDay = new WeekDay { Id = (int)DayOfWeek.Monday };
        var yearMonth = new YearMonth { Id = (int)MonthOfYear.March };

        return [
            new Lesson { Id = Guid.NewGuid(), Name = "Past simple", Owner = owner, Template = template },
            new LearningGroup { Id = Guid.NewGuid(), Name = "B1", Students = [owner] },
            new LessonSchedule
            {
                Id = Guid.NewGuid(),
                Name = "Spring",
                CalendarLessons = [
                    new CustomCalendarLesson { Id = Guid.NewGuid(), Template = template },
                    new DailyCalendarLesson { Id = Guid.NewGuid(), Template = template },
                    new WeeklyCalendarLesson { Id = Guid.NewGuid(), Template = template, WeekDay = weekDay },
                    new MonthlyCalendarLesson { Id = Guid.NewGuid(), Template = template, YearMonth = yearMonth, MonthDay = 5 },
                ],
            },
        ];
    }
}
