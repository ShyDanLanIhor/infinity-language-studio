using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using System.Text.Json.Serialization;

namespace Shyryi.Outres.Entities.Templates.Succeeded;

[OutresTemplate(TemplateType = typeof(SucceededRunResultTemplate<>))]
[GenerateCtorNewUtil]
internal partial class SucceededRunResultTemplate<TValue> :
    SucceededRunOutcomeTemplate,
    IRunOutcome,
    IRunResult<TValue>
{
    [IgnoreCtorNewUtil]
    [JsonConstructor]
    protected SucceededRunResultTemplate() : base() { }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public SucceededRunResultTemplate(TValue value) :
        base()
    {
        Value = value;
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public SucceededRunResultTemplate(TValue value, string message) :
        base(message)
    {
        Value = value;
        Message = message;
    }

    public static implicit operator SucceededRunResultTemplate<TValue>(TValue value)
    {
        return new SucceededRunResultTemplate<TValue>(value);
    }

    public static explicit operator TValue(SucceededRunResultTemplate<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default!;
}
