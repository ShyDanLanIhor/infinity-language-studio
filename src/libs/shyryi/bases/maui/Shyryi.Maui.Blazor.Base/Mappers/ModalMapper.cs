using BlazorBootstrap;
using Shyryi.Maui.Blazor.Base.Enums;

namespace Shyryi.Maui.Blazor.Base.Mappers;

/// <summary>
/// Provides extension methods for mapping modal-related types.
/// </summary>
public static class ModalMapper
{
    /// <summary>
    /// Maps an <see cref="IconColor"/> to a <see cref="ModalCloseIcon"/>.
    /// </summary>
    /// <param name="icon">The icon color to map.</param>
    /// <param name="isVisible">Indicates if the icon should be visible.</param>
    /// <returns>The corresponding <see cref="ModalCloseIcon"/>.</returns>
    public static ModalCloseIcon ToModalCloseIcon(this IconColor icon, bool? isVisible = null)
    {
        if (isVisible is not null or true) return ModalCloseIcon.None;

        return icon switch
        {
            IconColor.None => ModalCloseIcon.Default,
            IconColor.Primary => ModalCloseIcon.Primary,
            IconColor.Secondary => ModalCloseIcon.Secondary,
            IconColor.Success => ModalCloseIcon.Success,
            IconColor.Danger => ModalCloseIcon.Danger,
            IconColor.Warning => ModalCloseIcon.Warning,
            IconColor.Info => ModalCloseIcon.Info,
            IconColor.Light => ModalCloseIcon.Light,
            IconColor.Dark => ModalCloseIcon.Dark,
            IconColor.Body => ModalCloseIcon.Body,
            IconColor.Muted => ModalCloseIcon.Muted,
            IconColor.White => ModalCloseIcon.White,
            _ => default,
        };
    }

    /// <summary>
    /// Maps a <see cref="ModalCloseIcon"/> to its visibility and corresponding <see cref="IconColor"/>.
    /// </summary>
    /// <param name="icon">The modal close icon to map.</param>
    /// <returns>A tuple containing visibility status and the corresponding <see cref="IconColor"/>.</returns>
    public static (bool IsVisible, IconColor IconColor) ToIconColor(this ModalCloseIcon icon)
    {
        if (icon is ModalCloseIcon.None) return (false, default);

        return icon switch
        {
            ModalCloseIcon.Default => (true, IconColor.None),
            ModalCloseIcon.Primary => (true, IconColor.Primary),
            ModalCloseIcon.Secondary => (true, IconColor.Secondary),
            ModalCloseIcon.Success => (true, IconColor.Success),
            ModalCloseIcon.Danger => (true, IconColor.Danger),
            ModalCloseIcon.Warning => (true, IconColor.Warning),
            ModalCloseIcon.Info => (true, IconColor.Info),
            ModalCloseIcon.Light => (true, IconColor.Light),
            ModalCloseIcon.Dark => (true, IconColor.Dark),
            ModalCloseIcon.Body => (true, IconColor.Body),
            ModalCloseIcon.Muted => (true, IconColor.Muted),
            ModalCloseIcon.White => (true, IconColor.White),
            _ => (default, default),
        };
    }

    /// <summary>
    /// Maps a <see cref="ModalType"/> to its corresponding <see cref="ModalHeader"/>.
    /// </summary>
    /// <param name="modal">The modal type to map.</param>
    /// <returns>The corresponding <see cref="ModalHeader"/>.</returns>
    public static ModalHeader ToModalHeader(this ModalType modal)
    {
        var appContext = Application.Current;

        if (appContext is not null)
        {
            if (appContext.PlatformAppTheme is AppTheme.Light && modal is ModalType.Light)
            {
                return ModalHeader.Default;
            }
            else if (appContext.PlatformAppTheme is AppTheme.Dark && modal is ModalType.Dark)
            {
                return ModalHeader.Default;
            }
        }

        return modal switch
        {
            ModalType.None => ModalHeader.None,
            ModalType.Light => ModalHeader.Default,
            ModalType.Primary => ModalHeader.Primary,
            ModalType.Secondary => ModalHeader.Secondary,
            ModalType.Success => ModalHeader.Success,
            ModalType.Danger => ModalHeader.Danger,
            ModalType.Warning => ModalHeader.Warning,
            ModalType.Info => ModalHeader.Info,
            ModalType.Dark => ModalHeader.Dark,
            _ => default,
        };
    }

    /// <summary>
    /// Maps a <see cref="ModalHeader"/> to its corresponding <see cref="ModalType"/>.
    /// </summary>
    /// <param name="header">The modal header to map.</param>
    /// <returns>The corresponding <see cref="ModalType"/>.</returns>
    public static ModalType ToModalType(this ModalHeader header)
    {
        var appContext = Application.Current;

        if (appContext is not null)
        {
            if (appContext.PlatformAppTheme is AppTheme.Light && header is ModalHeader.Default)
            {
                return ModalType.Light;
            }
            else if (appContext.PlatformAppTheme is AppTheme.Dark && header is ModalHeader.Default)
            {
                return ModalType.Dark;
            }
        }

        return header switch
        {
            ModalHeader.None => ModalType.None,
            ModalHeader.Default => ModalType.Light,
            ModalHeader.Primary => ModalType.Primary,
            ModalHeader.Secondary => ModalType.Secondary,
            ModalHeader.Success => ModalType.Success,
            ModalHeader.Danger => ModalType.Danger,
            ModalHeader.Warning => ModalType.Warning,
            ModalHeader.Info => ModalType.Info,
            ModalHeader.Light => ModalType.Light,
            ModalHeader.Dark => ModalType.Dark,
            _ => default,
        };
    }
}

