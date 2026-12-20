using DTOs;
using Entity;
using Moq;
using MyStore.Controllers;
using Service;

namespace MyStore.Tests.UnitTests.Controllers
{
    public class CategoriesControllerTests
    {
        [Fact]
        public async Task Get_CategoriesExist_ReturnsMappedCategories()
        {
            List<Category> categories = new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Books" },
                new Category { CategoryId = 2, CategoryName = "Toys" }
            };
            Mock<ICategoryService> categoryServiceMock = new Mock<ICategoryService>();
            categoryServiceMock.Setup(service => service.GetAllCategories()).ReturnsAsync(categories);
            CategoriesController categoriesController = new CategoriesController(categoryServiceMock.Object, TestMapper.Create());

            List<CategoryDTOResponse> result = await categoriesController.Get();

            Assert.Equal(categories.Select(category => category.CategoryName), result.Select(category => category.categoryName));
        }
    }
}
