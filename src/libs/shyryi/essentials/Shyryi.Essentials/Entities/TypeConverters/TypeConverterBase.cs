using System.Collections;
using System.ComponentModel;

namespace Shyryi.Essentials.Entities.TypeConverters;

public class TypeConverterBase<TSource> :
    TypeConverter
{
    public override object? CreateInstance(ITypeDescriptorContext? context, IDictionary propertyValues)
    {
        return base.CreateInstance(context, propertyValues);
    }
}
