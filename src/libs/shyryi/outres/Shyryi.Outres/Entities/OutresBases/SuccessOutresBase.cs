using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Succeeded;

namespace Shyryi.Outres.Entities.OutresBases;

[GenerateOutresByTemplate(TemplateType = typeof(SucceededRunOutcomeTemplate), GeneratedClassName = "SuccessOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(SucceededRunResultTemplate<>), GeneratedClassName = "SuccessOutres", GeneratedClassParentName = "SuccessOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(SucceededCausedRunOutcomeTemplate<>), GeneratedClassName = "CausedSuccessOutres", GeneratedClassParentName = "SuccessOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(SucceededCausedRunResultTemplate<,>), GeneratedClassName = "CausedSuccessOutres", GeneratedClassParentName = "SuccessOutres")]
public abstract class SuccessOutresBase
{
}
