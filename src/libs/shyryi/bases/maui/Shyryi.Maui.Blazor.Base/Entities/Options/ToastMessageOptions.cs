using BlazorBootstrap;
using Shyryi.Maui.Blazor.Base.Enums;

namespace Shyryi.Maui.Blazor.Base.Entities.Options;

public class ToastMessageOptions
{
    public ToastMessagePlacement Placement { get; set; }

    public ToastMessageType Type { get; set; }

    public string? Title { get; set; }

    public string? Message { get; set; }

    public string? HelpText { get; set; }

    public IconName IconName { get; set; }

    public bool AutoHide { get; set; }

    public string? CustomIconName { get; set; }

    public static class Factory
    {
        public static class Constants
        {
            public const string SuccessTitle = "Success";
            public const string WarningTitle = "Warning";
            public const string DangerTitle = "Danger";
            public const string FailureTitle = "Failure";
        }

        public static class Temporary
        {
            public static ToastMessageOptions Success(string message, string? helpText = null, ToastMessagePlacement placement = ToastMessagePlacement.Default)
            {
                var options = new ToastMessageOptions
                {
                    Title = Constants.SuccessTitle,
                    Message = message,
                    AutoHide = true,
                    Type = ToastMessageType.Success,
                    Placement = placement,
                    HelpText = helpText,
                };

                return options;
            }

            public static ToastMessageOptions Warning(string message, string? helpText = null, ToastMessagePlacement placement = ToastMessagePlacement.Default)
            {
                var options = new ToastMessageOptions
                {
                    Title = Constants.WarningTitle,
                    Message = message,
                    AutoHide = true,
                    Type = ToastMessageType.Warning,
                    Placement = placement,
                    HelpText = helpText,
                };

                return options;
            }

            public static ToastMessageOptions Danger(string message, string? helpText = null, ToastMessagePlacement placement = ToastMessagePlacement.Default)
            {
                var options = new ToastMessageOptions
                {
                    Title = Constants.DangerTitle,
                    Message = message,
                    AutoHide = true,
                    Type = ToastMessageType.Danger,
                    Placement = placement,
                    HelpText = helpText,
                };

                return options;
            }

            public static ToastMessageOptions Failure(string message, string? helpText = null, ToastMessagePlacement placement = ToastMessagePlacement.Default)
            {
                var options = new ToastMessageOptions
                {
                    Title = Constants.FailureTitle,
                    Message = message,
                    IconName = IconName.ExclamationTriangle,
                    AutoHide = true,
                    Type = ToastMessageType.Danger,
                    Placement = placement,
                    HelpText = helpText,
                };

                return options;
            }
        }


        public static class Persistent
        {
            public static ToastMessageOptions Success(string message, string? helpText = null, ToastMessagePlacement placement = ToastMessagePlacement.Default)
            {
                var options = new ToastMessageOptions
                {
                    Title = Constants.SuccessTitle,
                    Message = message,
                    AutoHide = false,
                    Type = ToastMessageType.Success,
                    Placement = placement,
                    HelpText = helpText,
                };

                return options;
            }

            public static ToastMessageOptions Warning(string message, string? helpText = null, ToastMessagePlacement placement = ToastMessagePlacement.Default)
            {
                var options = new ToastMessageOptions
                {
                    Title = Constants.WarningTitle,
                    Message = message,
                    AutoHide = false,
                    Type = ToastMessageType.Warning,
                    Placement = placement,
                    HelpText = helpText,
                };

                return options;
            }

            public static ToastMessageOptions Danger(string message, string? helpText = null, ToastMessagePlacement placement = ToastMessagePlacement.Default)
            {
                var options = new ToastMessageOptions
                {
                    Title = Constants.DangerTitle,
                    Message = message,
                    AutoHide = false,
                    Type = ToastMessageType.Danger,
                    Placement = placement,
                    HelpText = helpText,
                };

                return options;
            }

            public static ToastMessageOptions Failure(string message, string? helpText = null, ToastMessagePlacement placement = ToastMessagePlacement.Default)
            {
                var options = new ToastMessageOptions
                {
                    Title = Constants.FailureTitle,
                    Message = message,
                    IconName = IconName.ExclamationTriangle,
                    AutoHide = false,
                    Type = ToastMessageType.Danger,
                    Placement = placement,
                    HelpText = helpText,
                };

                return options;
            }
        }
    }
}

