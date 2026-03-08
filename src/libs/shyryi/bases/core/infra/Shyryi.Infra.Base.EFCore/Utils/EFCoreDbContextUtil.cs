using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Shyryi.Domain.Base.Attributes;
using Shyryi.Essentials.Utils;
using Shyryi.Infra.Base.IData;
using System.Reflection;

namespace Shyryi.Infra.Base.EFCore.Utils;

public static class EFCoreDbContextUtil
{
    public static void ConfigureModel(ModelBuilder modelBuilder, IDbSchemaNaming dbSchemaNaming)
    {
        var entities = modelBuilder.Model.GetEntityTypes();

        foreach (var entity in entities)
        {
            entity.UseDefaultSettings(dbSchemaNaming);
        }
    }

    //public static void ConfigureRelationships(ModelBuilder modelBuilder)
    //{
    //    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
    //    {
    //        var clrType = entityType.ClrType;
    //        var modelEntityType = modelBuilder.Entity(clrType);

    //        foreach (var property in clrType.GetProperties())
    //        {
    //            if (property.PropertyType.IsClass && !typeof(string).IsAssignableFrom(property.PropertyType))
    //            {
    //                var fkAttrs = property.GetCustomAttributes<DbFK.BaseAttribute>();
    //                foreach (var fkAttr in fkAttrs)
    //                {
    //                    if (fkAttr.Type.IsHasOne())
    //                    {
    //                        var targetType = fkAttr.TargetType ?? property.PropertyType;
    //                        var refNav = modelEntityType.HasOne(targetType, property.Name);

    //                        if (fkAttr.Type.IsWithOne())
    //                        {
    //                            refNav.WithOne(fkAttr.InversePropertyName)
    //                                  .HasForeignKey(clrType, property.Name);
    //                        }
    //                        else if (fkAttr.Type.IsWithMany())
    //                        {
    //                            refNav.WithMany(fkAttr.InversePropertyName)
    //                                  .HasForeignKey(property.Name);
    //                        }
    //                        else
    //                        {
    //                            throw new InvalidOperationException($"Unsupported DbFK type '{fkAttr.Type}' on property '{property.Name}' of '{clrType.FullName}'.");
    //                        }
    //                    }
    //                    else if (fkAttr.Type.IsHasMany())
    //                    {
    //                        var targetType = fkAttr.TargetType;
    //                        if (typeof(IEnumerable).IsAssignableFrom(property.PropertyType))
    //                        {
    //                            targetType = property.PropertyType.GetGenericArguments().First();
    //                        }
    //                        if (targetType is null) throw new InvalidOperationException($"Cannot determine target type for collection navigation on property '{property.Name}' of '{clrType.FullName}'.");

    //                        var collectionNav = modelEntityType.HasMany(targetType, property.Name);

    //                        if (fkAttr.Type.IsWithOne())
    //                        {
    //                            collectionNav.WithOne(fkAttr.InversePropertyName)
    //                                         .HasForeignKey(property.Name);
    //                        }
    //                        else if (fkAttr.Type.IsWithMany())
    //                        {
    //                            collectionNav.WithMany(fkAttr.InversePropertyName)
    //                                         .UsingEntity(typeof(Dictionary<string, object>));
    //                        }
    //                        else
    //                        {
    //                            throw new InvalidOperationException($"Unsupported DbFK type '{fkAttr.Type}' on property '{property.Name}' of '{clrType.FullName}'.");
    //                        }
    //                    }
    //                    else
    //                    {
    //                        throw new InvalidOperationException($"Unsupported DbFK type '{fkAttr.Type}' on property '{property.Name}' of '{clrType.FullName}'.");
    //                    }
    //                }
    //            }
    //        }
    //    }
    //}

    private static bool IsManyToManyJoinTable(IMutableEntityType entityType)
    {
        return entityType.ClrType == typeof(Dictionary<string, object>)
            && entityType.GetForeignKeys().Count() == 2
            && !entityType.GetNavigations().Any();
    }

