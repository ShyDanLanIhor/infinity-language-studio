using System;
using System.Text;

namespace Shyryi.WebApi.Client.Gen;

// The naming rules of WebApiContractUtil in Shyryi.Shared.Base, which the server maps its endpoints with.
// Client.Core tests compare both for every ILS contract.
internal static class WebApiRouteNaming
{
    private const string InterfacePrefix = "I";
    private const string ServiceSuffix = "Service";

    // "ILessonTemplateService" -> "lesson-template".
    public static string? GetServiceSegment(string interfaceName)
    {
        var name = interfaceName;

        if (name.Length > InterfacePrefix.Length
         && name.StartsWith(InterfacePrefix, StringComparison.Ordinal)
         && char.IsUpper(name[InterfacePrefix.Length]))
        {
            name = name.Substring(InterfacePrefix.Length);
        }

        if (name.Length > ServiceSuffix.Length && name.EndsWith(ServiceSuffix, StringComparison.Ordinal))
        {
            name = name.Substring(0, name.Length - ServiceSuffix.Length);
        }

        return FormatSegment(name);
    }

    // "RetrieveAsIdsAll" -> "retrieve-as-ids-all": a word starts at every uppercase letter, as in TextFormatting's UpperCamelCase.
    public static string? FormatSegment(string upperCamelCaseName)
    {
        if (upperCamelCaseName.Length == 0 || !char.IsUpper(upperCamelCaseName[0])) return null;

        var builder = new StringBuilder(upperCamelCaseName.Length + 8);

        for (var index = 0; index < upperCamelCaseName.Length; index++)
        {
            var character = upperCamelCaseName[index];

            if (char.IsUpper(character))
            {
                if (index > 0) builder.Append('-');

                builder.Append(char.ToLowerInvariant(character));
            }
            else
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }

    // "ILessonService" -> "LessonServiceClient".
    public static string GetClientName(string interfaceName)
    {
        var name = interfaceName.Length > InterfacePrefix.Length
                && interfaceName.StartsWith(InterfacePrefix, StringComparison.Ordinal)
                && char.IsUpper(interfaceName[InterfacePrefix.Length])
                 ? interfaceName.Substring(InterfacePrefix.Length)
                 : interfaceName;

        return name + "Client";
    }
}
