using Dashboard.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
namespace Dashboard.Application.Validator;
[AttributeUsage(AttributeTargets.Property)]
public class RequiredIfStepAttribute : ValidationAttribute
{
    private readonly Steps _step;

    public RequiredIfStepAttribute(int step)
    {
        _step = (Steps)step;
    }

    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        // Get Step property from parent DTO
        var stepProperty = validationContext.ObjectType.GetProperty("Step", BindingFlags.Public | BindingFlags.Instance);
        if (stepProperty == null)
        {
            return new ValidationResult("Step property not found.");
        }

        var stepValue = stepProperty.GetValue(validationContext.ObjectInstance);
        if (stepValue == null)
        {
            return ValidationResult.Success;
        }

        var currentStep = (Steps)(int)stepValue;

        if (currentStep == _step)
        {
            
            if (value == null)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.MemberName} is required when Step = {_step}.");
            }

            
            if (value is string str && string.IsNullOrWhiteSpace(str))
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.MemberName} is required when Step = {_step}.");
            }

            
            if (value is System.Collections.ICollection collection && collection.Count == 0)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.MemberName} is required when Step = {_step}.");
            }

            
            var results = new List<ValidationResult>();
            var context = new ValidationContext(value);
            bool isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                value,
                context,
                results,
                validateAllProperties: true);

            if (!isValid)
            {
              
                return new ValidationResult(string.Join("; ", results.Select(r => r.ErrorMessage)));
            }
        }

        return ValidationResult.Success;
    }
}
