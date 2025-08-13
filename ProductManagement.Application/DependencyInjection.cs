using Microsoft.Extensions.DependencyInjection;
using ProductManagement.Application.Interfaces;
using ProductManagement.Application.MappingProfiles;
using ProductManagement.Application.Services;
using System.Reflection;


namespace ProductManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(DependencyInjection).Assembly);
            services.AddScoped<IServiceProviderService, ServiceProviderService>();
            services.AddScoped<IProductService, ProductService>();
            return services;
        }
    }
}
