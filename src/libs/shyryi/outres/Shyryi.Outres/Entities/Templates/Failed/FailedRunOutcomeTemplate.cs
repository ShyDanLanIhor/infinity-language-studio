using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Failed;

[OutresTemplate(TemplateType = typeof(FailedRunOutcomeTemplate))]
[GenerateCtorNewUtil]
internal partial class FailedRunOutcomeTemplate :
    IRunOutcome
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public FailedRunOutcomeTemplate() : base() { }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public FailedRunOutcomeTemplate(string message)
    {
        this.Message = message;
    }

    public OutcomeState State => OutcomeState.Failure;

    public string Message { get; set; } = string.Empty;
}
