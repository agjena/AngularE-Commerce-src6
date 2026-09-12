using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
//using Microsoft.OpenApi.Models;
using Microsoft.OpenApi;
//using Microsoft.AspNetCore.OpenApi;
using API.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;
using API.Core.Interfaces;
using API.Infrastructure.Implements;
using System;
using Microsoft.Extensions.Logging;
using API.Helpers;
using API.Middleware;
using API.Extensions;

namespace API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddOpenApi();
            services.AddApplicationServices(Configuration);
            
            //services.AddAutoMapper(typeof(MappingProfiles));  // Old. No longer supported
            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfiles>());
            //services.AddAutoMapper(cfg =>
            //{
            //    cfg.AddMaps(typeof(MappingProfiles).Assembly);
            //});

            services.AddTransient<ProductUrlResolver>();

            services.AddControllers();
            services.AddOpenApi(); // Add Swagger Documentation

            services.AddDbContext<StoreContext>(options => options
                                                        .UseSqlServer(Configuration.GetConnectionString("DefaultConnection"))
                                                        .EnableSensitiveDataLogging()
                                                        .LogTo(Console.WriteLine, LogLevel.Information));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //if (env.IsDevelopment())
            //{
            //    //app.UseDeveloperExceptionPage();                
            //}
            app.UseOpenApi(); // Use Swagger Documentation

            app.UseMiddleware<ExceptionMiddleware>();
            app.UseStatusCodePagesWithReExecute("/Error/{0}");

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
