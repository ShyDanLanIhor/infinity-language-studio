using System.ComponentModel.DataAnnotations;

namespace Shyryi.Shared.Base.Entities.Results;

public class DetailedValidationResult :
    ValidationResult
{
    public DetailedValidationResult(string? errorMessage) :
        base(errorMessage)
    {
    }

    public DetailedValidationResult(string? errorMessage, IEnumerable<string>? memberNames) :
        base(errorMessage, memberNames)
    {
    }

    public DetailedValidationResult(ValidationResult validationResult) :
        base(validationResult)
    {
    }

    public object? ValidatorObject { get; set; }

    public Type? ValidatorType { get; set; }
}
