using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Infra.Dtos;
using Shyryi.App.Base.IServices;

namespace InfinityLanguageStudio.Main.Infra.IServices;

public interface IAppUserService :
    IProvidedNameIdEntityService<IIlsDbDataContext>.Crud<AppUserDto, Guid>
{
}
