using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Dashboard.WebApi.Filters;

public class GlobalValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        // Find all parameters that are not null
        var parameters = context.Arguments
            .Where(arg => arg != null)
            .ToList();

        foreach (var parameter in parameters)
        {
            // Skip primitive types and strings
            if (parameter is string || parameter.GetType().IsPrimitive)
                continue;

            // Check if the parameter has validation attributes or properties with validation attributes
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(parameter);
            
            bool isValid = Validator.TryValidateObject(parameter, validationContext, validationResults, validateAllProperties: true);
            
            if (!isValid)
            {
                var errors = validationResults.Select(r => r.ErrorMessage ?? "Validation error").ToList();
                return Results.BadRequest(new { 
                    message = "Validation failed", 
                    errors = errors 
                });
            }
        }

        return await next(context);
    }
}
