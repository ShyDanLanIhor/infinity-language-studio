using Microsoft.EntityFrameworkCore;
using Shyryi.Infra.Base.EFCore.Interfaces;
using System.Reflection;

namespace Shyryi.Infra.Base.EFCore.Entities;

public class DbInitializerBase :
    IDbInitializer
{
    private readonly Lazy<IDbSetConfigurer[]> _dbSetConfigurers;

    public IDbSetConfigurer[] DbSetConfigurers => _dbSetConfigurers.Value;

    public DbInitializerBase(ModelBuilder modelBuilder)
    {
        _dbSetConfigurers = new Lazy<IDbSetConfigurer[]>(InitializeDbSetConfigurers);
    }

    private IDbSetConfigurer[] InitializeDbSetConfigurers()
    {
        var type = this.GetType();
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                             .Where(prop => typeof(IDbSetConfigurer).IsAssignableFrom(prop.PropertyType));

        return properties.Select(prop => prop.GetValue(this) as IDbSetConfigurer)
                         .Where(configurer => configurer is not null)
                         .OrderBy(configurer => configurer!.SeedOrder)
                         .ToArray()!;
    }

    public virtual void OnInitialize()
    {

    }

    public virtual void Initialize()
    {
        OnInitialize();

        foreach (var config in DbSetConfigurers)
        {
            config.Configure();
        }
    }
}
