using BlazorBootstrap;
using Shyryi.Maui.Blazor.Base.Entities.Options;
using Shyryi.Maui.Blazor.Base.Enums;

namespace Shyryi.Maui.Blazor.Base.Services;

public class CustomToastService
{
    internal event Action<ToastMessageOptions>? OnAddToastMessageInternal;

    public event Action? OnAddToastMessage;

    public void AddToastMessage(ToastMessageOptions options)
    {
        OnAddToastMessageInternal?.Invoke(options);

        OnAddToastMessage?.Invoke();
    }
}

