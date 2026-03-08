using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using System.Text.Json.Serialization;
using Shyryi.Outres.Entities.Templates.Succeeded;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class CausedSuccessOutres<TCause> : SuccessOutres, IRunOutcome, IRunCausedOutcome<TCause> where TCause : Enum
{
    [IgnoreCtorNewUtil]
    [JsonConstructor]
    protected CausedSuccessOutres() : base()
    {
    }

    public TCause Cause { get; set; } = default !;
}