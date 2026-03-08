using Microsoft.EntityFrameworkCore;
using Shyryi.Infra.Base.EFCore.Tests.Fakes.Entities;

namespace Shyryi.Infra.Base.EFCore.Tests.Fakes.Data;

public class TestDbContext : DbContext
{
    public DbSet<TestUser> Users { get; set; }

    public TestDbContext(DbContextOptions<TestDbContext> options) :
        base(options)
    {

    }
}
