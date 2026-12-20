using Entity;
using MyStore.Tests.IntegrationTests.Infrastructure;
using repository;

namespace MyStore.Tests.IntegrationTests.Repositories
{
    [Collection(DatabaseCollection.Name)]
    public class CatalogRepositoryTests
    {
        [Fact]
        public async Task GetAllProducts_SeededProducts_ReturnsThemWithTheirCategory()
        {
            List<Product> products = await new ProductRepository(TestDatabase.CreateContext()).GetAllProducts();

            Assert.Equal(DatabaseFixture.SeededProductNames, products.Select(product => product.ProductName));
            Assert.All(products, product => Assert.Equal(DatabaseFixture.SeededCategoryName, product.Category.CategoryName));
        }

        [Fact]
        public async Task GetAllCategories_SeededCategory_ReturnsItWithItsProducts()
        {
            List<Category> categories = await new CategoryRepository(TestDatabase.CreateContext()).GetAllCategories();

            Category category = Assert.Single(categories);
            Assert.Equal(DatabaseFixture.SeededCategoryName, category.CategoryName);
            Assert.Equal(DatabaseFixture.SeededProductNames, category.Products.Select(product => product.ProductName));
        }
    }
}
