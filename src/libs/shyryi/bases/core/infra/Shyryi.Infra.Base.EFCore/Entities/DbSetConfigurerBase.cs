using Microsoft.EntityFrameworkCore;
using Shyryi.Infra.Base.EFCore.Interfaces;

namespace Shyryi.Infra.Base.EFCore.Entities;

public class DbSetConfigurerBase(ModelBuilder builder) :
    IDbSetConfigurer
{
    public virtual int SeedOrder { get; } = int.MaxValue;

    protected virtual void BuildModelInternal(ModelBuilder builder)
    {

    }

    protected virtual void SeedDataInternal(ModelBuilder builder)
    {

    }

    public void BuildModel()
    {
        BuildModelInternal(builder);
    }

    public void SeedData()
    {
        SeedDataInternal(builder);
    }
}
