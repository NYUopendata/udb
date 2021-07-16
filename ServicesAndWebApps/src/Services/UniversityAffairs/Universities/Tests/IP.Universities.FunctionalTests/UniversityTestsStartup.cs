using System;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using IP.Universities.Api;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using IP.Universities.Infrastructure;

namespace Tests.IP.Universities.Unittests
{
    public class UniversityTestsStartup<TStartup>
    :WebApplicationFactory<TStartup> where TStartup: class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var descriptor=services.SingleOrDefault(
                    d => d.ServiceType ==
                        typeof(DbContextOptions<UniversityContext>));
                services.Remove(descriptor);
                services.AddDbContext<UniversityContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting");
                });
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<UniversityContext>();
                    var logger = scopedServices.GetRequiredService<ILogger<UniversityTestsStartup<TStartup>>>();

                    db.Database.EnsureCreated();
                    try
                    {
                        UniversityContextSeed seed = new UniversityContextSeed();
                        seed.SeedAsync(db).GetAwaiter();
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "An error occurred seeding the " +
                            "database with test messages. Error: {Message}", ex.Message);
                    }
                }
            });
            base.ConfigureWebHost(builder);
        }
    }
}