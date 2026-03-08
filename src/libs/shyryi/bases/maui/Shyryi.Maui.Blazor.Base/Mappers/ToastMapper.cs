using BlazorBootstrap;
using Shyryi.Maui.Blazor.Base.Enums;

namespace Shyryi.Maui.Blazor.Base.Mappers;

public static class ToastMapper
{
    public static ToastsPlacement ToToastsPlacement(this ToastMessagePlacement placement)
    {
        return placement switch
        {
            ToastMessagePlacement.Default => ToastsPlacement.TopRight,
            ToastMessagePlacement.TopLeft => ToastsPlacement.TopLeft,
            ToastMessagePlacement.TopCenter => ToastsPlacement.TopCenter,
            ToastMessagePlacement.TopRight => ToastsPlacement.TopRight,
            ToastMessagePlacement.MiddleLeft => ToastsPlacement.MiddleLeft,
            ToastMessagePlacement.MiddleCenter => ToastsPlacement.MiddleCenter,
            ToastMessagePlacement.MiddleRight => ToastsPlacement.MiddleRight,
            ToastMessagePlacement.BottomLeft => ToastsPlacement.BottomLeft,
            ToastMessagePlacement.BottomCenter => ToastsPlacement.BottomCenter,
            ToastMessagePlacement.BottomRight => ToastsPlacement.BottomRight,
            _ => default,
        };
    }

    public static ToastMessagePlacement ToToastMessagePlacement(this ToastsPlacement placement)
    {
        return placement switch
        {
            ToastsPlacement.TopLeft => ToastMessagePlacement.TopLeft,
            ToastsPlacement.TopCenter => ToastMessagePlacement.TopCenter,
            ToastsPlacement.TopRight => ToastMessagePlacement.TopRight,
            ToastsPlacement.MiddleLeft => ToastMessagePlacement.MiddleLeft,
            ToastsPlacement.MiddleCenter => ToastMessagePlacement.MiddleCenter,
            ToastsPlacement.MiddleRight => ToastMessagePlacement.MiddleRight,
            ToastsPlacement.BottomLeft => ToastMessagePlacement.BottomLeft,
            ToastsPlacement.BottomCenter => ToastMessagePlacement.BottomCenter,
            ToastsPlacement.BottomRight => ToastMessagePlacement.BottomRight,
            _ => default,
        };
    }

    public static ToastType ToToastType(this ToastMessageType type)
    {
        var appContext = Application.Current;

        if (appContext is not null)
        {
            if (appContext.PlatformAppTheme is AppTheme.Light && type is ToastMessageType.Default)
            {
                return ToastType.Light;
            }
            else if (appContext.PlatformAppTheme is AppTheme.Dark && type is ToastMessageType.Default)
            {
                return ToastType.Dark;
            }
        }

        return type switch
        {
            ToastMessageType.Default => ToastType.Light,
            ToastMessageType.Primary => ToastType.Primary,
            ToastMessageType.Secondary => ToastType.Secondary,
            ToastMessageType.Success => ToastType.Success,
            ToastMessageType.Danger => ToastType.Danger,
            ToastMessageType.Warning => ToastType.Warning,
            ToastMessageType.Info => ToastType.Info,
            ToastMessageType.Light => ToastType.Light,
            ToastMessageType.Dark => ToastType.Dark,
            _ => default,
        };
    }

    public static ToastMessageType ToToastMessageType(this ToastType type)
    {
        var appContext = Application.Current;

        if (appContext is not null)
        {
            if (appContext.PlatformAppTheme is AppTheme.Light && type is ToastType.Light)
            {
                return ToastMessageType.Default;
            }
            else if (appContext.PlatformAppTheme is AppTheme.Dark && type is ToastType.Dark)
            {
                return ToastMessageType.Default;
            }
        }

        return type switch
        {
            ToastType.Light => ToastMessageType.Default,
            ToastType.Primary => ToastMessageType.Primary,
            ToastType.Secondary => ToastMessageType.Secondary,
            ToastType.Success => ToastMessageType.Success,
            ToastType.Danger => ToastMessageType.Danger,
            ToastType.Warning => ToastMessageType.Warning,
            ToastType.Info => ToastMessageType.Info,
            ToastType.Dark => ToastMessageType.Dark,
            _ => default,
        };
    }
}
