using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using System.Text.Json.Serialization;
using Shyryi.Outres.Entities.Templates.Succeeded;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class SuccessOutres<TValue> : SuccessOutres, IRunOutcome, IRunResult<TValue>
{
    [IgnoreCtorNewUtil]
    [JsonConstructor]
    protected SuccessOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public SuccessOutres(TValue value) : base()
    {
        Value = value;
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public SuccessOutres(TValue value, string message) : base(message)
    {
        Value = value;
        Message = message;
    }

    public static implicit operator SuccessOutres<TValue>(TValue value)
    {
        return new SuccessOutres<TValue>(value);
    }

    public static explicit operator TValue(SuccessOutres<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default !;
}