using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Enums;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;

namespace InfinityLanguageStudio.Main.Shared.IServices;

public interface IYearMonthService :
    IEntityCrudService<YearMonthDto, int>,
    IProvidedNameEnumedIdInfoService<YearMonthDto, int, MonthOfYear>
{
}
