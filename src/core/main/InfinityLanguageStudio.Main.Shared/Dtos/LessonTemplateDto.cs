using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;
using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class LessonTemplateDto :
    IdDtoBase<Guid>,
    INamedIdentifiable<Guid>,
    IDescribable
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public PersonNamingIdInfo<Guid> Owner { get; set; } = null!;
    public Guid OwnerId { get; set; }

    public List<PersonNamingIdInfo<Guid>> DefaultTeachers { get; set; } = new();
    public List<PersonNamingIdInfo<Guid>> DefaultStudents { get; set; } = new();
    public List<LearningGroupDto> DefaultLearningGroups { get; set; } = new();
}