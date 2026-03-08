namespace Shyryi.Infra.Base.EFCore.Interfaces;

public interface IDbSetConfigurer
{
    public int SeedOrder { get; }

    public void SeedData();

    public void BuildModel();

    public void Configure()
    {
        BuildModel();
        SeedData();
    }
}
