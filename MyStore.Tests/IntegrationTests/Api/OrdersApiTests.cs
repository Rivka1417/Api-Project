using System.Net;
using System.Net.Http.Json;
using DTOs;
using Entity;
using MyStore.Tests.IntegrationTests.Infrastructure;
using repository;

namespace MyStore.Tests.IntegrationTests.Api
{
    [Collection(DatabaseCollection.Name)]
    public class OrdersApiTests
    {
        private const string OrdersRoute = "/api/orders";
        private const int MissingOrderId = int.MaxValue;
        private const int Quantity = 3;
        private const decimal TotalPrice = 30;
        private static readonly DateOnly OrderDate = new DateOnly(2026, 12, 20);

        private readonly HttpClient _client;
        private readonly DatabaseFixture _databaseFixture;

        public OrdersApiTests(MyStoreApiFactory apiFactory, DatabaseFixture databaseFixture)
        {
            _client = apiFactory.CreateClient();
            _databaseFixture = databaseFixture;
        }

        [Fact]
        public async Task Post_ValidOrder_Returns201WithOrderId()
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(OrdersRoute, await NewOrderRequest());

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            OrderDTOResponse? createdOrder = await response.Content.ReadFromJsonAsync<OrderDTOResponse>();
            Assert.True(createdOrder!.OrderId > 0);
        }

        [Fact]
        public async Task Get_ExistingOrder_Returns200WithItems()
        {
            HttpResponseMessage postResponse = await _client.PostAsJsonAsync(OrdersRoute, await NewOrderRequest());
            OrderDTOResponse? createdOrder = await postResponse.Content.ReadFromJsonAsync<OrderDTOResponse>();

            HttpResponseMessage getResponse = await _client.GetAsync($"{OrdersRoute}/{createdOrder!.OrderId}");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            OrderDTOResponse? fetchedOrder = await getResponse.Content.ReadFromJsonAsync<OrderDTOResponse>();
            Assert.Equal(TotalPrice, fetchedOrder!.totalPrice);
            OrderItemDto orderItem = Assert.Single(fetchedOrder.OrderItems);
            Assert.Equal(_databaseFixture.SeededProductId, orderItem.productId);
        }

        [Fact]
        public async Task Get_MissingOrder_Returns404()
        {
            HttpResponseMessage response = await _client.GetAsync($"{OrdersRoute}/{MissingOrderId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<OrderDTORequest> NewOrderRequest()
        {
            // An order needs an existing user (foreign key), so create one directly in the test database.
            User user = await new UserRepository(TestDatabase.CreateContext()).AddUser(TestData.NewUser());
            return new OrderDTORequest(user.UserId, TotalPrice, OrderDate,
                new List<OrderItemDto> { new OrderItemDto(_databaseFixture.SeededProductId, Quantity) });
        }
    }
}
