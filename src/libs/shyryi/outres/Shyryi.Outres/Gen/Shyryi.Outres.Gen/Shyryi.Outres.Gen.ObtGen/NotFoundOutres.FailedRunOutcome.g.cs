using Shyryi.Essentials.OutcomeResult;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class NotFoundOutres : NotFoundOutresBase, IRunOutcome
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public NotFoundOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public NotFoundOutres(string message)
    {
        this.Message = message;
    }

    public OutresStatus Status => OutresStatus.Failure;
    public string Message { get; set; } = string.Empty;
}