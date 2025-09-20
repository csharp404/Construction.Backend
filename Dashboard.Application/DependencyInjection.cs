
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using System.Reflection;

namespace Dashboard.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Add MediatR
            services.AddMediatR(cfg => {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });
            
            // Add AutoMapper if needed
            // services.AddAutoMapper(Assembly.GetExecutingAssembly());
            
            // services.AddTransient<IUserService, UserService>();
            return services;
        }
    }
}
