using Shyryi.Domain.Base.Enums;

namespace Shyryi.Domain.Base.Utils;

public static class DbFKUtil
{
    public static readonly DbFKType[] HasOneTypes = new[] { DbFKType.OneToOne, DbFKType.OneToMany };

    public static readonly DbFKType[] HasManyTypes = new[] { DbFKType.ManyToOne, DbFKType.ManyToMany };

    public static readonly DbFKType[] WithOneTypes = new[] { DbFKType.OneToOne, DbFKType.ManyToOne };

    public static readonly DbFKType[] WithManyTypes = new[] { DbFKType.OneToMany, DbFKType.ManyToMany };

    public static bool IsHasOne(this DbFKType type) => HasOneTypes.Contains(type);

    public static bool IsHasMany(this DbFKType type) => HasManyTypes.Contains(type);

    public static bool IsWithOne(this DbFKType type) => WithOneTypes.Contains(type);

    public static bool IsWithMany(this DbFKType type) => WithManyTypes.Contains(type);
}
