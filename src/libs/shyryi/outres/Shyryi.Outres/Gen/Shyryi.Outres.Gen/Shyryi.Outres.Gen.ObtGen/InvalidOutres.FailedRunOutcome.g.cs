using Shyryi.Essentials.OutcomeResult;
using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Outres.Entities.OutresBases;
[GenerateCtorNewUtil]
public partial class InvalidOutres : InvalidOutresBase, IRunOutcome
{
    [NamedCtorNewUtil(MethodName = "Empty")]
    public InvalidOutres() : base()
    {
    }

    [NamedCtorNewUtil(MethodName = "WithMessage")]
    public InvalidOutres(string message)
    {
        this.Message = message;
    }

    public OutresStatus Status => OutresStatus.Failure;
    public string Message { get; set; } = string.Empty;
}