using Shyryi.Essentials.Enums;
using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class MonthlyCalendarLessonDto : CalendarLessonDto
{
    public TimeSpan PlannedStartTime { get; set; }
    public TimeSpan PlannedEndTime { get; set; }
    public int MonthDay { get; set; }
    public EnumedIdInfo<int, MonthOfYear> YearMonth { get; set; } = null!;
}