using Shyryi.Essentials.OutcomeResult;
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

    public OutresStatus Status => OutresStatus.Success;
    public string Message { get; set; } = string.Empty;
}