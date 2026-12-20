using Entity;
using repository.Entity;

namespace MyStore.Tests.IntegrationTests.Infrastructure
{
    // Creates a fresh test database (tables built from MyStoreContext) before the tests and deletes it after.
    public class DatabaseFixture : IDisposable
    {
        public const string SeededCategoryName = "Books";
        public static readonly string[] SeededProductNames = { "Notebook", "Pen" };
        private const decimal SeededPrice = 10;
        private const int SeededQuantity = 100;

        public int SeededProductId { get; }

        public DatabaseFixture()
        {
            using MyStoreContext context = TestDatabase.CreateContext();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            SeededProductId = SeedCatalog(context);
        }

        public void Dispose()
        {
            using MyStoreContext context = TestDatabase.CreateContext();
            context.Database.EnsureDeleted();
        }

        private static int SeedCatalog(MyStoreContext context)
        {
            Category category = new Category { CategoryName = SeededCategoryName };
            foreach (string productName in SeededProductNames)
                category.Products.Add(new Product { ProductName = productName, Price = SeededPrice, Quantity = SeededQuantity });

            context.Categories.Add(category);
            context.SaveChanges();
            return category.Products.First().ProductId;
        }
    }
}
