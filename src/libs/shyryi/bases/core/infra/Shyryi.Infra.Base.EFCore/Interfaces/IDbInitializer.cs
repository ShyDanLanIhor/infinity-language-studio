namespace Shyryi.Infra.Base.EFCore.Interfaces;

public interface IDbInitializer
{
    public IDbSetConfigurer[] DbSetConfigurers { get; }

    public void Initialize();
}
