using System.Reflection;
using Shyryi.Essentials.Utils.Reflection;

namespace Shyryi.Infra.Base.IData;

public interface IDbSchemaNaming
{
    string GetTableName(DbTableNamingInfo tableInfo);

    string GetColumnName(DbTableNamingInfo tableInfo, DbColumnNamingInfo columnInfo);

    string GetPrimaryKeyName(DbTableNamingInfo tableInfo, IEnumerable<DbColumnNamingInfo> columnInfos);

    string GetForeignKeyName(DbTableNamingInfo principalTableInfo, DbTableNamingInfo dependentTableInfo, IEnumerable<DbColumnNamingInfo> columnInfos);

    string GetIndexName(DbTableNamingInfo tableInfo, IEnumerable<DbColumnNamingInfo> columnInfos);
    string GetUniqueIndexName(DbTableNamingInfo tableInfo, IEnumerable<DbColumnNamingInfo> columnInfos);

    string GetJoinTableName(DbTableNamingInfo leftTableInfo, DbTableNamingInfo rightTableInfo, DbColumnNamingInfo? leftCollectionInfo = null, DbColumnNamingInfo? rightCollectionInfo = null);
    string GetLeftJoinColumnName(DbTableNamingInfo leftTableInfo, DbTableNamingInfo rightTableInfo, DbColumnNamingInfo? leftCollectionInfo = null, DbColumnNamingInfo? rightCollectionInfo = null);
    string GetRightJoinColumnName(DbTableNamingInfo leftTableInfo, DbTableNamingInfo rightTableInfo, DbColumnNamingInfo? leftCollectionInfo = null, DbColumnNamingInfo? rightCollectionInfo = null);
}

public abstract class DbTableNamingInfo
{
    public abstract string GetName();

    public static bool operator ==(DbTableNamingInfo? left, DbTableNamingInfo? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(DbTableNamingInfo? left, DbTableNamingInfo? right)
    {
        return !(left == right);
    }

    public abstract override int GetHashCode();

    public abstract override bool Equals(object? obj);
}

public class StringDbTableNamingInfo :
    DbTableNamingInfo
{
    public string Name { get; }
    public StringDbTableNamingInfo(string name)
    {
        Name = name;
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is StringDbTableNamingInfo other)
        {
            return Name == other.Name;
        }

        return false;
    }

    public static bool operator ==(StringDbTableNamingInfo? left, StringDbTableNamingInfo? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(StringDbTableNamingInfo? left, StringDbTableNamingInfo? right)
    {
        return !(left == right);
    }

    public override string ToString() => $"String: {Name}";

    public override string GetName() => Name;
}

public class TypeDbTableNamingInfo :
    DbTableNamingInfo
{
    public Type Type { get; }
    public TypeDbTableNamingInfo(Type type)
    {
        Type = type;
    }

    public override int GetHashCode()
    {
        return Type.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is TypeDbTableNamingInfo other)
        {
            return Type == other.Type;
        }

        return false;
    }

    public static bool operator ==(TypeDbTableNamingInfo? left, TypeDbTableNamingInfo? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(TypeDbTableNamingInfo? left, TypeDbTableNamingInfo? right)
    {
        return !(left == right);
    }

    public override string ToString() => $"Type: {Type.Name}";

    public override string GetName() => Type.GetFriendlyTypeName();
}

public abstract class DbColumnNamingInfo
{
    public abstract string GetName();

    public abstract override int GetHashCode();
    public abstract override bool Equals(object? obj);

    public static bool operator ==(DbColumnNamingInfo? left, DbColumnNamingInfo? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(DbColumnNamingInfo? left, DbColumnNamingInfo? right)
    {
        return !(left == right);
    }
}

public class StringDbColumnNamingInfo :
    DbColumnNamingInfo
{
    public string Name { get; }

    public StringDbColumnNamingInfo(string name)
    {
        Name = name;
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is StringDbColumnNamingInfo other)
        {
            return Name == other.Name;
        }

        return false;
    }

    public static bool operator ==(StringDbColumnNamingInfo? left, StringDbColumnNamingInfo? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(StringDbColumnNamingInfo? left, StringDbColumnNamingInfo? right)
    {
        return !(left == right);
    }

    public override string ToString() => Name;

    public override string GetName() => Name;
}

public class PropertyDbColumnNamingInfo :
    DbColumnNamingInfo
{
    public PropertyInfo PropertyInfo { get; }

    public PropertyDbColumnNamingInfo(PropertyInfo propertyInfo)
    {
        PropertyInfo = propertyInfo;
    }

    public override int GetHashCode()
    {
        return PropertyInfo.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is PropertyDbColumnNamingInfo other)
        {
            return PropertyInfo == other.PropertyInfo;
        }

        return false;
    }

    public static bool operator ==(PropertyDbColumnNamingInfo? left, PropertyDbColumnNamingInfo? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(PropertyDbColumnNamingInfo? left, PropertyDbColumnNamingInfo? right)
    {
        return !(left == right);
    }

    public override string ToString() => $"Property: {PropertyInfo.Name}";

    public override string GetName() => PropertyInfo.Name;
}