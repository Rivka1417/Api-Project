using Entity;
using Moq;
using repository;
using Service;

namespace MyStore.Tests.UnitTests.Services
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetAllProducts_ProductsExist_ReturnsProductsFromRepository()
        {
            List<Product> products = new List<Product> { new Product { ProductId = 1 }, new Product { ProductId = 2 } };
            Mock<IProductRepository> productRepositoryMock = new Mock<IProductRepository>();
            productRepositoryMock.Setup(repository => repository.GetAllProducts()).ReturnsAsync(products);
            ProductService productService = new ProductService(productRepositoryMock.Object);

            List<Product> result = await productService.GetAllProducts();

            Assert.Same(products, result);
        }
    }
}
