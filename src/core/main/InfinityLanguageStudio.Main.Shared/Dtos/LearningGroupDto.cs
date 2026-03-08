using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;
using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class LearningGroupDto :
    IdDtoBase<Guid>,
    INamedIdentifiable<Guid>,
    IDescribable
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public List<PersonNamingIdInfo<Guid>> Teachers { get; set; } = new();

    public List<PersonNamingIdInfo<Guid>> Students { get; set; } = new();
}