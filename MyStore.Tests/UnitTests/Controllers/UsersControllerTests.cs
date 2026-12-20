using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MyStore.Controllers;
using Service;

namespace MyStore.Tests.UnitTests.Controllers
{
    public class UsersControllerTests
    {
        private const int UserId = 5;
        private const string Email = "user@test.com";
        private const string Password = "Violet-Harbor-Lantern-82!";

        private readonly Mock<IUserService> _userServiceMock;
        private readonly UsersController _usersController;

        public UsersControllerTests()
        {
            _userServiceMock = new Mock<IUserService>();
            _usersController = new UsersController(_userServiceMock.Object, NullLogger<UsersController>.Instance, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ExistingUser_ReturnsOkWithUser()
        {
            _userServiceMock.Setup(service => service.GetUserById(UserId)).ReturnsAsync(CreateUser());

            ActionResult<UserDTOResponse> result = await _usersController.Get(UserId);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            UserDTOResponse userResponse = Assert.IsType<UserDTOResponse>(okResult.Value);
            Assert.Equal(UserId, userResponse.userId);
            Assert.Equal(Email, userResponse.email);
        }

        [Fact]
        public async Task Get_MissingUser_ReturnsNotFound()
        {
            _userServiceMock.Setup(service => service.GetUserById(UserId)).ReturnsAsync((User)null!);

            ActionResult<UserDTOResponse> result = await _usersController.Get(UserId);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_WeakPassword_ReturnsBadRequestAndDoesNotAddUser()
        {
            _userServiceMock.Setup(service => service.CheckUserPassword(It.IsAny<User>())).Returns(false);

            ActionResult<UserDTOResponse> result = await _usersController.Post(CreateUserRequest());

            Assert.IsType<BadRequestObjectResult>(result.Result);
            _userServiceMock.Verify(service => service.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Post_ValidUser_ReturnsCreatedAtGet()
        {
            _userServiceMock.Setup(service => service.CheckUserPassword(It.IsAny<User>())).Returns(true);
            _userServiceMock.Setup(service => service.AddUser(It.IsAny<User>())).ReturnsAsync(CreateUser());

            ActionResult<UserDTOResponse> result = await _usersController.Post(CreateUserRequest());

            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), createdResult.ActionName);
            Assert.Equal(UserId, createdResult.RouteValues!["id"]);
        }

        [Fact]
        public async Task Login_WrongCredentials_ReturnsNotFound()
        {
            _userServiceMock.Setup(service => service.Login(It.IsAny<User>())).ReturnsAsync((User)null!);

            ActionResult<UserDTOResponseLogin> result = await _usersController.Post(new UserDTOLogin(Email, Password));

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task Login_RightCredentials_ReturnsCreatedWithUser()
        {
            _userServiceMock.Setup(service => service.Login(It.Is<User>(user => user.Email == Email && user.Password == Password)))
                .ReturnsAsync(CreateUser());

            ActionResult<UserDTOResponseLogin> result = await _usersController.Post(new UserDTOLogin(Email, Password));

            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            UserDTOResponseLogin loginResponse = Assert.IsType<UserDTOResponseLogin>(createdResult.Value);
            Assert.Equal(UserId, loginResponse.userId);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequestAndDoesNotUpdateUser()
        {
            _userServiceMock.Setup(service => service.CheckUserPassword(It.IsAny<User>())).Returns(false);

            ActionResult<UserDTOResponse> result = await _usersController.Put(UserId, CreateUserRequest());

            Assert.IsType<BadRequestObjectResult>(result.Result);
            _userServiceMock.Verify(service => service.UpdateUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Put_ValidUser_UpdatesUserWithRouteIdAndReturnsOk()
        {
            _userServiceMock.Setup(service => service.CheckUserPassword(It.IsAny<User>())).Returns(true);
            _userServiceMock.Setup(service => service.UpdateUser(It.IsAny<User>())).ReturnsAsync(CreateUser());

            ActionResult<UserDTOResponse> result = await _usersController.Put(UserId, CreateUserRequest());

            Assert.IsType<OkObjectResult>(result.Result);
            _userServiceMock.Verify(service => service.UpdateUser(It.Is<User>(user => user.UserId == UserId)), Times.Once);
        }

        private static User CreateUser()
        {
            return new User { UserId = UserId, Email = Email, FirstName = "Test", LastName = "User", Password = Password };
        }

        private static UserDtoRequest CreateUserRequest()
        {
            return new UserDtoRequest(Email, "Test", "User", Password);
        }
    }
}
