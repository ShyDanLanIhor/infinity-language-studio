using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Basic;

[OutresTemplate(TemplateType = typeof(RunResultTemplate<>))]
[GenerateCtorNewUtil]
internal partial class RunResultTemplate<TValue> :
    RunOutcomeTemplate,
    IRunOutcome,
    IRunResult<TValue>
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public RunResultTemplate()
    {
        State = OutcomeState.Failure;
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public RunResultTemplate(string message) : base(message) { }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public RunResultTemplate(TValue value) :
        base()
    {
        this.Value = value;

        if (value is not null)
        {
            base.State = OutcomeState.Success;
        }
        else
        {
            base.State = OutcomeState.Failure;
        }
    }

    [NamedCtorNewUtil(MethodName = "WithMessagedValue")]
    public RunResultTemplate(TValue value, string message) :
        this(value)
    {
        base.Message = message;
    }

    [NamedCtorNewUtil(MethodName = "With")]
    public RunResultTemplate(OutcomeState status, TValue value, string message) :
        base(status, message)
    {
        this.Value = value;
    }

    public static implicit operator RunResultTemplate<TValue>(TValue value)
    {
        return new RunResultTemplate<TValue>(value);
    }

    public static explicit operator TValue(RunResultTemplate<TValue> result)
    {
        return result.Value;
    }

    public TValue Value { get; set; } = default!;
}
