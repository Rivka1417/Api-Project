using Microsoft.EntityFrameworkCore;
using repository.Entity;

namespace MyStore.Tests.IntegrationTests.Infrastructure
{
    public static class TestDatabase
    {
        private const string ConnectionStringVariable = "MY_STORE_TEST_DB";
        // A separate database, so the tests never touch the real my_store data.
        private const string DefaultConnectionString =
            "Server=localhost;Database=my_store_test;Trusted_Connection=True;TrustServerCertificate=True";

        public static string ConnectionString { get; } =
            Environment.GetEnvironmentVariable(ConnectionStringVariable) ?? DefaultConnectionString;

        public static MyStoreContext CreateContext()
        {
            DbContextOptions<MyStoreContext> options = new DbContextOptionsBuilder<MyStoreContext>()
                .UseSqlServer(ConnectionString)
                .Options;
            return new MyStoreContext(options);
        }
    }
}
