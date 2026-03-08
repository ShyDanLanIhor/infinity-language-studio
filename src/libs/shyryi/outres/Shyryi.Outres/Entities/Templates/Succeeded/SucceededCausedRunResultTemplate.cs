using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using System.Text.Json.Serialization;

namespace Shyryi.Outres.Entities.Templates.Succeeded;

[OutresTemplate(TemplateType = typeof(SucceededCausedRunResultTemplate<,>))]
[GenerateCtorNewUtil]
internal partial class SucceededCausedRunResultTemplate<TCause, TValue> :
    SucceededRunResultTemplate<TValue>,
    IRunOutcome,
    IRunCausedOutcome<TCause>,
    IRunResult<TValue>,
    IRunCausedResult<TCause, TValue>
    where TCause : Enum
{
    [IgnoreCtorNewUtil]
    [JsonConstructor]
    protected SucceededCausedRunResultTemplate() : base() { }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public SucceededCausedRunResultTemplate(TValue value) :
        base(value)
    {

    }

    public TCause Cause { get; set; } = default!;
}
