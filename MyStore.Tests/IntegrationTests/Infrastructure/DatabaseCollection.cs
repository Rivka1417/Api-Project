namespace MyStore.Tests.IntegrationTests.Infrastructure
{
    // All tests that use the test database run in this collection: one shared database, one test at a time.
    [CollectionDefinition(Name)]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>, ICollectionFixture<MyStoreApiFactory>
    {
        public const string Name = "Database";
    }
}
