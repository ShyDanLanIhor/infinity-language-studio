using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.Interval.Impl;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class WeeklyCalendarLesson :
    CalendarLesson
{
    public virtual TimeSpan PlannedStartTime { get; set; }

    public virtual TimeSpan PlannedEndTime { get; set; }

    public virtual WeekDay WeekDay { get; set; } = null!;

    public override IEnumerable<Lesson> PlanLessons(DateTimeInterval interval)
    {
        var dayOfWeek = WeekDay.ToEnumValue();
        var currentDateTime = interval.Start;

        while (currentDateTime < interval.End)
        {
            if (currentDateTime.DayOfWeek == dayOfWeek)
            {
                var lesson = Template.Create();

                lesson.PlannedStartDateTime = new DateTime(currentDateTime.Year, currentDateTime.Month, currentDateTime.Day, PlannedStartTime.Hours, PlannedStartTime.Minutes, PlannedStartTime.Seconds);
                lesson.PlannedEndDateTime = new DateTime(currentDateTime.Year, currentDateTime.Month, currentDateTime.Day, PlannedEndTime.Hours, PlannedEndTime.Minutes, PlannedEndTime.Seconds);

                yield return lesson;
            }

            currentDateTime.GetNext(dayOfWeek);
        }
    }
}
