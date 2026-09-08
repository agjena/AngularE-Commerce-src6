using API.Core.Interfaces;
using API.Infrastructure.Implements;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            
            //services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfiles>());
            //services.AddTransient<ProductUrlResolver>();
            //services.AddDbContext<StoreContext>(options => options
            //                                            .UseSqlServer(config.GetConnectionString("DefaultConnection"))
            //                                            .EnableSensitiveDataLogging()
            //                                            .LogTo(Console.WriteLine, LogLevel.Information));
            return services;
        }
    }
}
