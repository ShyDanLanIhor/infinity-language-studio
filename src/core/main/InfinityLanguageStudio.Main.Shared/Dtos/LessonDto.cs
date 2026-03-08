using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;
using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class LessonDto :
    IdDtoBase<Guid>,
    INamableIdentifiable<Guid>,
    IDescribable
{
    public string? Name { get; set; }
    public string? Description { get; set; }

    public DateTime PlannedStartDateTime { get; set; }
    public DateTime PlannedEndDateTime { get; set; }

    public NamedIdInfo<Guid>? Template { get; set; }
    public Guid? TemplateId { get; set; }

    public PersonNamingIdInfo<Guid> Owner { get; set; } = null!;
    public Guid OwnerId { get; set; }

    public List<PersonNamingIdInfo<Guid>> Teachers { get; set; } = new();
    public List<PersonNamingIdInfo<Guid>> Students { get; set; } = new();
    public List<LearningGroupDto> LearningGroups { get; set; } = new();
}