using Shyryi.Infra.Base.EFCore.Data;

namespace Shyryi.Infra.Base.EFCore.Tests.Fakes.Data;

public class TestDbDataContext :
    EFCoreDbDataContext<TestDbContext>
{
    public TestDbDataContext(TestDbContext dbContext) :
        base(dbContext)
    {
    }
}
