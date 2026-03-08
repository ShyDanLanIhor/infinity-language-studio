using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.Interval.Impl;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class MonthlyCalendarLesson :
    CalendarLesson
{
    public virtual TimeSpan PlannedStartTime { get; set; }

    public virtual TimeSpan PlannedEndTime { get; set; }

    public virtual int MonthDay { get; set; }

    public virtual YearMonth YearMonth { get; set; } = null!;

    public override IEnumerable<Lesson> PlanLessons(DateTimeInterval interval)
    {
        var startMonthDay = interval.Start.Day;
        var endMonthDay = interval.End.Day;

        var monthEnd = interval.Start.GetMonthEnd();

        var intervalStartDay = startMonthDay;
        var intervalEndDay = monthEnd.CountDaysInMonth();

        while (monthEnd < interval.End)
        {
            if (intervalStartDay <= MonthDay && intervalEndDay > MonthDay)
            {
                var lesson = Template.Create();

                lesson.PlannedStartDateTime = new DateTime(monthEnd.Year, monthEnd.Month, MonthDay, PlannedStartTime.Hours, PlannedStartTime.Minutes, PlannedStartTime.Seconds);
                lesson.PlannedEndDateTime = new DateTime(monthEnd.Year, monthEnd.Month, MonthDay, PlannedEndTime.Hours, PlannedEndTime.Minutes, PlannedEndTime.Seconds);

                yield return lesson;
            }

            monthEnd = monthEnd.AddMonths(1);
            intervalStartDay = 1;
            intervalEndDay = monthEnd.CountDaysInMonth();
        }

        intervalEndDay = endMonthDay;

        if (intervalStartDay <= MonthDay && intervalEndDay > MonthDay)
        {
            var lesson = Template.Create();

            lesson.PlannedStartDateTime = new DateTime(monthEnd.Year, monthEnd.Month, MonthDay, PlannedStartTime.Hours, PlannedStartTime.Minutes, PlannedStartTime.Seconds);
            lesson.PlannedEndDateTime = new DateTime(monthEnd.Year, monthEnd.Month, MonthDay, PlannedEndTime.Hours, PlannedEndTime.Minutes, PlannedEndTime.Seconds);

            yield return lesson;
        }
    }
}
