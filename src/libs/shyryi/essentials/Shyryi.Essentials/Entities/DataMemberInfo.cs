using System.Diagnostics;
using System.Reflection;

namespace Shyryi.Essentials.Entities;

public class DataMemberInfo :
    MemberInfo
{
    private readonly PropertyInfo? _property;
    private readonly FieldInfo? _field;

    public DataMemberInfo(PropertyInfo property)
    {
        _property = property;
    }

    public DataMemberInfo(FieldInfo field)
    {
        _field = field;
    }

    public virtual Type DataType
    {
        get
        {
            if (_property is not null)
            {
                return _property.PropertyType;
            }

            if (_field is not null)
            {
                return _field.FieldType;
            }

            throw new UnreachableException();
        }
    }

    public virtual void SetValue(object? obj, object? value)
    {
        if (_property is not null)
        {
            _property.SetValue(obj, value);
            return;
        }

        if (_field is not null)
        {
            _field.SetValue(obj, value);
            return;
        }

        throw new UnreachableException();
    }

    public virtual object? GetValue(object? obj)
    {
        if (_property is not null)
        {
            return _property.GetValue(obj);
        }

        if (_field is not null)
        {
            return _field.GetValue(obj);
        }

        throw new UnreachableException();
    }

    public override Type? DeclaringType
    {
        get
        {
            if (_property is not null)
            {
                return _property.DeclaringType;
            }

            if (_field is not null)
            {
                return _field.DeclaringType;
            }

            throw new UnreachableException();
        }
    }

    public override MemberTypes MemberType
    {
        get
        {
            if (_property is not null)
            {
                return _property.MemberType;
            }

            if (_field is not null)
            {
                return _field.MemberType;
            }

            throw new UnreachableException();
        }
    }

    public override string Name
    {
        get
        {
            if (_property is not null)
            {
                return _property.Name;
            }

            if (_field is not null)
            {
                return _field.Name;
            }

            throw new UnreachableException();
        }
    }

    public override Type? ReflectedType
    {
        get
        {
            if (_property is not null)
            {
                return _property.ReflectedType;
            }

            if (_field is not null)
            {
                return _field.ReflectedType;
            }

            throw new UnreachableException();
        }
    }

    public override object[] GetCustomAttributes(bool inherit)
    {
        if (_property is not null)
        {
            return _property.GetCustomAttributes(inherit);
        }

        if (_field is not null)
        {
            return _field.GetCustomAttributes(inherit);
        }

        throw new UnreachableException();
    }

    public override object[] GetCustomAttributes(Type attributeType, bool inherit)
    {
        if (_property is not null)
        {
            return _property.GetCustomAttributes(attributeType, inherit);
        }

        if (_field is not null)
        {
            return _field.GetCustomAttributes(attributeType, inherit);
        }

        throw new UnreachableException();
    }

    public override bool IsDefined(Type attributeType, bool inherit)
    {
        if (_property is not null)
        {
            return _property.IsDefined(attributeType, inherit);
        }

        if (_field is not null)
        {
            return _field.IsDefined(attributeType, inherit);
        }

        throw new UnreachableException();
    }
}
