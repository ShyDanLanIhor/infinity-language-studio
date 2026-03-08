using Shyryi.Essentials.Entities;
using System.Collections;

namespace Shyryi.Essentials.Utils.Reflection;

public static class TypeUtil
{
    public static bool IsStatic(this Type type)
    {
        return type.IsAbstract && type.IsSealed;
    }

    public static DataMemberInfo[] GetDataMembers(this Type type)
    {
        return type.GetMembers()
                   .Where(member => member.IsDataMember())
                   .Select(member => member.GetDataMember())
                   .ToArray();
    }

    public static bool IsRefType(this Type type)
        => !type.IsValueType && type != typeof(string);

    public static bool IsEnumerableType(this Type type)
    {
        if (type == typeof(string)) return false;

        return typeof(IEnumerable).IsAssignableFrom(type);
    }

    public static string GetFriendlyTypeName(this Type type, string genericPrefix = "Of", string genericSeparator = "And")
    {
        if (!type.IsGenericType) return type.Name;

        var baseName = type.Name;
        var backtickIndex = baseName.IndexOf('`');
        if (backtickIndex > 0)
            baseName = baseName.Substring(0, backtickIndex);

        var args = type.GetGenericArguments().Select(t => GetFriendlyTypeName(t, genericPrefix, genericSeparator));

        return $"{baseName}{genericPrefix}{string.Join(genericSeparator, args)}";
    }

}
