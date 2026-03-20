using Shyryi.Essentials.Attributes;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Reflection;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Providers;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.Shared.Base.Mappers;
using System.Reflection;

namespace Shyryi.Shared.Base.Utils;

// TODO: Remake as in SimpleInjectionUtil and reuse it
public static class InjectionUtil
{
    public class InjectionBySameNameRequest
    {
        public IEnumerable<string> IgnoredMemberNames { get; set; } = Enumerable.Empty<string>();
        public IDbDataContext? DbDataContext { get; set; }
    }

    public static InjectionPair[] InjectBySameName<TDest, TSource>(TDest dest, TSource src, InjectionBySameNameRequest? request = null!)
        where TDest : notnull
        where TSource : notnull
        => InjectBySameName(typeof(TDest), dest, typeof(TSource), src, request).ToArray();

    public static InjectionPair[] InjectBySameName(Type destType, object dest, Type srcType, object src, InjectionBySameNameRequest? request = null!)
        => InjectBySameNameInternal(destType, dest, srcType, src, request).ToArray();

    private static IEnumerable<InjectionPair> InjectBySameNameInternal(Type destType, object dest, Type srcType, object src, InjectionBySameNameRequest? request = null!)
    {
        request ??= new InjectionBySameNameRequest();

        var destDataMembers = destType.GetDataMembers();
        var srcDataMembers = srcType.GetDataMembers();

        var joinedDataMemberPairs = destDataMembers.Join(srcDataMembers,
                                                         destDataMember => destDataMember.Name,
                                                         srcDataMember => srcDataMember.Name,
                                                         (destDataMember, srcDataMember) => new InjectionPair(destDataMember, srcDataMember))
                                                   .Where(pair => request.IgnoredMemberNames.None(name => name == pair.SrcDataMember.Name))
                                                   .ToList();

        GetSettableValueRequest CreateSettableValueRequest(Type destType, Type srcType, object? srcValue)
        {
            var gsvRequest = new GetSettableValueRequest
            {
                DestType = destType,
                SrcType = srcType,
                SrcValue = srcValue,
            };

            if (request is not null)
            {
                gsvRequest.DbDataContext = request.DbDataContext;
            }

            return gsvRequest!;
        }

        foreach (var pair in SimpleInjectionUtil.InjectAssignableBySameName(destType, dest, srcType, src, joinedDataMemberPairs, GetSettableValue, CreateSettableValueRequest))
        {
            joinedDataMemberPairs.Remove(pair);

            yield return pair;
        }

        foreach (var pair in SimpleInjectionUtil.InjectEnforcedCollectionsBySameName(destType, dest, srcType, src, joinedDataMemberPairs, GetSettableValue, CreateSettableValueRequest))
        {
            joinedDataMemberPairs.Remove(pair);

            yield return pair;
        }
    }

