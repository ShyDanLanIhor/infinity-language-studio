using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.Enums;

namespace InfinityLanguageStudio.Main.App.IServices;

public interface IYearMonthService :
    IProvidedNameEnumedIdEntityService<IIlsDbDataContext>.Crud<YearMonthDto, int, MonthOfYear>
{
}