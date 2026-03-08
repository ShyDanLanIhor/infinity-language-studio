using InfinityLanguageStudio.Main.Shared.Enums;
using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Extras.Interval.Impl;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public abstract class CalendarLesson :
    DbIdEntityBase<Guid>,
    INamableIdentifiable<Guid>,
    IDescribable
{
    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual LessonTemplate Template { get; set; } = null!;

    public virtual CalendarLessonType Type { get; set; }

    public abstract IEnumerable<Lesson> PlanLessons(DateTimeInterval interval);
}
