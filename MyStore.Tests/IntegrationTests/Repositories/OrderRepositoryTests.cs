using Entity;
using MyStore.Tests.IntegrationTests.Infrastructure;
using repository;
using repository.Entity;

namespace MyStore.Tests.IntegrationTests.Repositories
{
    [Collection(DatabaseCollection.Name)]
    public class OrderRepositoryTests
    {
        private const int MissingOrderId = int.MaxValue;
        private const int Quantity = 2;
        private const decimal TotalPrice = 20;
        private static readonly DateOnly OrderDate = new DateOnly(2026, 12, 20);

        private readonly DatabaseFixture _databaseFixture;

        public OrderRepositoryTests(DatabaseFixture databaseFixture)
        {
            _databaseFixture = databaseFixture;
        }

        [Fact]
        public async Task AddOrder_OrderWithItems_SavesOrderAndItems()
        {
            Order order = await AddOrder();

            await using MyStoreContext context = TestDatabase.CreateContext();
            OrderItem savedItem = Assert.Single(context.OrderItems.Where(orderItem => orderItem.OrderId == order.OrderId));
            Assert.Equal(_databaseFixture.SeededProductId, savedItem.ProductId);
            Assert.Equal(Quantity, savedItem.Quentity);
        }

        [Fact]
        public async Task GetOrderById_ExistingOrder_ReturnsOrderWithItems()
        {
            Order order = await AddOrder();

            Order savedOrder = await new OrderRepository(TestDatabase.CreateContext()).GetOrderById(order.OrderId);

            Assert.NotNull(savedOrder);
            Assert.Equal(TotalPrice, savedOrder.TotalPrice);
            Assert.Single(savedOrder.OrderItems);
        }

        [Fact]
        public async Task GetOrderById_MissingOrder_ReturnsNull()
        {
            Order order = await new OrderRepository(TestDatabase.CreateContext()).GetOrderById(MissingOrderId);

            Assert.Null(order);
        }

        private async Task<Order> AddOrder()
        {
            User user = await new UserRepository(TestDatabase.CreateContext()).AddUser(TestData.NewUser());
            Order order = new Order
            {
                UserId = user.UserId,
                TotalPrice = TotalPrice,
                OrderDate = OrderDate,
                OrderItems = new List<OrderItem> { new OrderItem { ProductId = _databaseFixture.SeededProductId, Quentity = Quantity } }
            };
            return await new OrderRepository(TestDatabase.CreateContext()).AddOrder(order);
        }
    }
}
