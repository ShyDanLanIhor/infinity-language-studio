using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class UnauthorizedOutres<TValue> : UnauthorizedOutres, IRunOutcome, IRunResult<TValue>
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public UnauthorizedOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public UnauthorizedOutres(string message) : base(message)
    {
    }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public UnauthorizedOutres(TValue value) : base()
    {
        this.Value = value;
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public UnauthorizedOutres(TValue value, string message) : base(message)
    {
        Value = value;
    }

    public static implicit operator UnauthorizedOutres<TValue>(TValue value)
    {
        return new UnauthorizedOutres<TValue>(value);
    }

    public static explicit operator TValue(UnauthorizedOutres<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default !;
}