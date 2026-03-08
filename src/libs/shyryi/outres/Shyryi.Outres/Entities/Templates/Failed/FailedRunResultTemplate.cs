using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Failed;

[OutresTemplate(TemplateType = typeof(FailedRunResultTemplate<>))]
[GenerateCtorNewUtil]
internal partial class FailedRunResultTemplate<TValue> :
    FailedRunOutcomeTemplate,
    IRunOutcome,
    IRunResult<TValue>
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public FailedRunResultTemplate() : base() { }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public FailedRunResultTemplate(string message) : base(message) { }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public FailedRunResultTemplate(TValue value) :
        base()
    {
        this.Value = value;
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public FailedRunResultTemplate(TValue value, string message) :
        base(message)
    {
        Value = value;
    }

    public static implicit operator FailedRunResultTemplate<TValue>(TValue value)
    {
        return new FailedRunResultTemplate<TValue>(value);
    }

    public static explicit operator TValue(FailedRunResultTemplate<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default!;
}
