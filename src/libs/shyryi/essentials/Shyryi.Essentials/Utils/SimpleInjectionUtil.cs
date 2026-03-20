using Shyryi.Essentials.Entities;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.Utils.Reflection;
using System.Collections;
using System.Reflection;

namespace Shyryi.Essentials.Utils;

public static class SimpleInjectionUtil
{
    public static InjectionPair[] InjectBySameName(Type destType, object dest, Type srcType, object src)
        => InjectBySameNameInternal(destType, dest, srcType, src).ToArray();

    private static IEnumerable<InjectionPair> InjectBySameNameInternal(Type destType, object dest, Type srcType, object src)
    {
        var destDataMembers = destType.GetDataMembers();
        var srcDataMembers = srcType.GetDataMembers();

        var joinedDataMemberPairs = destDataMembers.Join(srcDataMembers,
                                                         destDataMember => destDataMember.Name,
                                                         srcDataMember => srcDataMember.Name,
                                                         (destDataMember, srcDataMember) => new InjectionPair(destDataMember, srcDataMember))
                                                   .ToList();

        foreach (var pair in InjectAssignableBySameName(destType, dest, srcType, src, joinedDataMemberPairs))
        {
            joinedDataMemberPairs.Remove(pair);

            yield return pair;
        }

        foreach (var pair in InjectEnforcedCollectionsBySameName(destType, dest, srcType, src, joinedDataMemberPairs))
        {
            joinedDataMemberPairs.Remove(pair);

            yield return pair;
        }
    }

    public static GetSettableValueRequest CreateSettableValueRequest(Type destType, Type srcType, object? srcValue)
        => new GetSettableValueRequest
        {
            DestType = destType,
            SrcType = srcType,
            SrcValue = srcValue,
        };

    public static IEnumerable<InjectionPair> InjectAssignableBySameName(Type destType, object dest, Type srcType, object src, IEnumerable<InjectionPair> pairs, Func<GetSettableValueRequest, GetSettableValueResult> settableGetterFunc = null!, Func<Type, Type, object?, GetSettableValueRequest> settableValueRequestFactory = null!)
    {
        settableGetterFunc ??= GetSettableValue;
        settableValueRequestFactory ??= CreateSettableValueRequest;

        var items = pairs.Select(pair =>
                         {
                             var request = settableValueRequestFactory(pair.DestDataMember.DataType, pair.SrcDataMember.DataType, pair.SrcDataMember.GetValue(src));
                             var settableResult = settableGetterFunc(request);

                             return (InjectionPair: pair, SettableResult: settableResult);
                         })
                         .Where(result => result.SettableResult.IsSettable)
                         .ToArray();

        foreach (var item in items)
        {
            item.InjectionPair.DestDataMember.SetValue(dest, item.SettableResult.Value);

            yield return item.InjectionPair;
        }
    }

    public static IEnumerable<InjectionPair> InjectEnforcedCollectionsBySameName(Type destType, object dest, Type srcType, object src, IEnumerable<InjectionPair> pairs, Func<GetSettableValueRequest, GetSettableValueResult> settableGetterFunc = null!, Func<Type, Type, object?, GetSettableValueRequest> settableValueRequestFactory = null!)
    {
        settableGetterFunc ??= GetSettableValue;
        settableValueRequestFactory ??= CreateSettableValueRequest;

        var pairArray = pairs.ToArray();

        foreach (var pair in pairArray)
        {
            var srcEnumerableElementType = GetIEnumerableElementType(pair.SrcDataMember.DataType);
            var destEnumerableElementType = GetIEnumerableElementType(pair.DestDataMember.DataType);

            if (srcEnumerableElementType is null || destEnumerableElementType is null) continue;

            var srcValue = pair.SrcDataMember.GetValue(src);

            if (srcValue is IEnumerable srcIEnumerable)
            {
                var destObjValueList = new List<object?>();

                var shouldInject = true;
                foreach (var srcValueItem in srcIEnumerable)
                {
                    var request = settableValueRequestFactory(destEnumerableElementType, srcEnumerableElementType, srcValueItem);
                    var settableResult = settableGetterFunc(request);

                    if (!settableResult.IsSettable)
                    {
                        shouldInject = false;
                        break;
                    }

                    destObjValueList.Add(settableResult.Value);
                }

                if (!shouldInject) continue;

                var injectedPair = InjectEnforcedCollection(pair, dest, destEnumerableElementType, destObjValueList);

                if (injectedPair is null) continue;

                yield return injectedPair.Value;
            }
        }
    }

