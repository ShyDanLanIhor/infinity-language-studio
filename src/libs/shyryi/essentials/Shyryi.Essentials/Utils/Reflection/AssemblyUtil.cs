using System.Reflection;

namespace Shyryi.Essentials.Utils.Reflection;

public static class AssemblyUtil
{
    private static string[] DefaultAssemblyStarts =
    {
        "System",
        "Microsoft",
    };

    public static bool IsDefault(this Assembly assembly)
    {
        return DefaultAssemblyStarts.Any(start => assembly.FullName?.StartsWith(start) ?? false);
    }
}
