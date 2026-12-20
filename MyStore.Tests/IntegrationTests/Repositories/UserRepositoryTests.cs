using Entity;
using MyStore.Tests.IntegrationTests.Infrastructure;
using repository;
using repository.Entity;

namespace MyStore.Tests.IntegrationTests.Repositories
{
    [Collection(DatabaseCollection.Name)]
    public class UserRepositoryTests
    {
        private const int MissingUserId = int.MaxValue;
        private const string UpdatedFirstName = "Updated";

        [Fact]
        public async Task AddUser_NewUser_CanBeReadBackById()
        {
            User user = TestData.NewUser();
            await new UserRepository(TestDatabase.CreateContext()).AddUser(user);

            User savedUser = await new UserRepository(TestDatabase.CreateContext()).GetUserById(user.UserId);

            Assert.NotNull(savedUser);
            Assert.Equal(user.Email, savedUser.Email);
        }

        [Fact]
        public async Task GetUserById_MissingUser_ReturnsNull()
        {
            User user = await new UserRepository(TestDatabase.CreateContext()).GetUserById(MissingUserId);

            Assert.Null(user);
        }

        [Fact]
        public async Task Login_RightCredentials_ReturnsUser()
        {
            User user = await AddUser();
            User userLogin = new User { Email = user.Email, Password = TestData.StrongPassword };

            User loggedInUser = await new UserRepository(TestDatabase.CreateContext()).Login(userLogin);

            Assert.NotNull(loggedInUser);
            Assert.Equal(user.UserId, loggedInUser.UserId);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            User user = await AddUser();
            User userLogin = new User { Email = user.Email, Password = TestData.WeakPassword };

            User loggedInUser = await new UserRepository(TestDatabase.CreateContext()).Login(userLogin);

            Assert.Null(loggedInUser);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_SavesNewValues()
        {
            User user = await AddUser();
            User userToUpdate = new User
            {
                UserId = user.UserId, Email = user.Email, FirstName = UpdatedFirstName, LastName = user.LastName, Password = user.Password
            };

            await new UserRepository(TestDatabase.CreateContext()).UpdateUser(userToUpdate);

            await using MyStoreContext context = TestDatabase.CreateContext();
            User? savedUser = await context.Users.FindAsync(user.UserId);
            Assert.Equal(UpdatedFirstName, savedUser!.FirstName);
        }

        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsNull()
        {
            User userToUpdate = TestData.NewUser();
            userToUpdate.UserId = MissingUserId;

            User updatedUser = await new UserRepository(TestDatabase.CreateContext()).UpdateUser(userToUpdate);

            Assert.Null(updatedUser);
        }

        private static async Task<User> AddUser()
        {
            return await new UserRepository(TestDatabase.CreateContext()).AddUser(TestData.NewUser());
        }
    }
}
