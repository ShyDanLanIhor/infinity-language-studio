using Shyryi.Essentials.Attributes;
using Shyryi.Essentials.Entities;
using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Reflection;
using System.Collections;
using System.Diagnostics;
using System.Reflection;

namespace Shyryi.Domain.Base.Entities.ConfigMappers;

public class EntityToDtoConfigMapper<TResult> :
    AssemblerConfigMapperBase<TResult>
{
    public EntityToDtoConfigMapper()
    {

    }

    public EntityToDtoConfigMapper(Action<EntityToDtoConfigMapper<TResult>> func)
    {
        func(this);
    }

    public override TResult Map<TOther>(TOther other)
    {
        var selfType = GetType();
        var selfGenericTypeDefinition = selfType.GetGenericTypeDefinition();

        var stackTrace = new StackTrace();
        var frames = stackTrace.GetFrames();
        var callingMethods = frames.Select(frame => frame.GetMethod())
                                   .OfType<MethodBase>();
        var callingMapMethods = callingMethods.Where(method => method.GetCustomAttribute<MappingMethodAttribute>() is not null)
                                              .ToArray() ?? new MethodBase[0];

        var mapped = Activator.CreateInstance<TResult>();

        if (mapped is null)
        {
            return default!;
        }

        if (other is null)
        {
            return default!;
        }

        var mappedType = mapped.GetType();
        var otherType = other.GetType();

        var mappedAllMembers = mappedType.GetMembers()
                                         .Where(member => member.MemberType is MemberTypes.Field
                                                       || member.MemberType is MemberTypes.Property)
                                         .Select(member => member.GetDataMember())
                                         .ToArray();

        var otherAllMembers = otherType.GetMembers()
                                       .Where(member => member.MemberType is MemberTypes.Field
                                                     || member.MemberType is MemberTypes.Property)
                                       .Select(member => member.GetDataMember())
                                       .ToArray();

        var mappedValidMembers = mappedAllMembers.Where(member => member.DataType != mappedType
                                                               && callingMapMethods.None(method => method.GetReturnType() == member.DataType))
                                                 .ToArray();

        var otherValidMembers = otherAllMembers.ToArray();

        var validMemberPairs = mappedValidMembers.GroupJoin(otherValidMembers,
                                                            mappedMember => mappedMember.Name,
                                                            otherMember => otherMember.Name,
                                                            (mappedMember, otherMembers) =>
                                                            {
                                                                return new DataMembersPair
                                                                {
                                                                    MappedMember = mappedMember,
                                                                    OtherMembers = otherMembers.ToArray(),
                                                                };
                                                            });

        foreach (var membersPair in validMemberPairs)
        {
            var mappedMember = membersPair.MappedMember;
            var otherMembers = membersPair.OtherMembers;

            if (TrySetPredefinedMappedMemberValue(mapped, mappedMember, other))
            {
                continue;
            }

            if (TrySetMappedMemberValue(mapped, mappedMember, other, otherMembers))
            {
                continue;
            }

            if (TrySetMappedMemberValueWithAssemblers(mapped, mappedMember, other, otherMembers))
            {
                continue;
            }

            if (TrySetMappedIEnumerableMemberValueWithAssemblers(mapped, mappedMember, other, otherMembers))
            {
                continue;
            }
        }

        var matchedMappedMembers = validMemberPairs.Select(pair => pair.MappedMember);

        foreach (var matchedMember in matchedMappedMembers)
        {
            var matchedMemberMembers = matchedMember.DataType
                                                    .GetMembers()
                                                    .Where(member => member.MemberType is MemberTypes.Field
                                                                  || member.MemberType is MemberTypes.Property)
                                                    .Select(member => member.GetDataMember());

            var currentMappedMembers = matchedMemberMembers.Where(member => member.DataType == mappedType)
                                                           .ToArray();

            if (currentMappedMembers.Length is 0)
            {
                continue;
            }

            var matchedMemberValue = matchedMember.GetValue(mapped);

            foreach (var currentMappedMember in currentMappedMembers)
            {
                currentMappedMember.SetValue(matchedMemberValue, mapped);
            }
        }

        return mapped;
    }

    private struct DataMembersPair
    {
        public DataMemberInfo MappedMember;
        public DataMemberInfo[] OtherMembers;
    }

    private bool TrySetPredefinedMappedMemberValue(object mapped, DataMemberInfo mappedMember, object other)
    {
        var memberMappings = MemberMappings.Where(mapping => mapping.Key.OtherType == other.GetType()
                                                          && mapping.Key.MemberName == mappedMember.Name)
                                           .ToArray();

        foreach (var memberMapping in memberMappings)
        {
            var value = memberMapping.Value(other);

            mappedMember.SetValue(mapped, value);
            return true;
        }

        return false;
    }

    private bool TrySetMappedMemberValue(object mapped, DataMemberInfo mappedMember, object other, IEnumerable<DataMemberInfo> otherMembers)
    {
        var otherMembersWithSameType = otherMembers.Where(otherMember => otherMember.DataType == mappedMember.DataType);

        foreach (var otherMember in otherMembersWithSameType)
        {
            var value = otherMember.GetValue(other);

            mappedMember.SetValue(mapped, value);
            return true;
        }

        return false;
    }

    private bool TrySetMappedMemberValueWithAssemblers(object mapped, DataMemberInfo mappedMember, object other, IEnumerable<DataMemberInfo> otherMembers)
    {
        var assemblers = GetAssemblersByEntityTypes(otherMembers.Select(o => o.DataType));

        var mappingMethods = assemblers.SelectMany(assembler => assembler.GetMethods())
                                       .Where(method => method.GetCustomAttributes<MappingMethodAttribute>().Any()
                                                     && method.GetParameters().Count() is 1)
                                       .ToArray();

        foreach (var otherMember in otherMembers)
        {
            foreach (var mappingMethod in mappingMethods)
            {
                var validReturnType = mappedMember.DataType == mappingMethod.ReturnType;
                var validParameterType = otherMember.DataType == mappingMethod.GetParameters()
                                                                              .First().ParameterType;

                if (validReturnType && validParameterType)
                {
                    var value = mappingMethod.Invoke(null, new[] { otherMember.GetValue(other) });

                    mappedMember.SetValue(mapped, value);

                    return true;
                }
            }
        }

        return false;
    }

    private bool TrySetMappedIEnumerableMemberValueWithAssemblers(object mapped, DataMemberInfo mappedMember, object other, IEnumerable<DataMemberInfo> otherMembers)
    {
        var mappedElementType = GetIEnumerableElementType(mappedMember.DataType);

        if (mappedElementType is null)
        {
            return false;
        }

        foreach (var otherMember in otherMembers)
        {
            var otherElementType = GetIEnumerableElementType(otherMember.DataType);

            if (otherElementType is null)
            {
                continue;
            }

            var assemblers = GetAssemblersByEntityType(otherElementType);

            var mappingMethods = assemblers.SelectMany(assembler => assembler.GetMethods())
                                           .Where(method => method.GetCustomAttributes<MappingMethodAttribute>().Any()
                                                         && method.GetParameters().Any())
                                           .ToArray();

            foreach (var mappingMethod in mappingMethods)
            {
                var mappingMethodReturnType = mappingMethod.ReturnType;
                var mappingMethodParameterType = mappingMethod.GetParameters().First().ParameterType;

                if (mappedElementType == mappingMethodReturnType && otherElementType == mappingMethodParameterType)
                {
                    var otherIEnumerableObj = otherMember.GetValue(other);

                    var otherIEnumerable = otherIEnumerableObj as IEnumerable;

                    if (otherIEnumerable is null)
                    {
                        return false;
                    }

                    var enumerator = otherIEnumerable.GetEnumerator();

                    var mappedIEnumerableValues = new List<object>();

                    while (enumerator.MoveNext())
                    {
                        var current = enumerator.Current;

                        var value = mappingMethod.Invoke(null, new[] { current });

                        mappedIEnumerableValues.Add(value!);
                    }

                    var mappedListType = typeof(List<>).MakeGenericType(mappingMethodReturnType);

                    if (mappedMember.DataType.IsArray)
                    {
                        var array = Array.CreateInstance(mappedElementType, mappedIEnumerableValues.Count);

                        for (int i = 0; i < mappedIEnumerableValues.Count; i++)
                        {
                            array.SetValue(mappedIEnumerableValues[i], i);
                        }

                        mappedMember.SetValue(mapped, array);
                        return true;
                    }
                    else if (mappedMember.DataType.IsAssignableFrom(mappedListType))
                    {
                        var mappedCollection = Activator.CreateInstance(mappedListType, mappedIEnumerableValues.Count);

                        if (mappedCollection is IList mappedList)
                        {
                            foreach (var value in mappedIEnumerableValues)
                            {
                                mappedList.Add(value);
                            }

                            mappedMember.SetValue(mapped, mappedList);
                            return true;
                        }
                    }

                    return false;
                }
            }
        }

        return false;
    }

    private static Type? GetIEnumerableElementType(Type type)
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