using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Basic;

[OutresTemplate(TemplateType = typeof(CausedRunResultTemplate<,>))]
[GenerateCtorNewUtil]
internal partial class CausedRunResultTemplate<TCause, TValue> :
    RunResultTemplate<TValue>,
    IRunOutcome,
    IRunCausedOutcome<TCause>,
    IRunResult<TValue>,
    IRunCausedResult<TCause, TValue>
    where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public CausedRunResultTemplate() : base() { }

    public TCause Cause { get; set; } = default!;
}
