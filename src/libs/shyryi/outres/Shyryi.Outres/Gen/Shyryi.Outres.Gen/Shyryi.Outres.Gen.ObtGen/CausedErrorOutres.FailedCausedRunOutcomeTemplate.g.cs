using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class CausedErrorOutres<TCause> : ErrorOutres, IRunOutcome, IRunCausedOutcome<TCause> where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public CausedErrorOutres() : base()
    {
    }

    public TCause Cause { get; set; } = default !;
}