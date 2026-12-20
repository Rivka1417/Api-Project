using Entity;
using Microsoft.Extensions.Configuration;
using Moq;
using repository;
using Service;

namespace MyStore.Tests.UnitTests.Services
{
    public class UserServiceTests
    {
        private const int MinimumPasswordStrength = 2;
        private const int UserId = 7;

        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IPasswordService> _passwordServiceMock;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordServiceMock = new Mock<IPasswordService>();
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["PasswordSettings:MinimumStrength"] = MinimumPasswordStrength.ToString()
                })
                .Build();
            _userService = new UserService(_userRepositoryMock.Object, _passwordServiceMock.Object, configuration);
        }

        [Fact]
        public void CheckUserPassword_ScoreBelowMinimum_ReturnsFalse()
        {
            User user = CreateUser();
            _passwordServiceMock.Setup(service => service.CheckPasswordStrength(user.Password)).Returns(MinimumPasswordStrength - 1);

            bool isStrongEnough = _userService.CheckUserPassword(user);

            Assert.False(isStrongEnough);
        }

        [Fact]
        public void CheckUserPassword_ScoreEqualsMinimum_ReturnsTrue()
        {
            User user = CreateUser();
            _passwordServiceMock.Setup(service => service.CheckPasswordStrength(user.Password)).Returns(MinimumPasswordStrength);

            bool isStrongEnough = _userService.CheckUserPassword(user);

            Assert.True(isStrongEnough);
        }

        [Fact]
        public async Task GetUserById_ExistingUser_ReturnsUserFromRepository()
        {
            User user = CreateUser();
            _userRepositoryMock.Setup(repository => repository.GetUserById(UserId)).ReturnsAsync(user);

            User result = await _userService.GetUserById(UserId);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task AddUser_ValidUser_SavesThroughRepository()
        {
            User user = CreateUser();
            _userRepositoryMock.Setup(repository => repository.AddUser(user)).ReturnsAsync(user);

            User result = await _userService.AddUser(user);

            Assert.Same(user, result);
            _userRepositoryMock.Verify(repository => repository.AddUser(user), Times.Once);
        }

        [Fact]
        public async Task Login_WrongCredentials_ReturnsNull()
        {
            User userLogin = CreateUser();
            _userRepositoryMock.Setup(repository => repository.Login(userLogin)).ReturnsAsync((User)null!);

            User result = await _userService.Login(userLogin);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_SavesThroughRepository()
        {
            User user = CreateUser();
            _userRepositoryMock.Setup(repository => repository.UpdateUser(user)).ReturnsAsync(user);

            User result = await _userService.UpdateUser(user);

            Assert.Same(user, result);
            _userRepositoryMock.Verify(repository => repository.UpdateUser(user), Times.Once);
        }

        private static User CreateUser()
        {
            return new User { UserId = UserId, Email = "user@test.com", FirstName = "Test", LastName = "User", Password = "password" };
        }
    }
}
