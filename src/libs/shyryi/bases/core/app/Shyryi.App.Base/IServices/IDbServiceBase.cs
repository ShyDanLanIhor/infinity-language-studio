using Shyryi.Shared.Base.IData;

namespace Shyryi.App.Base.IServices;

public interface IDbServiceBase<TContext>
    where TContext : IDbDataContext
{
    protected TContext DbDataContext { get; }

    public Func<Type, object?> ServiceProvider => type =>
    {
        if (type == typeof(TContext)) return DbDataContext;

        return null;
    };
}
