namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class DailyCalendarLessonDto : CalendarLessonDto
{
    public TimeSpan PlannedStartTime { get; set; }
    public TimeSpan PlannedEndTime { get; set; }
}