    public static SimpleInjectionUtil.GetSettableValueResult GetSettableValue(SimpleInjectionUtil.GetSettableValueRequest simpleRequest)
    {
        if (simpleRequest.DestType.IsAssignableFrom(simpleRequest.SrcType))
        {
            return new SimpleInjectionUtil.GetSettableValueResult
            {
                IsSettable = true,
                Value = simpleRequest.SrcValue,
            };
        }

        var dbEntityInterface = typeof(IDbEntity);
        var request = simpleRequest as GetSettableValueRequest;

        if (dbEntityInterface.IsAssignableFrom(simpleRequest.DestType))
        {
            if (request is not null)
            {
                if (request.DbDataContext is not null)
                {
                    if (!request.DestType.IsClass) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                    var genericIdentifiableInterface = typeof(IIdentifiable<>);

                    var srcIdInterface = request.SrcType.GetInterfaces()
                                                        .FirstOrDefault(i => i.IsGenericType
                                                                          && i.GetGenericTypeDefinition() == genericIdentifiableInterface);
                    if (srcIdInterface is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                    var destIdInterface = request.DestType.GetInterfaces()
                                                          .FirstOrDefault(i => i.IsGenericType
                                                                            && i.GetGenericTypeDefinition() == genericIdentifiableInterface);
                    if (destIdInterface is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                    var srcIdType = srcIdInterface.GetGenericArguments()[0];
                    var destIdType = destIdInterface.GetGenericArguments()[0];
                    if (srcIdType != destIdType) return SimpleInjectionUtil.GetSettableValueResult.Failed;
                    if (request.SrcValue is not IIdentifiable identifiable) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                    var idValue = identifiable.GetIdAsObject();

                    var method = typeof(InjectionUtil).GetMethod(nameof(GetEntityByIdOrDefault))!
                                                      .MakeGenericMethod(request.DestType, destIdType);

                    var entity = method.Invoke(null, new[] { request.DbDataContext, idValue });

                    return new SimpleInjectionUtil.GetSettableValueResult
                    {
                        IsSettable = true,
                        Value = entity,
                    };
                }
            }
        }
        else if (dbEntityInterface.IsAssignableFrom(simpleRequest.SrcType))
        {
            var assemblerInfo = AssemblerProvider.GetAssemblerByEntityType(simpleRequest.SrcType);
            if (assemblerInfo.HasValue)
            {
                var creationMethodInfos = assemblerInfo.Value.GetDtoCreationMethodFor(simpleRequest.DestType).ToArray();

                bool wasValueCreated = false;
                object? value = null;
                if (creationMethodInfos.Any())
                {
                    value = creationMethodInfos.Single().Invoke();
                    wasValueCreated = true;
                }
                else
                {
                    var destParameterlessCtor = simpleRequest.DestType.GetConstructor(Type.EmptyTypes);
                    if (destParameterlessCtor is not null)
                    {
                        value = destParameterlessCtor.Invoke(null);
                        wasValueCreated = true;
                    }
                }

                if (wasValueCreated)
                {
                    var injectionMethodInfos = assemblerInfo.Value.GetDtoInjectionMethodFor(simpleRequest.DestType, simpleRequest.SrcType);
                    foreach (var injectionMethodInfo in injectionMethodInfos)
                    {
                        injectionMethodInfo.Invoke(simpleRequest.SrcValue, value);

                        return new SimpleInjectionUtil.GetSettableValueResult
                        {
                            IsSettable = true,
                            Value = value,
                        };
                    }
                }
            }
        }

        if (simpleRequest.DestType.IsGenericType)
        {
            var destGenericTypeDef = simpleRequest.DestType.GetGenericTypeDefinition();

            if (destGenericTypeDef == typeof(IdInfo<>))
            {
                var srcIdInterface = simpleRequest.SrcType.GetInterfaces()
                                                          .FirstOrDefault(i => i.IsGenericType
                                                                            && i.GetGenericTypeDefinition() == typeof(IIdentifiable<>));
                if (srcIdInterface is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var srcIdType = srcIdInterface.GetGenericArguments()[0];
                if (simpleRequest.DestType.GetGenericArguments()[0] != srcIdType) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var toIdInfoMethod = typeof(InfoMapper).GetMethod(nameof(InfoMapper.ToIdInfo));
                if (toIdInfoMethod is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var genericMethod = toIdInfoMethod.MakeGenericMethod(srcIdType);

                if (simpleRequest.SrcValue is null)
                {
                    return new SimpleInjectionUtil.GetSettableValueResult
                    {
                        IsSettable = true,
                        Value = null,
                    };
                }

                var mappedValue = genericMethod.Invoke(null, simpleRequest.SrcValue.ValueAsEnumerable().ToArray());

                return new SimpleInjectionUtil.GetSettableValueResult
                {
                    IsSettable = true,
                    Value = mappedValue,
                };
            }

            if (destGenericTypeDef == typeof(NamableIdInfo<>))
            {
                var srcIdInterface = simpleRequest.SrcType.GetInterfaces()
                                                          .FirstOrDefault(i => i.IsGenericType
                                                                            && i.GetGenericTypeDefinition() == typeof(IIdentifiable<>));
                if (srcIdInterface is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var srcIdType = srcIdInterface.GetGenericArguments()[0];
                if (simpleRequest.DestType.GetGenericArguments()[0] != srcIdType) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                // Choose the proper overload based on available interfaces
                var srcInterfaces = simpleRequest.SrcType.GetInterfaces().Where(i => i.IsGenericType).ToArray();
                var namableIface = srcInterfaces.FirstOrDefault(i => i.GetGenericTypeDefinition() == typeof(INamableIdentifiable<>));
                var namedIface = srcInterfaces.FirstOrDefault(i => i.GetGenericTypeDefinition() == typeof(INamedIdentifiable<>));
                var providedNameIface = srcInterfaces.FirstOrDefault(i => i.GetGenericTypeDefinition() == typeof(IProvidedNameIdentifiable<>));

                var mapperMethods = typeof(InfoMapper).GetMethods(BindingFlags.Public | BindingFlags.Static);

                MethodInfo? toNamable = null;
                if (namableIface is not null)
                {
                    toNamable = mapperMethods.FirstOrDefault(m => m.Name == nameof(InfoMapper.ToNamableIdInfo)
                                                               && m.IsGenericMethodDefinition
                                                               && m.GetParameters().Length == 1
                                                               && m.GetParameters()[0].ParameterType.IsGenericType
                                                               && m.GetParameters()[0].ParameterType.GetGenericTypeDefinition() == typeof(INamableIdentifiable<>));
                }
                else if (namedIface is not null)
                {
                    toNamable = mapperMethods.FirstOrDefault(m => m.Name == nameof(InfoMapper.ToNamableIdInfo)
                                                               && m.IsGenericMethodDefinition
                                                               && m.GetParameters().Length == 1
                                                               && m.GetParameters()[0].ParameterType.IsGenericType
                                                               && m.GetParameters()[0].ParameterType.GetGenericTypeDefinition() == typeof(INamedIdentifiable<>));
                }
                else if (providedNameIface is not null)
                {
                    toNamable = mapperMethods.FirstOrDefault(m => m.Name == nameof(InfoMapper.ToNamableIdInfo)
                                                               && m.IsGenericMethodDefinition
                                                               && m.GetParameters().Length == 1
                                                               && m.GetParameters()[0].ParameterType.IsGenericType
                                                               && m.GetParameters()[0].ParameterType.GetGenericTypeDefinition() == typeof(IProvidedNameIdentifiable<>));
                }

                if (toNamable is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var genericMethod = toNamable.MakeGenericMethod(srcIdType);

                if (simpleRequest.SrcValue is null)
                {
                    return new SimpleInjectionUtil.GetSettableValueResult
                    {
                        IsSettable = true,
                        Value = null,
                    };
                }

                var mappedValue = genericMethod.Invoke(null, simpleRequest.SrcValue.ValueAsEnumerable().ToArray());

                return new SimpleInjectionUtil.GetSettableValueResult
                {
                    IsSettable = true,
                    Value = mappedValue,
                };
            }

            if (destGenericTypeDef == typeof(NamedIdInfo<>))
            {
                var srcIdInterface = simpleRequest.SrcType.GetInterfaces()
                                                    .FirstOrDefault(i => i.IsGenericType
                                                                      && i.GetGenericTypeDefinition() == typeof(IIdentifiable<>));
                if (srcIdInterface is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var srcIdType = srcIdInterface.GetGenericArguments()[0];
                if (simpleRequest.DestType.GetGenericArguments()[0] != srcIdType) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var srcNamedInterface = simpleRequest.SrcType.GetInterfaces()
                                                             .FirstOrDefault(i => i.IsGenericType
                                                                               && i.GetGenericTypeDefinition() == typeof(INamedIdentifiable<>));

                MethodInfo? mapMethod;
                if (srcNamedInterface is not null)
                {
                    mapMethod = typeof(InfoMapper).GetMethod(nameof(InfoMapper.ToNamedIdInfo));
                }
                else
                {
                    // Fallback to provided name if INamedIdentifiable<> is not implemented
                    var srcProvidedNameInterface = simpleRequest.SrcType.GetInterfaces()
                                                                        .FirstOrDefault(i => i.IsGenericType
                                                                                          && i.GetGenericTypeDefinition() == typeof(IProvidedNameIdentifiable<>));
                    if (srcProvidedNameInterface is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                    mapMethod = typeof(InfoMapper).GetMethod(nameof(InfoMapper.ToProvidedNamedIdInfo));
                }

                if (mapMethod is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var genericMethod = mapMethod.MakeGenericMethod(srcIdType);

                if (simpleRequest.SrcValue is null)
                {
                    return new SimpleInjectionUtil.GetSettableValueResult
                    {
                        IsSettable = true,
                        Value = null,
                    };
                }

                var mappedValue = genericMethod.Invoke(null, simpleRequest.SrcValue.ValueAsEnumerable().ToArray());

                return new SimpleInjectionUtil.GetSettableValueResult
                {
                    IsSettable = true,
                    Value = mappedValue,
                };
            }

            if (destGenericTypeDef == typeof(EnumedIdInfo<,>))
            {
                var srcEnumedInterface = simpleRequest.SrcType.GetInterfaces()
                                                        .FirstOrDefault(i => i.IsGenericType
                                                                          && i.GetGenericTypeDefinition() == typeof(IEnumedIdentifiable<,>));
                if (srcEnumedInterface is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var srcGenericArgs = srcEnumedInterface.GetGenericArguments();
                var srcIdType = srcGenericArgs[0];
                var srcEnumType = srcGenericArgs[1];

                var destGenericArgs = simpleRequest.DestType.GetGenericArguments();
                var destIdType = destGenericArgs[0];
                var destEnumType = destGenericArgs[1];

                if (destIdType != srcIdType || destEnumType != srcEnumType) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var toEnumedIdInfoMethod = typeof(InfoMapper).GetMethod(nameof(InfoMapper.ToEnumedIdInfo));
                if (toEnumedIdInfoMethod is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var genericMethod = toEnumedIdInfoMethod.MakeGenericMethod(srcIdType, srcEnumType);

                if (simpleRequest.SrcValue is null)
                {
                    return new SimpleInjectionUtil.GetSettableValueResult
                    {
                        IsSettable = true,
                        Value = null,
                    };
                }

                var mappedValue = genericMethod.Invoke(null, simpleRequest.SrcValue.ValueAsEnumerable().ToArray());

                return new SimpleInjectionUtil.GetSettableValueResult
                {
                    IsSettable = true,
                    Value = mappedValue,
                };
            }

            if (destGenericTypeDef == typeof(NamedEnumedIdInfo<,>))
            {
                var srcNamedEnumedInterface = simpleRequest.SrcType.GetInterfaces()
                                                             .FirstOrDefault(i => i.IsGenericType
                                                                               && i.GetGenericTypeDefinition() == typeof(INamedEnumedIdentifiable<,>));

                var useProvidedName = false;
                if (srcNamedEnumedInterface is null)
                {
                    // Fallback to provided-name enumed identifiable
                    srcNamedEnumedInterface = simpleRequest.SrcType.GetInterfaces()
                                                                   .FirstOrDefault(i => i.IsGenericType
                                                                                     && i.GetGenericTypeDefinition() == typeof(IProvidedNameEnumedIdentifiable<,>));
                    if (srcNamedEnumedInterface is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;
                    useProvidedName = true;
                }

                var srcGenericArgs = srcNamedEnumedInterface.GetGenericArguments();
                var srcIdType = srcGenericArgs[0];
                var srcEnumType = srcGenericArgs[1];

                var destGenericArgs = simpleRequest.DestType.GetGenericArguments();
                var destIdType = destGenericArgs[0];
                var destEnumType = destGenericArgs[1];

                if (destIdType != srcIdType || destEnumType != srcEnumType) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var methodName = useProvidedName
                               ? nameof(InfoMapper.ToProvidedNameEnumedIdInfo)
                               : nameof(InfoMapper.ToNamedEnumedIdInfo);

                var mapMethod = typeof(InfoMapper).GetMethod(methodName);
                if (mapMethod is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var genericMethod = mapMethod.MakeGenericMethod(srcIdType, srcEnumType);

                if (simpleRequest.SrcValue is null)
                {
                    return new SimpleInjectionUtil.GetSettableValueResult
                    {
                        IsSettable = true,
                        Value = null,
                    };
                }

                var mappedValue = genericMethod.Invoke(null, simpleRequest.SrcValue.ValueAsEnumerable().ToArray());

                return new SimpleInjectionUtil.GetSettableValueResult
                {
                    IsSettable = true,
                    Value = mappedValue,
                };
            }

            if (destGenericTypeDef == typeof(PersonNamingIdInfo<>))
            {
                var srcPersonNamingIdentifiable = simpleRequest.SrcType.GetInterfaces()
                                                                       .FirstOrDefault(i => i.IsGenericType
                                                                                         && i.GetGenericTypeDefinition() == typeof(IPersonNamingIdentifiable<>));
                if (srcPersonNamingIdentifiable is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var srcIdType = srcPersonNamingIdentifiable.GetGenericArguments()[0];
                var destIdType = simpleRequest.DestType.GetGenericArguments()[0];
                if (destIdType != srcIdType) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var toPersonNamingMethod = typeof(InfoMapper).GetMethod(nameof(InfoMapper.ToPersonNamingIdInfo));
                if (toPersonNamingMethod is null) return SimpleInjectionUtil.GetSettableValueResult.Failed;

                var genericMethod = toPersonNamingMethod.MakeGenericMethod(srcIdType);

                if (simpleRequest.SrcValue is null)
                {
                    return new SimpleInjectionUtil.GetSettableValueResult
                    {
                        IsSettable = true,
                        Value = null,
                    };
                }

                var mappedValue = genericMethod.Invoke(null, simpleRequest.SrcValue.ValueAsEnumerable().ToArray());

                return new SimpleInjectionUtil.GetSettableValueResult
                {
                    IsSettable = true,
                    Value = mappedValue,
                };
            }
        }

        return SimpleInjectionUtil.GetSettableValueResult.Failed;
    }

    public static TEntity? GetEntityByIdOrDefault<TEntity, TId>(IDbDataContext dbDataContext, TId id)
        where TEntity : class, IDbEntity, IIdentifiable<TId>
    {
        var entity = dbDataContext.DbEntity<TEntity>().FirstOrDefault(e => e.Id.Equals(id));

        return entity;
    }

    public class GetSettableValueRequest :
        SimpleInjectionUtil.GetSettableValueRequest
    {
        public IDbDataContext? DbDataContext { get; set; }
    }
}
