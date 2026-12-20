using System.Net;
using System.Net.Http.Json;
using DTOs;
using MyStore.Tests.IntegrationTests.Infrastructure;

namespace MyStore.Tests.IntegrationTests.Api
{
    [Collection(DatabaseCollection.Name)]
    public class UsersApiTests
    {
        private const string UsersRoute = "/api/users";
        private const string LoginRoute = "/api/users/login";
        private const string InvalidEmail = "not-an-email";
        private const string UpdatedFirstName = "Updated";
        private const int MissingUserId = int.MaxValue;

        private readonly HttpClient _client;

        public UsersApiTests(MyStoreApiFactory apiFactory)
        {
            _client = apiFactory.CreateClient();
        }

        [Fact]
        public async Task Post_ValidUser_Returns201AndUserCanBeFetched()
        {
            UserDtoRequest userRequest = NewUserRequest();

            HttpResponseMessage postResponse = await _client.PostAsJsonAsync(UsersRoute, userRequest);

            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
            UserDTOResponse? createdUser = await postResponse.Content.ReadFromJsonAsync<UserDTOResponse>();
            HttpResponseMessage getResponse = await _client.GetAsync($"{UsersRoute}/{createdUser!.userId}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            UserDTOResponse? fetchedUser = await getResponse.Content.ReadFromJsonAsync<UserDTOResponse>();
            Assert.Equal(userRequest.email, fetchedUser!.email);
        }

        [Fact]
        public async Task Post_WeakPassword_Returns400()
        {
            UserDtoRequest userRequest = NewUserRequest() with { password = TestData.WeakPassword };

            HttpResponseMessage response = await _client.PostAsJsonAsync(UsersRoute, userRequest);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Post_InvalidEmail_Returns400()
        {
            UserDtoRequest userRequest = NewUserRequest() with { email = InvalidEmail };

            HttpResponseMessage response = await _client.PostAsJsonAsync(UsersRoute, userRequest);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Get_MissingUser_Returns404()
        {
            HttpResponseMessage response = await _client.GetAsync($"{UsersRoute}/{MissingUserId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Login_RightCredentials_Returns201WithUser()
        {
            UserDTOResponse user = await CreateUser();

            HttpResponseMessage response = await _client.PostAsJsonAsync(LoginRoute, new UserDTOLogin(user.email, TestData.StrongPassword));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            UserDTOResponseLogin? loggedInUser = await response.Content.ReadFromJsonAsync<UserDTOResponseLogin>();
            Assert.Equal(user.userId, loggedInUser!.userId);
        }

        [Fact]
        public async Task Login_WrongPassword_Returns404()
        {
            UserDTOResponse user = await CreateUser();

            HttpResponseMessage response = await _client.PostAsJsonAsync(LoginRoute, new UserDTOLogin(user.email, TestData.WeakPassword));

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Put_ExistingUser_Returns200WithNewValues()
        {
            UserDTOResponse user = await CreateUser();
            UserDtoRequest userUpdate = new UserDtoRequest(user.email, UpdatedFirstName, user.lastName, TestData.StrongPassword);

            HttpResponseMessage response = await _client.PutAsJsonAsync($"{UsersRoute}/{user.userId}", userUpdate);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            UserDTOResponse? updatedUser = await response.Content.ReadFromJsonAsync<UserDTOResponse>();
            Assert.Equal(UpdatedFirstName, updatedUser!.firstName);
        }

        [Fact]
        public async Task Put_MissingUser_Returns404()
        {
            HttpResponseMessage response = await _client.PutAsJsonAsync($"{UsersRoute}/{MissingUserId}", NewUserRequest());

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private static UserDtoRequest NewUserRequest()
        {
            return new UserDtoRequest(TestData.UniqueEmail(), TestData.FirstName, TestData.LastName, TestData.StrongPassword);
        }

        private async Task<UserDTOResponse> CreateUser()
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(UsersRoute, NewUserRequest());
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<UserDTOResponse>())!;
        }
    }
}
