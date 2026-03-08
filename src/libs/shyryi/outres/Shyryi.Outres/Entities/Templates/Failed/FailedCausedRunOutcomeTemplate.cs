using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Failed;

[OutresTemplate(TemplateType = typeof(FailedCausedRunOutcomeTemplate<>))]
[GenerateCtorNewUtil]
internal partial class FailedCausedRunOutcomeTemplate<TCause> :
    FailedRunOutcomeTemplate,
    IRunOutcome,
    IRunCausedOutcome<TCause>
    where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public FailedCausedRunOutcomeTemplate() : base() { }

    public TCause Cause { get; set; } = default!;
}
