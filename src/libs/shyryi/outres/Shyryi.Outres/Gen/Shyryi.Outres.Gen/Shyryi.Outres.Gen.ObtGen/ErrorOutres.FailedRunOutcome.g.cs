using Shyryi.Essentials.OutcomeResult;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class ErrorOutres : ErrorOutresBase, IRunOutcome
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public ErrorOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public ErrorOutres(string message)
    {
        this.Message = message;
    }

    public OutresStatus Status => OutresStatus.Failure;
    public string Message { get; set; } = string.Empty;
}