namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class CustomCalendarLessonDto : CalendarLessonDto
{
    public DateTime PlannedStartDateTime { get; set; }
    public DateTime PlannedEndDateTime { get; set; }
}