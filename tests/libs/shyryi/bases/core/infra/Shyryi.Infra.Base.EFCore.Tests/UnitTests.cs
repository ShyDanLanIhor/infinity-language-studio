using Microsoft.EntityFrameworkCore;
using Shyryi.Infra.Base.EFCore.Tests.Fakes.Data;
using Shyryi.Infra.Base.EFCore.Tests.Fakes.Entities;
using Shyryi.Infra.Base.Utils;

namespace Shyryi.Infra.Base.EFCore.Tests;

public class UnitTests
{
    private readonly TestDbDataContext _dbDataContext;
    private readonly TestDbContext _dbContext;

    public UnitTests()
    {
        var builder = new DbContextOptionsBuilder<TestDbContext>();

        builder.UseInMemoryDatabase(databaseName: "TestDatabase");

        var options = builder.Options;

        _dbContext = new TestDbContext(options);

        _dbContext.Users.AddRange(new List<TestUser>
        {
            new() { Name = "Bohdan Shyryi" },
            new() { Name = "Misha Pshyck" },
            new() { Name = "Zakhar Buziak" },
        });

        _dbContext.SaveChanges();

        _dbDataContext = new TestDbDataContext(_dbContext);
    }

    [Fact]
    public async Task Testing()
    {
        var user = await _dbDataContext.DbEntity<TestUser>()
                                       .ToDbEntityQueryable()
                                       .FirstOrDefaultAsync();
    }
}
