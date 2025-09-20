using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Dashboard.WebApi.Filters;

public class ValidationFilter
{
    public static T ValidateModel<T>(T model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model);
        
        bool isValid = Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true);
        
        if (!isValid)
        {
            var errors = validationResults.Select(r => r.ErrorMessage).ToList();
            throw new ValidationException($"Validation failed: {string.Join("; ", errors)}");
        }

        return model;
    }
}
