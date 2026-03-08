using Shyryi.Outres.Attributes;
using Shyryi.Outres.Entities.Templates.Failed;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Outres.Entities.OutresBases;

[GenerateOutresByTemplate(TemplateType = typeof(FailedRunOutcomeTemplate), GeneratedClassName = "InvalidOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedRunResultTemplate<>), GeneratedClassName = "InvalidOutres", GeneratedClassParentName = "InvalidOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunOutcomeTemplate<>), GeneratedClassName = "CausedInvalidOutres", GeneratedClassParentName = "InvalidOutres")]
[GenerateOutresByTemplate(TemplateType = typeof(FailedCausedRunResultTemplate<,>), GeneratedClassName = "CausedInvalidOutres", GeneratedClassParentName = "InvalidOutres")]
public abstract class InvalidOutresBase
{
    public List<ValidationResult> ValidationResults { get; set; } = new List<ValidationResult>();
}
