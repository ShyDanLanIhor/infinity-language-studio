using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class ErrorOutres<TValue> : ErrorOutres, IRunOutcome, IRunResult<TValue>
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public ErrorOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public ErrorOutres(string message) : base(message)
    {
    }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public ErrorOutres(TValue value) : base()
    {
        this.Value = value;
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public ErrorOutres(TValue value, string message) : base(message)
    {
        Value = value;
    }

    public static implicit operator ErrorOutres<TValue>(TValue value)
    {
        return new ErrorOutres<TValue>(value);
    }

    public static explicit operator TValue(ErrorOutres<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default !;
}