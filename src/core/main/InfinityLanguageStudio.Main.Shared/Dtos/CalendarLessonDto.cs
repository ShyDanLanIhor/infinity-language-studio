using InfinityLanguageStudio.Main.Shared.Enums;
using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;
using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class CalendarLessonDto :
    IdDtoBase<Guid>,
    INamableIdentifiable<Guid>,
    IDescribable
{
    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual NamedIdInfo<Guid> Template { get; set; } = null!;

    public virtual CalendarLessonType Type { get; set; }
}
