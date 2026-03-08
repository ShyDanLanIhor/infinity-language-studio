using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;

[GenerateOutresByTemplate(TemplateType = typeof(FailedRunOutcomeTemplate), GeneratedClassName = "NotFoundOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedRunResultTemplate<>), GeneratedClassName = "NotFoundOutres", GeneratedClassParentName = "NotFoundOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunOutcomeTemplate<>), GeneratedClassName = "CausedNotFoundOutres", GeneratedClassParentName = "NotFoundOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunResultTemplate<,>), GeneratedClassName = "CausedNotFoundOutres", GeneratedClassParentName = "NotFoundOutres")]
public abstract class NotFoundOutresBase
{
}
