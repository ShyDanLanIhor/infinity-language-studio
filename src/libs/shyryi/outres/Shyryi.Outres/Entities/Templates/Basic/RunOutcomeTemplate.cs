using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Basic;

[OutresTemplate(TemplateType = typeof(RunOutcomeTemplate))]
[GenerateCtorNewUtil]
internal partial class RunOutcomeTemplate :
    IRunOutcome
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public RunOutcomeTemplate() { }

    [NamedCtorNewUtil(MethodName = "WithStatus")]
    public RunOutcomeTemplate(OutcomeState status)
    {
        this.State = status;
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public RunOutcomeTemplate(string message)
    {
        this.State = OutcomeState.Failure;
        this.Message = message;
    }

    [NamedCtorNewUtil(MethodName = "With")]
    public RunOutcomeTemplate(OutcomeState status, string message)
    {
        this.State = status;
        this.Message = message;
    }

    public OutcomeState State { get; set; }

    public string Message { get; set; } = string.Empty;
}
