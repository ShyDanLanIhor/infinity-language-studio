using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class InvalidOutres<TValue> : InvalidOutres, IRunOutcome, IRunResult<TValue>
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public InvalidOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public InvalidOutres(string message) : base(message)
    {
    }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public InvalidOutres(TValue value) : base()
    {
        this.Value = value;
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public InvalidOutres(TValue value, string message) : base(message)
    {
        Value = value;
    }

    public static implicit operator InvalidOutres<TValue>(TValue value)
    {
        return new InvalidOutres<TValue>(value);
    }

    public static explicit operator TValue(InvalidOutres<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default !;
}