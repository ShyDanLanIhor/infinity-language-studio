using System.Linq.Expressions;

namespace Shyryi.Essentials.Interfaces;

public interface IConfigurableMapper<TResult>
{
    public IMemberState<TMember> Property<TMember>(Expression<Func<TResult, TMember>> expression);

    public IMemberState<TMember> Field<TMember>(Expression<Func<TResult, TMember>> expression);

    public IMemberState<TMember> Member<TMember>(Expression<Func<TResult, TMember>> expression);

    public TResult Map<TOther>(TOther other)
        where TOther : new();

    public bool UseAutoMapping { get; set; }

    public interface IMemberState<TMember>
    {
        public void Set<TOther>(Func<TOther, TMember> expression);

        public bool CheckAutoMapped<TOther>();

        public void Ignore<TOther>();
    }
}