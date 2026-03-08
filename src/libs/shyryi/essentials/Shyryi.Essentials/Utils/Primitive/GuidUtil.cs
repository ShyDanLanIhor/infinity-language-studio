using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Essentials.Utils.Primitive;

public static class GuidUtil
{
    public static bool IsDefaultOrEmpty(this Guid src)
    {
        return src == default || src == Guid.Empty;
    }

    public static bool NotDefaultNorEmpty(this Guid src)
    {
        return !src.IsDefaultOrEmpty();
    }

    public static bool IsNullOrEmpty([NotNullWhen(false)] this Guid? src)
    {
        return src is null || src == Guid.Empty;
    }

    public static bool NotNullNorEmpty([NotNullWhen(true)] this Guid? src)
    {
        return !src.IsNullOrEmpty();
    }
}
