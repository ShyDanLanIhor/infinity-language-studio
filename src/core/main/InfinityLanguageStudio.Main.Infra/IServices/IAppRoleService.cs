using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Infra.Dtos;
using Shyryi.App.Base.IServices;

namespace InfinityLanguageStudio.Main.Infra.IServices;

public interface IAppRoleService :
    IIdEntityService<IIlsDbDataContext>.Crud<AppRoleDto, Guid>
{
}
