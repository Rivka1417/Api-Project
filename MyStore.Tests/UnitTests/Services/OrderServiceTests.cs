using Entity;
using Moq;
using repository;
using Service;

namespace MyStore.Tests.UnitTests.Services
{
    public class OrderServiceTests
    {
        private const int OrderId = 3;

        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _orderService = new OrderService(_orderRepositoryMock.Object);
        }

        [Fact]
        public async Task GetOrderById_ExistingOrder_ReturnsOrderFromRepository()
        {
            Order order = new Order { OrderId = OrderId };
            _orderRepositoryMock.Setup(repository => repository.GetOrderById(OrderId)).ReturnsAsync(order);

            Order result = await _orderService.GetOrderById(OrderId);

            Assert.Same(order, result);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_SavesThroughRepository()
        {
            Order order = new Order { UserId = 1, TotalPrice = 50 };
            _orderRepositoryMock.Setup(repository => repository.AddOrder(order)).ReturnsAsync(order);

            Order result = await _orderService.AddOrder(order);

            Assert.Same(order, result);
            _orderRepositoryMock.Verify(repository => repository.AddOrder(order), Times.Once);
        }
    }
}
