using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using repository.Entity;

namespace MyStore.Tests.IntegrationTests.Infrastructure
{
    // Runs the real API in memory, pointed at the test database.
    public class MyStoreApiFactory : WebApplicationFactory<Program>
    {
        private const string TestEnvironment = "Testing";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(TestEnvironment);
            builder.ConfigureTestServices(services =>
            {
                UseTestDatabase(services);
                // Stops NLog from writing log files and emailing errors during test runs.
                services.RemoveAll<ILoggerProvider>();
            });
        }

        private static void UseTestDatabase(IServiceCollection services)
        {
            services.RemoveAll<MyStoreContext>();
            services.RemoveAll<DbContextOptions<MyStoreContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<MyStoreContext>>();
            services.AddDbContext<MyStoreContext>(options => options.UseSqlServer(TestDatabase.ConnectionString), ServiceLifetime.Transient);
        }
    }
}
