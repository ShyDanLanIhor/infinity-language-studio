using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Extras.Interval.Impl;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class LessonSchedule :
    DbIdEntityBase<Guid>,
    INamedIdentifiable<Guid>,
    IDescribable
{
    public virtual string Name { get; set; } = null!;

    public virtual string? Description { get; set; }

    public virtual ICollection<CalendarLesson> CalendarLessons { get; set; } = [];

    public virtual IEnumerable<Lesson> PlanLessons(DateTimeInterval interval)
        => CalendarLessons.SelectMany(calendar => calendar.PlanLessons(interval));
}
