using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class FailureOutres : FailureOutresBase, IRunOutcome
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public FailureOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public FailureOutres(string message)
    {
        this.Message = message;
    }

    public OutcomeState State => OutcomeState.Failure;
    public string Message { get; set; } = string.Empty;
}