    private static void UseDefaultSettings(this IMutableEntityType mutableEntityType, IDbSchemaNaming dbSchemaNaming)
    {
        if (mutableEntityType.IsOwned())
        {
            ConfigureOwnedEntity(mutableEntityType, dbSchemaNaming);
            return;
        }

        if (IsManyToManyJoinTable(mutableEntityType))
        {
            ConfigureJoinTable(mutableEntityType, dbSchemaNaming);
            return;
        }

        ConfigureRegularEntity(mutableEntityType, dbSchemaNaming);
    }


    private static DbTableNamingInfo GetTableNamingInfo(IMutableEntityType mutableEntityType)
    {
        return new TypeDbTableNamingInfo(mutableEntityType.ClrType);
    }

    private static DbColumnNamingInfo GetColumnNamingInfo(IMutableProperty property)
    {
        return property.PropertyInfo is not null
             ? new PropertyDbColumnNamingInfo(property.PropertyInfo)
             : new StringDbColumnNamingInfo(property.Name);
    }

    private static void ConfigureOwnedEntity(IMutableEntityType ownedType, IDbSchemaNaming dbSchemaNaming)
    {
        var ownerType = ownedType.FindOwnership()?.PrincipalEntityType;
        if (ownerType is null) return;

        var ownerTableInfo = GetTableNamingInfo(ownerType);

        foreach (var property in ownedType.GetProperties())
        {
            var columnInfo = GetColumnNamingInfo(property);
            var columnName = dbSchemaNaming.GetColumnName(ownerTableInfo, columnInfo);
            property.SetColumnName(columnName);
        }
    }

    private static (DbColumnNamingInfo left, DbColumnNamingInfo right) GetManyToManyColumnInfos(
        IMutableSkipNavigation leftNav,
        IMutableSkipNavigation rightNav)
    {
        DbColumnNamingInfo? leftColumn = null;
        DbColumnNamingInfo? rightColumn = null;

        void SetColumnInfos(IMutableSkipNavigation nav, ref DbColumnNamingInfo? main, ref DbColumnNamingInfo? inverse)
        {
            if (nav.PropertyInfo is null) return;

            var attr = nav.PropertyInfo.GetCustomAttribute<DbFK.M2MAttribute>();

            main ??= new PropertyDbColumnNamingInfo(nav.PropertyInfo);

            if (attr?.InversePropertyName is not null)
            {
                if (inverse is not null && inverse.GetName() != attr.InversePropertyName)
                {
                    throw new InvalidOperationException(
                        $"Conflict in inverse join column name for navigation '{nav.Name}'. " +
                        $"Multiple specifications for inverse join column: '{inverse.GetName()}' vs '{attr.InversePropertyName}'.");
                }
                inverse ??= new StringDbColumnNamingInfo(attr.InversePropertyName);
            }
        }

        SetColumnInfos(leftNav, ref leftColumn, ref rightColumn);
        SetColumnInfos(rightNav, ref rightColumn, ref leftColumn);

        return (leftColumn!, rightColumn!);
    }




