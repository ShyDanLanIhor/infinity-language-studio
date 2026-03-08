using Shyryi.Essentials.Entities;
using System.Reflection;

namespace Shyryi.Essentials.Utils.Reflection;

public static class DataMemberInfoUtil
{
    public static DataMemberInfo? GetDataMemberOrDefault(this MemberInfo member)
    {
        if (member is PropertyInfo property)
        {
            return new DataMemberInfo(property);
        }

        if (member is FieldInfo field)
        {
            return new DataMemberInfo(field);
        }

        return default;
    }

    public static DataMemberInfo GetDataMember(this MemberInfo member)
    {
        var data = GetDataMemberOrDefault(member);

        if (data is null)
        {
            throw new ArgumentException(nameof(member));
        }

        return data;
    }

    public static bool IsDataMember(this MemberInfo member)
    {
        if (member is PropertyInfo property)
        {
            return true;
        }

        if (member is FieldInfo field)
        {
            return true;
        }

        return false;
    }
}
