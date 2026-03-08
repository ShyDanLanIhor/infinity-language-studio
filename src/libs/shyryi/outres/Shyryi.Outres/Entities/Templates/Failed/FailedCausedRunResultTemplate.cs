using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;

namespace Shyryi.Outres.Entities.Templates.Failed;

[OutresTemplate(TemplateType = typeof(FailedCausedRunResultTemplate<,>))]
[GenerateCtorNewUtil]
internal partial class FailedCausedRunResultTemplate<TCause, TValue> :
    FailedRunResultTemplate<TValue>,
    IRunOutcome,
    IRunCausedOutcome<TCause>,
    IRunResult<TValue>,
    IRunCausedResult<TCause, TValue>
    where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public FailedCausedRunResultTemplate() : base() { }

    public TCause Cause { get; set; } = default!;
}
