using System.Reflection;

namespace Shyryi.Essentials.Utils.Reflection;

public static class MemberInfoUtil
{
    public static Type? GetReturnType(this MethodBase method)
    {
        if (method is MethodInfo info)
        {
            return info.ReturnType;
        }

        return default;
    }
}
