using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class CausedNotFoundOutres<TCause, TValue> : NotFoundOutres<TValue>, IRunOutcome, IRunCausedOutcome<TCause>, IRunResult<TValue>, IRunCausedResult<TCause, TValue> where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public CausedNotFoundOutres() : base()
    {
    }

    public TCause Cause { get; set; } = default !;
}