using Dashboard.WebApi.Filters;

namespace Dashboard.WebApi.Extensions;

public static class EndpointExtensions
{
    public static RouteHandlerBuilder WithValidation<T>(this RouteHandlerBuilder builder) where T : class
    {
        return builder.AddEndpointFilter<GlobalValidationFilter>();
    }
    
    public static RouteHandlerBuilder WithValidation(this RouteHandlerBuilder builder)
    {
        return builder.AddEndpointFilter<GlobalValidationFilter>();
    }
}
