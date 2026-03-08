using Shyryi.Extras.Interval.Impl;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class DailyCalendarLesson :
    CalendarLesson
{
    public virtual TimeSpan PlannedStartTime { get; set; }

    public virtual TimeSpan PlannedEndTime { get; set; }

    public override IEnumerable<Lesson> PlanLessons(DateTimeInterval interval)
    {
        var currentDateTime = interval.Start;

        while (currentDateTime < interval.End)
        {
            var plannedStartDateTime = new DateTime(currentDateTime.Year, currentDateTime.Month, currentDateTime.Day, PlannedStartTime.Hours, PlannedStartTime.Minutes, PlannedStartTime.Seconds);
            var plannedEndDateTime = new DateTime(currentDateTime.Year, currentDateTime.Month, currentDateTime.Day, PlannedEndTime.Hours, PlannedEndTime.Minutes, PlannedEndTime.Seconds);

            if (currentDateTime <= plannedStartDateTime && plannedEndDateTime < interval.End)
            {
                var lesson = Template.Create();

                lesson.PlannedStartDateTime = plannedStartDateTime;
                lesson.PlannedEndDateTime = plannedEndDateTime;

                yield return lesson;
            }

            currentDateTime = currentDateTime.Date.AddDays(1);
        }
    }
}
