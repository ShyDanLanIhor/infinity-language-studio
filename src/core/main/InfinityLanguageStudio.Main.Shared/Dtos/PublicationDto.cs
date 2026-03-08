using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class PublicationDto :
    IdDtoBase<Guid>,
    INamableIdentifiable<Guid>,
    IDescribed
{
    public string? Name { get; set; }

    public string Description { get; set; } = null!;

    public virtual DateTime PublishedDateTime { get; set; }
}
