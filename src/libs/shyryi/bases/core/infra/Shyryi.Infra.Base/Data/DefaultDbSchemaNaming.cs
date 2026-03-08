using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Infra.Base.IData;

namespace Shyryi.Infra.Base.Data;

public class DefaultDbSchemaNaming :
    IDbSchemaNaming
{
    public const string DefaultSeparator = "_";

    public string GetTableName(DbTableNamingInfo tableInfo)
    {
        return tableInfo.GetName();
    }

    public string GetColumnName(DbTableNamingInfo tableInfo, DbColumnNamingInfo columnInfo)
    {
        return columnInfo is PropertyDbColumnNamingInfo propertyDbColumnInfo
            && propertyDbColumnInfo.PropertyInfo.PropertyType.IsClass
            && propertyDbColumnInfo.PropertyInfo.PropertyType != typeof(string)
             ? columnInfo.GetName().EnsureEndsWith("Id") : columnInfo.GetName();
    }

    public const string PrimaryKeyPrefix = "PK";

    public string GetPrimaryKeyName(DbTableNamingInfo tableInfo, IEnumerable<DbColumnNamingInfo> columnInfos)
    {
        var tableName = GetTableName(tableInfo);
        var columnNames = columnInfos.Select(columnInfo => GetColumnName(tableInfo, columnInfo)).Order();

        return $"{PrimaryKeyPrefix}_{tableName}_{string.Join(DefaultSeparator, columnNames)}";
    }

    public const string ForeignKeyPrefix = "FK";

    public string GetForeignKeyName(DbTableNamingInfo principalTableInfo, DbTableNamingInfo dependentTableInfo, IEnumerable<DbColumnNamingInfo> columnInfos)
    {
        var principalTableName = GetTableName(principalTableInfo);
        var dependentTableName = GetTableName(dependentTableInfo);
        var dependentColumnNames = columnInfos.Select(columnInfo => GetColumnName(dependentTableInfo, columnInfo)).Order();

        return $"{ForeignKeyPrefix}_{principalTableName}_{dependentTableName}_{string.Join(DefaultSeparator, dependentColumnNames)}";
    }

    public const string IndexPrefix = "IX";

    public string GetIndexName(DbTableNamingInfo tableInfo, IEnumerable<DbColumnNamingInfo> columnInfos)
    {
        var tableName = GetTableName(tableInfo);
        var columnNames = columnInfos.Select(columnInfo => GetColumnName(tableInfo, columnInfo)).Order();

        return $"{IndexPrefix}_{tableName}_{string.Join(DefaultSeparator, columnNames)}";
    }

    public const string UniqueIndexPrefix = "UX";

    public string GetUniqueIndexName(DbTableNamingInfo tableInfo, IEnumerable<DbColumnNamingInfo> columnInfos)
    {
        var tableName = GetTableName(tableInfo);
        var columnNames = columnInfos.Select(columnInfo => GetColumnName(tableInfo, columnInfo)).Order();

        return $"{UniqueIndexPrefix}_{tableName}_{string.Join(DefaultSeparator, columnNames)}";
    }

    public const string JoinTablePrefix = "J";
    public const string LeftJoinTablePrefix = "LT";
    public const string RightJoinTablePrefix = "RT";

    public string GetJoinTableName(DbTableNamingInfo leftTableInfo, DbTableNamingInfo rightTableInfo, DbColumnNamingInfo? leftCollectionInfo = null, DbColumnNamingInfo? rightCollectionInfo = null)
    {
        var leftTableName = LeftJoinTablePrefix + DefaultSeparator + GetTableName(leftTableInfo);
        if (leftCollectionInfo is not null)
        {
            leftTableName += DefaultSeparator + GetColumnName(leftTableInfo, leftCollectionInfo);
        }

        var rightTableName = RightJoinTablePrefix + DefaultSeparator + GetTableName(rightTableInfo);
        if (rightCollectionInfo is not null)
        {
            rightTableName += DefaultSeparator + GetColumnName(rightTableInfo, rightCollectionInfo);
        }

        var first = string.Compare(leftTableName, rightTableName, StringComparison.Ordinal) <= 0
                  ? leftTableName : rightTableName;

        var second = first == rightTableName ? rightTableName : rightTableName;

        return $"{JoinTablePrefix}_{first}_{second}";
    }

    public const string IdSuffix = "Id";

    public string GetLeftJoinColumnName(DbTableNamingInfo leftTableInfo, DbTableNamingInfo rightTableInfo, DbColumnNamingInfo? leftCollectionInfo = null, DbColumnNamingInfo? rightCollectionInfo = null)
    {
        var leftTableName = leftCollectionInfo is null ? GetTableName(leftTableInfo) : GetColumnName(leftTableInfo, leftCollectionInfo);
        return leftTableName.EnsureEndsWith(IdSuffix);
    }

    public string GetRightJoinColumnName(DbTableNamingInfo leftTableInfo, DbTableNamingInfo rightTableInfo, DbColumnNamingInfo? leftCollectionInfo = null, DbColumnNamingInfo? rightCollectionInfo = null)
    {
        var rightTableName = rightCollectionInfo is null ? GetTableName(rightTableInfo) : GetColumnName(rightTableInfo, rightCollectionInfo);
        return rightTableName.EnsureEndsWith(IdSuffix);
    }

    public const string CheckConstraintPrefix = "CK";

    public const string DefaultConstraintPrefix = "DF";
}
