using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class CausedInvalidOutres<TCause> : InvalidOutres, IRunOutcome, IRunCausedOutcome<TCause> where TCause : Enum
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public CausedInvalidOutres() : base()
    {
    }

    public TCause Cause { get; set; } = default !;
}