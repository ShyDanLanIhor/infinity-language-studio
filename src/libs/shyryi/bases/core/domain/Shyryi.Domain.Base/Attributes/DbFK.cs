using Shyryi.Domain.Base.Enums;

namespace Shyryi.Domain.Base.Attributes;

public static class DbFK
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    private class O2OAttribute<TTarget> :
        O2OAttribute
    {
        public override Type TargetType => typeof(TTarget);
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class O2OAttribute :
        Attribute
    {
        public DbFKType Type => DbFKType.OneToOne;

        public virtual Type? TargetType => null;

        public string? InversePropertyName { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    private class M2OAttribute<TTarget> :
    O2MAttribute
    {
        public override Type TargetType => typeof(TTarget);
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class M2OAttribute :
        BaseAttribute
    {
        public override DbFKType Type => DbFKType.ManyToOne;

        public override Type? TargetType => null;

        public override string? InversePropertyName { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    private class O2MAttribute<TTarget> :
        O2MAttribute
    {
        public override Type TargetType => typeof(TTarget);
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class O2MAttribute :
        BaseAttribute
    {
        public override DbFKType Type => DbFKType.OneToMany;

        public override Type? TargetType => null;

        public override string? InversePropertyName { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    private class M2MAttribute<TTarget> :
        M2MAttribute
    {
        public override Type TargetType => typeof(TTarget);
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class M2MAttribute :
        BaseAttribute
    {
        public override DbFKType Type => DbFKType.ManyToMany;

        public override Type? TargetType => null;

        public override string? InversePropertyName { get; set; }
    }

    public abstract class BaseAttribute :
        Attribute
    {
        public abstract DbFKType Type { get; }
        public abstract Type? TargetType { get; }
        public abstract string? InversePropertyName { get; set; }
    }
}
