using Shyryi.Extras.Interval.Impl;
using Shyryi.Extras.Interval.Utils;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class CustomCalendarLesson :
    CalendarLesson
{
    public virtual DateTime PlannedStartDateTime { get; set; }

    public virtual DateTime PlannedEndDateTime { get; set; }

    public override IEnumerable<Lesson> PlanLessons(DateTimeInterval interval)
    {
        if (interval.ExcludesAll(PlannedStartDateTime, PlannedEndDateTime))
        {
            yield break;
        }

        var lesson = Template.Create();

        lesson.PlannedStartDateTime = PlannedStartDateTime;
        lesson.PlannedEndDateTime = PlannedEndDateTime;

        yield return lesson;
    }
}
