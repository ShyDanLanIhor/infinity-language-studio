using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class NotFoundOutres<TValue> : NotFoundOutres, IRunOutcome, IRunResult<TValue>
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public NotFoundOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public NotFoundOutres(string message) : base(message)
    {
    }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public NotFoundOutres(TValue value) : base()
    {
        this.Value = value;
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public NotFoundOutres(TValue value, string message) : base(message)
    {
        Value = value;
    }

    public static implicit operator NotFoundOutres<TValue>(TValue value)
    {
        return new NotFoundOutres<TValue>(value);
    }

    public static explicit operator TValue(NotFoundOutres<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default !;
}