    public static InjectionPair? InjectEnforcedCollection(InjectionPair pair, object dest, Type destEnumerableType, List<object?> destObjValueList)
    {
        // Arrays: preserve previous behavior - create and assign new array
        if (pair.DestDataMember.DataType.IsArray)
        {
            var destArray = Array.CreateInstance(destEnumerableType, destObjValueList.Count);

            for (int index = 0; index < destObjValueList.Count; index++)
            {
                destArray.SetValue(destObjValueList[index], index);
            }

            pair.DestDataMember.SetValue(dest, destArray);

            return pair;
        }

        if (pair.DestDataMember.DataType.IsGenericType)
        {
            var destGenericTypeDefinition = pair.DestDataMember.DataType.GetGenericTypeDefinition();

            // Special path: mutate existing ICollection<T> where T : IIdentifiable
            if (destGenericTypeDefinition == typeof(ICollection<>) &&
                typeof(IIdentifiable).IsAssignableFrom(destEnumerableType))
            {
                // Ensure destination collection instance exists
                var destCollectionObj = pair.DestDataMember.GetValue(dest);
                if (destCollectionObj is null)
                {
                    var concreteListType = typeof(List<>).MakeGenericType(destEnumerableType);
                    destCollectionObj = Activator.CreateInstance(concreteListType)!;
                    pair.DestDataMember.SetValue(dest, destCollectionObj);
                }

                // Build IEnumerable<T> from destObjValueList via OfType<T> (filters nulls and non-assignable)
                var ofTypeMethod = typeof(Enumerable).GetMethods(BindingFlags.Public | BindingFlags.Static)
                                                     .First(m => m.Name == "OfType" && m.GetParameters().Length == 1)
                                                     .MakeGenericMethod(destEnumerableType);
                var srcEnumerableOfT = ofTypeMethod.Invoke(null, new object[] { destObjValueList })!;

                // Call generic injector without any adapter
                var injectorMethod = typeof(SimpleInjectionUtil)
                                     .GetMethod(nameof(InjectICollectionGeneric), BindingFlags.NonPublic | BindingFlags.Static)!
                                     .MakeGenericMethod(destEnumerableType);

                injectorMethod.Invoke(null, new[] { destCollectionObj, srcEnumerableOfT });

                return pair;
            }

            // Previous behavior for common collection interfaces: create and assign new List<T>
            if (destGenericTypeDefinition == typeof(List<>) || destGenericTypeDefinition == typeof(IList<>)
                                                            || destGenericTypeDefinition == typeof(ICollection<>)
                                                            || destGenericTypeDefinition == typeof(IEnumerable<>))
            {
                var concreteListType = typeof(List<>).MakeGenericType(destEnumerableType);
                var listInstance = (IList)Activator.CreateInstance(concreteListType, destObjValueList.Count)!;

                foreach (var item in destObjValueList)
                {
                    listInstance.Add(item);
                }

                pair.DestDataMember.SetValue(dest, listInstance);
                return pair;
            }
        }

        return null;
    }

    // Generic implementation used internally to mutate ICollection<T> without adapters.
    // Removes items missing in src (by non-null id) and adds new ones.
    private static void InjectICollectionGeneric<T>(ICollection<T> destCollection, IEnumerable<T> srcEnumerable)
        where T : IIdentifiable
    {
        if (destCollection is null) return;

        var srcList = (srcEnumerable ?? Enumerable.Empty<T>()).ToList();

        var srcIds = new HashSet<object?>(srcList.Select(x => x?.GetIdAsObject()).Where(id => id is not null));

        var destSnapshot = destCollection.ToList();
        foreach (var existing in destSnapshot)
        {
            var id = existing?.GetIdAsObject();
            if (id is object oid && !srcIds.Contains(oid))
            {
                destCollection.Remove(existing!);
            }
        }

        var destIds = new HashSet<object?>(destCollection.Select(d => d?.GetIdAsObject()).Where(id => id is not null));
        foreach (var add in srcList)
        {
            var id = add?.GetIdAsObject();
            if (id is object oid && !destIds.Contains(oid))
            {
                destCollection.Add(add!);
            }
        }
    }

    public class GetSettableValueRequest
    {
        public Type DestType { get; set; } = null!;
        public Type SrcType { get; set; } = null!;
        public object? SrcValue { get; set; }
    }

    public struct GetSettableValueResult
    {
        public static GetSettableValueResult Failed => new GetSettableValueResult { IsSettable = false, };
        public bool IsSettable { get; set; }
        public object? Value { get; set; }
    }

    public static GetSettableValueResult GetSettableValue(GetSettableValueRequest request)
    {
        if (request.DestType.IsAssignableFrom(request.SrcType))
        {
            return new GetSettableValueResult
            {
                IsSettable = true,
                Value = request.SrcValue,
            };
        }

        return GetSettableValueResult.Failed;
    }

    public static Type? GetIEnumerableElementType(Type type)
    {
        var enumerableSelf = type.IsGenericType
                           ? type.GetGenericTypeDefinition()
                           : null;

        if (enumerableSelf == typeof(IEnumerable<>))
        {
            return type.GenericTypeArguments.FirstOrDefault();
        }

        var enumerableInterface = type.GetInterfaces()
                                      .FirstOrDefault(іnterface => іnterface.IsGenericType
                                                                && іnterface.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        if (enumerableInterface is not null)
        {
            return enumerableInterface.GenericTypeArguments.FirstOrDefault();
        }

        return default;
    }
}

public struct InjectionPair
{
    public InjectionPair(DataMemberInfo destDataMember, DataMemberInfo srcDataMember)
    {
        DestDataMember = destDataMember;
        SrcDataMember = srcDataMember;
    }

    public DataMemberInfo DestDataMember { get; set; }
    public DataMemberInfo SrcDataMember { get; set; }
}
