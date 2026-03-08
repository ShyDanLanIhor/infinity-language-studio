namespace Shyryi.Essentials.Utils.Primitive;

public static class EnumUtil
{
    public static TEnum ToObject<TEnum>(object src)
        where TEnum : Enum
        => (TEnum)Enum.ToObject(typeof(TEnum), src);

    public static IEnumerable<T> ExceptCurrent<T>(this IEnumerable<T> source)
        where T : struct, Enum
    {
        var allValues = Enum.GetValues<T>();
        foreach (T value in allValues)
        {
            if (!source.Contains(value))
                yield return value;
        }
    }
}
