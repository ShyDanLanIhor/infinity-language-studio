using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;

[GenerateOutresByTemplate(TemplateType = typeof(FailedRunOutcomeTemplate), GeneratedClassName = "ErrorOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedRunResultTemplate<>), GeneratedClassName = "ErrorOutres", GeneratedClassParentName = "ErrorOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunOutcomeTemplate<>), GeneratedClassName = "CausedErrorOutres", GeneratedClassParentName = "ErrorOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunResultTemplate<,>), GeneratedClassName = "CausedErrorOutres", GeneratedClassParentName = "ErrorOutres")]
public abstract class ErrorOutresBase
{
    public Exception Exception { get; set; } = null!;
}