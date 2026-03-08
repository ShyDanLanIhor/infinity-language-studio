using System.Collections.ObjectModel;

namespace Shyryi.Essentials.Utils.Collections;

public static class CollectionUtil
{
    public static Collection<T> ToCollection<T>(this IEnumerable<T> enumerable)
        => new Collection<T>(enumerable.ToArray());
}
