using InfinityLanguageStudio.Main.App.IData;
using Shyryi.Infra.Base.EFCore.Data;

namespace InfinityLanguageStudio.Main.Infra.Data;

public class IlsDbDataContext :
    EFCoreDbDataContext<IlsDbContext>,
    IIlsDbDataContext
{
    public IlsDbDataContext(IlsDbContext dbContext) :
        base(dbContext)
    {
    }
}
