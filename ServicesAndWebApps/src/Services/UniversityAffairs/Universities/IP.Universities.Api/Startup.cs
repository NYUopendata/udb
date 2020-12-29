using System.Timers;
using System.ComponentModel.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IP.Universities.Domain.Repositories;
using IP.Universities.Api.Applications.Queries;
using IP.Universities.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using IP.Universities.Infrastructure.Repositories;
using IP.Universities.Api.Setup;
using Microsoft.Extensions.Options;

namespace IP.Universities.Api
{
    public class Startup
    {

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            
        }
        public StageOptions _options { get; }
        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            var stageSection = Configuration.GetSection("Stages");
            var stageOptions = stageSection.Get<StageOptions>();
            services.Configure<StageOptions>(Configuration.GetSection(StageOptions.Stage));

            CustomExtensionMethods.AddCustomDbContext(services,stageOptions);
            CustomExtensionMethods.AddCustomMvc(services);
            CustomExtensionMethods.RegisterService(services);
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "IP.Universities.Api", Version = "v1" });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env,UniversityContext context)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(
                    c =>
                    {
                        c.SwaggerEndpoint("/swagger/v1/swagger.json", "IP.Universities.Api v1");
                        c.RoutePrefix = string.Empty;
                    }
                );
                context.Database.EnsureCreated();
                // UniversityContextSeed seed = new UniversityContextSeed();
                // seed.SeedAsync(context).GetAwaiter();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }


    }

    static class CustomExtensionMethods
    {
        public static void GetAppSetting()
        {
            
        }

        public static IServiceCollection AddCustomMvc(this IServiceCollection services)
        {
            services.AddControllers()
            .AddNewtonsoftJson()
            .SetCompatibilityVersion(CompatibilityVersion.Latest);
            return services;
        }

        public static IServiceCollection AddCustomDbContext(this IServiceCollection services
        ,StageOptions stageOptions)
        {
            // var stageOptions=options.Value;
            switch(stageOptions.Action)
            {
                case "Develop":
                    services.AddDbContext<UniversityContext>(options =>
                            options.UseInMemoryDatabase(UniversityContext.DefaultSchema));
                    break;
                case "Qa":
                    break;
                case "Staging":
                    break;
                case "Production":
                services.AddEntityFrameworkSqlServer()
                        .AddDbContext<UniversityContext>(options =>
                        options.UseSqlServer(stageOptions.Profiles
                        .Where(x => x.Name == "Production")
                        .FirstOrDefault().ConnectionString));
                    break;
            }
            return services;
        }

        public static IServiceCollection RegisterService(this IServiceCollection services)
        {
            services.AddTransient<IUniversityRepository, UniversityRepository>();
            services.AddTransient<IUniversityQueries, UniversityQueries>();
            return services;
        }
    }
}