    private static void ConfigureJoinTable(IMutableEntityType joinType, IDbSchemaNaming dbSchemaNaming)
    {
        var fks = joinType.GetForeignKeys().ToArray();
        if (fks.Length != 2) return;

        var ordered = fks.OrderBy(fk => fk.PrincipalEntityType.ClrType.FullName).ToArray();

        var leftTableInfo = GetTableNamingInfo(ordered[0].PrincipalEntityType);
        var rightTableInfo = GetTableNamingInfo(ordered[1].PrincipalEntityType);

        var leftNavigation = ordered[0].GetReferencingSkipNavigations().Single();
        var rightNavigation = ordered[1].GetReferencingSkipNavigations().Single();

        var (leftColumnInfo, rightColumnInfo) = GetManyToManyColumnInfos(leftNavigation, rightNavigation);

        var joinTableName = dbSchemaNaming.GetJoinTableName(leftTableInfo, rightTableInfo, leftColumnInfo, rightColumnInfo);

        var joinTableInfo = new StringDbTableNamingInfo(joinTableName);
        joinType.SetTableName(joinTableName);

        foreach (var fk in ordered)
        {
            var principalTableInfo = GetTableNamingInfo(fk.PrincipalEntityType);
            var declaringTableInfo = GetTableNamingInfo(fk.DeclaringEntityType);
            var isLeft = principalTableInfo == leftTableInfo;

            foreach (var prop in fk.Properties)
            {
                var columnName = isLeft ? dbSchemaNaming.GetLeftJoinColumnName(leftTableInfo, rightTableInfo, leftColumnInfo, rightColumnInfo)
                                        : dbSchemaNaming.GetRightJoinColumnName(leftTableInfo, rightTableInfo, leftColumnInfo, rightColumnInfo);

                prop.SetColumnName(columnName);
            }

            var columnInfos = fk.Properties.Select(GetColumnNamingInfo);

            var fkName = dbSchemaNaming.GetForeignKeyName(principalTableInfo, declaringTableInfo, columnInfos);
            fk.SetConstraintName(fkName);
        }

        var pk = joinType.FindPrimaryKey();
        if (pk != null)
        {
            var pkName = dbSchemaNaming.GetPrimaryKeyName(joinTableInfo, new[] { leftColumnInfo, rightColumnInfo }.ToNotNull());
            pk.SetName(pkName);
        }
    }

    private static void ConfigureRegularEntity(this IMutableEntityType mutableEntityType, IDbSchemaNaming dbSchemaNaming)
    {
        var tableInfo = GetTableNamingInfo(mutableEntityType);
        var isInsideRootTable = false;

        if (mutableEntityType.BaseType is null)
        {
            var tableName = dbSchemaNaming.GetTableName(tableInfo);
            mutableEntityType.SetTableName(tableName);
        }
        else
        {
            var rootType = mutableEntityType.GetRootType();
            isInsideRootTable = rootType.GetTableName() == mutableEntityType.GetTableName();
        }

        var properties = mutableEntityType.GetProperties();
        foreach (var property in properties)
        {
            var columnInfo = GetColumnNamingInfo(property);
            if (columnInfo is not null)
            {
                var columnName = dbSchemaNaming.GetColumnName(tableInfo, columnInfo);
                property.SetColumnName(columnName);
            }
        }

        if (!isInsideRootTable)
        {
            var primaryKey = mutableEntityType.FindPrimaryKey();
            if (primaryKey is not null)
            {
                var columnInfos = primaryKey.Properties.Select(GetColumnNamingInfo);
                var pkName = dbSchemaNaming.GetPrimaryKeyName(tableInfo, columnInfos);

                primaryKey.SetName(pkName);
            }
        }

        var foreignKeys = mutableEntityType.GetForeignKeys();
        foreach (var foreignKey in foreignKeys)
        {
            var principalTableInfo = GetTableNamingInfo(foreignKey.PrincipalEntityType);
            var declaringTableInfo = GetTableNamingInfo(foreignKey.DeclaringEntityType);
            var declaringTableColumnInfos = foreignKey.Properties.Select(GetColumnNamingInfo);

            var fkName = dbSchemaNaming.GetForeignKeyName(principalTableInfo, declaringTableInfo, declaringTableColumnInfos);

            foreignKey.SetConstraintName(fkName);
        }

        var indexes = mutableEntityType.GetIndexes();
        foreach (var index in indexes)
        {
            var columnInfos = index.Properties.Select(GetColumnNamingInfo);

            var indexName = index.IsUnique
                          ? dbSchemaNaming.GetUniqueIndexName(tableInfo, columnInfos)
                          : dbSchemaNaming.GetIndexName(tableInfo, columnInfos);
            index.SetDatabaseName(indexName);
        }
    }
}
