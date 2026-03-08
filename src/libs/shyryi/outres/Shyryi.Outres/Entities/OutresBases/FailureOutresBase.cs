using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;

namespace Shyryi.Outres.Entities.OutresBases;

[GenerateOutresByTemplate(TemplateType = typeof(FailedRunOutcomeTemplate), GeneratedClassName = "FailureOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedRunResultTemplate<>), GeneratedClassName = "FailureOutres", GeneratedClassParentName = "FailureOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunOutcomeTemplate<>), GeneratedClassName = "CausedFailureOutres", GeneratedClassParentName = "FailureOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunResultTemplate<,>), GeneratedClassName = "CausedFailureOutres", GeneratedClassParentName = "FailureOutres")]
public abstract class FailureOutresBase
{
}
