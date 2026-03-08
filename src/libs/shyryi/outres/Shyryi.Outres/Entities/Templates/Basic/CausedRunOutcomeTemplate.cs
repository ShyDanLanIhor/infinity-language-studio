using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Basic;

[OutresTemplate(TemplateType = typeof(CausedRunOutcomeTemplate<>))]
[GenerateCtorNewUtil]
internal partial class CausedRunOutcomeTemplate<TCause> :
    RunOutcomeTemplate,
    IRunOutcome,
    IRunCausedOutcome<TCause>
    where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public CausedRunOutcomeTemplate() : base() { }

    public TCause Cause { get; set; } = default!;
}
