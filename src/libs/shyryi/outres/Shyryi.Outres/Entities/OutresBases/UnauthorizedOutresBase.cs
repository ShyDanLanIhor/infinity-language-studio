using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;

[GenerateOutresByTemplate(TemplateType = typeof(FailedRunOutcomeTemplate), GeneratedClassName = "UnauthorizedOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedRunResultTemplate<>), GeneratedClassName = "UnauthorizedOutres", GeneratedClassParentName = "UnauthorizedOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunOutcomeTemplate<>), GeneratedClassName = "CausedUnauthorizedOutres", GeneratedClassParentName = "UnauthorizedOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunResultTemplate<,>), GeneratedClassName = "CausedUnauthorizedOutres", GeneratedClassParentName = "UnauthorizedOutres")]
public abstract class UnauthorizedOutresBase
{
}
