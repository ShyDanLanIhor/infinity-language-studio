using Shyryi.Essentials.Entities;
using Shyryi.Essentials.Entities.TypeConverters;
using Shyryi.Essentials.Exceptions;
using Shyryi.Essentials.Utils;
using Shyryi.Shared.Base.Utils;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Shyryi.Shared.Base.Entities.TypeConverters;

public class SameNameTypeConverter<TSource> :
    TypeConverterBase<TSource>
{
    public bool AssignProperties { get; set; } = true;
    public bool AssignFields { get; set; } = false;

    public override bool CanConvertTo(ITypeDescriptorContext? context, [NotNullWhen(true)] Type? destType)
        => HasParameterlessConstructor(destType);

    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? src, Type destType)
    {
        if (src == default) return default;

        var dest = Activator.CreateInstance(destType);

        if (dest is null) throw new UnreachableCodeException();

        InjectBySameName(dest, src);

        return dest;
    }

    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type srcType)
    {
        var destType = context?.PropertyDescriptor?.PropertyType;

        return destType is not null && HasParameterlessConstructor(destType);
    }

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object src)
    {
        var destType = context!.PropertyDescriptor!.PropertyType;
        var dest = Activator.CreateInstance(destType);

        if (dest is null) throw new UnreachableCodeException();

        InjectBySameName(dest, src);

        return dest;
    }

    protected InjectionPair[] InjectBySameName(object dest, object src)
    {
        var destType = dest.GetType();
        var srcType = src.GetType();

        var ignoredMembers = new List<DataMemberInfo>();

        if (!AssignProperties)
        {
            ignoredMembers.AddRange(destType.GetProperties().Select(field => new DataMemberInfo(field)));
        }

        if (!AssignFields)
        {
            ignoredMembers.AddRange(destType.GetFields().Select(field => new DataMemberInfo(field)));
        }

        var pairs = InjectionUtil.InjectBySameName(destType, dest, srcType, src, new InjectionUtil.InjectionBySameNameRequest
        {
        });

        return pairs.ToArray();
    }

    private bool HasParameterlessConstructor(Type? type)
        => type?.GetConstructor(Type.EmptyTypes) is not null;
}
