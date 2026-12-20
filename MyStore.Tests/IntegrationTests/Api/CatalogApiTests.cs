using System.Net;
using System.Net.Http.Json;
using DTOs;
using MyStore.Tests.IntegrationTests.Infrastructure;

namespace MyStore.Tests.IntegrationTests.Api
{
    [Collection(DatabaseCollection.Name)]
    public class CatalogApiTests
    {
        private const string ProductsRoute = "/api/products";
        private const string CategoriesRoute = "/api/categories";

        private readonly HttpClient _client;

        public CatalogApiTests(MyStoreApiFactory apiFactory)
        {
            _client = apiFactory.CreateClient();
        }

        [Fact]
        public async Task GetProducts_SeededProducts_Returns200WithProducts()
        {
            HttpResponseMessage response = await _client.GetAsync(ProductsRoute);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            List<ProductDTOResponse>? products = await response.Content.ReadFromJsonAsync<List<ProductDTOResponse>>();
            Assert.Equal(DatabaseFixture.SeededProductNames, products!.Select(product => product.productName));
        }

        [Fact]
        public async Task GetCategories_SeededCategory_Returns200WithCategory()
        {
            HttpResponseMessage response = await _client.GetAsync(CategoriesRoute);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            List<CategoryDTOResponse>? categories = await response.Content.ReadFromJsonAsync<List<CategoryDTOResponse>>();
            CategoryDTOResponse category = Assert.Single(categories!);
            Assert.Equal(DatabaseFixture.SeededCategoryName, category.categoryName);
        }
    }
}
