using Dashboard.Application.Interfaces;
using Dashboard.Infrastructure.Helper;
using Dashboard.Infrastructure.Repository;
using Dashboard.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Dashboard.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IAgreementService, AgreementService>();
            services.AddScoped<ILookupService, LookupService>();
            services.AddScoped<IAttachmentService, AttachmentService>();

            services.AddSingleton<LookupRegistry>();
            return services;
        }
    }
}
