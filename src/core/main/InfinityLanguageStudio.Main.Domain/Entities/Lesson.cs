using Shyryi.Domain.Base.Attributes;
using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class Lesson :
    DbIdEntityBase<Guid>,
    INamableIdentifiable<Guid>,
    IDescribable
{
    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual DateTime PlannedStartDateTime { get; set; }

    public virtual DateTime PlannedEndDateTime { get; set; }

    [DbFK.M2M(InversePropertyName  = "Lessons")]
    public virtual ICollection<Person> Teachers { get; set; } = [];

    [DbFK.M2M(InversePropertyName  = "Lessons")]
    public virtual ICollection<Person> Students { get; set; } = [];

    [DbFK.M2M(InversePropertyName  = "Lessons")]
    public virtual ICollection<LearningGroup> LearningGroups { get; set; } = [];

    public virtual Person Owner { get; set; } = null!;

    public virtual Guid OwnerId { get; set; }

    public virtual LessonTemplate? Template { get; set; }

    public virtual Guid? TemplateId { get; set; }

    public virtual IEnumerable<Person> GetDistinctStudents()
        => LearningGroups.SelectMany(group => group.Students)
                         .Concat(Students)
                         .Distinct();

    public virtual IEnumerable<Person> GetDistinctTeachers()
        => LearningGroups.SelectMany(group => group.Teachers)
                         .Concat(Teachers)
                         .Distinct();
}
