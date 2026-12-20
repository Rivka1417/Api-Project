using DTOs;
using Entity;
using Moq;
using MyStore.Controllers;
using Service;

namespace MyStore.Tests.UnitTests.Controllers
{
    public class ProductsControllerTests
    {
        [Fact]
        public async Task Get_ProductsExist_ReturnsMappedProducts()
        {
            List<Product> products = new List<Product>
            {
                new Product { ProductId = 1, ProductName = "Notebook", Price = 10, CategoryId = 1, Quantity = 5 },
                new Product { ProductId = 2, ProductName = "Pen", Price = 3, CategoryId = 1, Quantity = 20 }
            };
            Mock<IProductService> productServiceMock = new Mock<IProductService>();
            productServiceMock.Setup(service => service.GetAllProducts()).ReturnsAsync(products);
            ProductsController productsController = new ProductsController(productServiceMock.Object, TestMapper.Create());

            List<ProductDTOResponse> result = await productsController.Get();

            Assert.Equal(products.Select(product => product.ProductName), result.Select(product => product.productName));
            Assert.Equal(products.Select(product => product.Price), result.Select(product => product.price));
        }
    }
}
