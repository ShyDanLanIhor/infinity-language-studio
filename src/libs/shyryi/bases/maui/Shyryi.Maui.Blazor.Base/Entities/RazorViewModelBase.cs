namespace Shyryi.Maui.Blazor.Base.Entities;

public abstract partial class RazorViewModelBase
{
    public RazorViewModelBase()
    {

    }

    public virtual void Initialize()
    {

    }

    public virtual Task InitializeAsync()
    {
        return Task.CompletedTask;
    }
}
