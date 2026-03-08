using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Succeeded;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class SuccessOutres : SuccessOutresBase, IRunOutcome
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public SuccessOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public SuccessOutres(string message)
    {
        this.Message = message;
    }

    public OutcomeState State => OutcomeState.Success;
    public string Message { get; set; } = string.Empty;
}