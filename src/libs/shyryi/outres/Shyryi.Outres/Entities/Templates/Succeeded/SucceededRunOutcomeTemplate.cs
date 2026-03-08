using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Succeeded;

[OutresTemplate(TemplateType = typeof(SucceededRunOutcomeTemplate))]
[GenerateCtorNewUtil]
internal partial class SucceededRunOutcomeTemplate :
    IRunOutcome
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public SucceededRunOutcomeTemplate() : base() { }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public SucceededRunOutcomeTemplate(string message)
    {
        this.Message = message;
    }

    public OutcomeState State => OutcomeState.Success;

    public string Message { get; set; } = string.Empty;
}
