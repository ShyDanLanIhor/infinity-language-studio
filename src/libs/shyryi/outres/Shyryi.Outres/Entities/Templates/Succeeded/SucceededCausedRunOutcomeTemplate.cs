using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using System.Text.Json.Serialization;

namespace Shyryi.Outres.Entities.Templates.Succeeded;

[OutresTemplate(TemplateType = typeof(SucceededCausedRunOutcomeTemplate<>))]
[GenerateCtorNewUtil]
internal partial class SucceededCausedRunOutcomeTemplate<TCause> :
    SucceededRunOutcomeTemplate,
    IRunOutcome,
    IRunCausedOutcome<TCause>
    where TCause : Enum
{
    [IgnoreCtorNewUtil]
    [JsonConstructor]
    protected SucceededCausedRunOutcomeTemplate() : base() { }

    public TCause Cause { get; set; } = default!;
}
