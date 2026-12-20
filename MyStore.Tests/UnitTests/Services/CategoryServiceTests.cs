using Entity;
using Moq;
using repository;
using Service;

namespace MyStore.Tests.UnitTests.Services
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task GetAllCategories_CategoriesExist_ReturnsCategoriesFromRepository()
        {
            List<Category> categories = new List<Category> { new Category { CategoryId = 1, CategoryName = "Books" } };
            Mock<ICategoryRepository> categoryRepositoryMock = new Mock<ICategoryRepository>();
            categoryRepositoryMock.Setup(repository => repository.GetAllCategories()).ReturnsAsync(categories);
            CategoryService categoryService = new CategoryService(categoryRepositoryMock.Object);

            List<Category> result = await categoryService.GetAllCategories();

            Assert.Same(categories, result);
        }
    }
}
