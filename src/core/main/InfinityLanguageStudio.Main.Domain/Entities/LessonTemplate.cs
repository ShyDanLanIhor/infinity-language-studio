using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class LessonTemplate :
    DbIdEntityBase<Guid>,
    INamedIdentifiable<Guid>,
    IDescribable
{
    public virtual string Name { get; set; } = null!;

    public virtual string? Description { get; set; }

    public virtual Person Owner { get; set; } = null!;

    public virtual Guid OwnerId { get; set; }

    public virtual ICollection<Person> DefaultTeachers { get; set; } = [];

    public virtual ICollection<Person> DefaultStudents { get; set; } = [];

    public virtual ICollection<LearningGroup> DefaultLearningGroups { get; set; } = [];

    public virtual IEnumerable<Person> GetDistinctDefaultStudents()
        => DefaultLearningGroups.SelectMany(group => group.Students)
                                .Concat(DefaultStudents)
                                .Distinct();

    public virtual IEnumerable<Person> GetDistinctDefaultTeachers()
        => DefaultLearningGroups.SelectMany(group => group.Teachers)
                                .Concat(DefaultTeachers)
                                .Distinct();

    public virtual Lesson Create()
    {
        var lesson = new Lesson
        {
            Template = this,
            Teachers = DefaultTeachers,
            Students = DefaultStudents,
            LearningGroups = DefaultLearningGroups,
        };

        return lesson;
    }
}
