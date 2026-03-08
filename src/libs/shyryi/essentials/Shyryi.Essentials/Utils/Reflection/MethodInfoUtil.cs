using System.Reflection;

namespace Shyryi.Essentials.Utils.Reflection;

public static class MethodInfoUtil
{
    public static bool IsGetter(this MethodInfo method) => method.IsSpecialName
                                                        && method.Name.StartsWith("get_")
                                                        && method.ReturnType != typeof(void)
                                                        && method.GetParameters().Length == 0;

    public static bool IsSetter(this MethodInfo method) => method.IsSpecialName
                                                        && method.Name.StartsWith("set_")
                                                        && method.ReturnType == typeof(void)
                                                        && method.GetParameters().Length == 1;
}
