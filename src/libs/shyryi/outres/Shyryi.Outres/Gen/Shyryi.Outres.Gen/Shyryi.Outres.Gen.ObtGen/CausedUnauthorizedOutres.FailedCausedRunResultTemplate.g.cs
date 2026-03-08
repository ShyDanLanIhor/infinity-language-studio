using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class CausedUnauthorizedOutres<TCause, TValue> : UnauthorizedOutres<TValue>, IRunOutcome, IRunCausedOutcome<TCause>, IRunResult<TValue>, IRunCausedResult<TCause, TValue> where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public CausedUnauthorizedOutres() : base()
    {
    }

    public TCause Cause { get; set; } = default !;
}