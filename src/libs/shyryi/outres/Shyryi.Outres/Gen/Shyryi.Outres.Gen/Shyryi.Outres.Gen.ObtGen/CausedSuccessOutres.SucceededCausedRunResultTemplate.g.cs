using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using System.Text.Json.Serialization;
using Shyryi.Outres.Entities.Templates.Succeeded;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class CausedSuccessOutres<TCause, TValue> : SuccessOutres<TValue>, IRunOutcome, IRunCausedOutcome<TCause>, IRunResult<TValue>, IRunCausedResult<TCause, TValue> where TCause : Enum
{
    [IgnoreCtorNewUtil]
    [JsonConstructor]
    protected CausedSuccessOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithValue")]
    public CausedSuccessOutres(TValue value) : base(value)
    {
    }

    public TCause Cause { get; set; } = default !;
}