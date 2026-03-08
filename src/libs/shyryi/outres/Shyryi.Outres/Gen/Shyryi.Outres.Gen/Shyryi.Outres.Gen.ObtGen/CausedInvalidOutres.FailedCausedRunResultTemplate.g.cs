using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class CausedInvalidOutres<TCause, TValue> : InvalidOutres<TValue>, IRunOutcome, IRunCausedOutcome<TCause>, IRunResult<TValue>, IRunCausedResult<TCause, TValue> where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public CausedInvalidOutres() : base()
    {
    }

    public TCause Cause { get; set; } = default !;
}