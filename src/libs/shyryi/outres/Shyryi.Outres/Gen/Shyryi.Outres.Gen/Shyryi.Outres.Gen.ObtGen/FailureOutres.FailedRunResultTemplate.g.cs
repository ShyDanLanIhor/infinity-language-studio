using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class FailureOutres<TValue> : FailureOutres, IRunOutcome, IRunResult<TValue>
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public FailureOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public FailureOutres(string message) : base(message)
    {
    }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public FailureOutres(TValue value) : base()
    {
        this.Value = value;
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public FailureOutres(TValue value, string message) : base(message)
    {
        Value = value;
    }

    public static implicit operator FailureOutres<TValue>(TValue value)
    {
        return new FailureOutres<TValue>(value);
    }

    public static explicit operator TValue(FailureOutres<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default !;
}