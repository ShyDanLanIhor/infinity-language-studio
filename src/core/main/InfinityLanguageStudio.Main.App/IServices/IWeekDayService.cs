using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.App.Base.IServices;

namespace InfinityLanguageStudio.Main.App.IServices;

public interface IWeekDayService :
    IProvidedNameEnumedIdEntityService<IIlsDbDataContext>.Crud<WeekDayDto, int, DayOfWeek>
{
}