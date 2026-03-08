using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class WeeklyCalendarLessonDto : CalendarLessonDto
{
    public TimeSpan PlannedStartTime { get; set; }
    public TimeSpan PlannedEndTime { get; set; }
    public EnumedIdInfo<int, DayOfWeek> WeekDay { get; set; } = null!;
}