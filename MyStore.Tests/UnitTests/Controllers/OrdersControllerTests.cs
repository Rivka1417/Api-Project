using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MyStore.Controllers;
using Service;

namespace MyStore.Tests.UnitTests.Controllers
{
    public class OrdersControllerTests
    {
        private const int OrderId = 9;
        private const int UserId = 4;
        private const int ProductId = 2;
        private const int Quantity = 3;
        private const decimal TotalPrice = 120;
        private static readonly DateOnly OrderDate = new DateOnly(2026, 12, 20);

        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly OrdersController _ordersController;

        public OrdersControllerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _ordersController = new OrdersController(_orderServiceMock.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ExistingOrder_ReturnsOkWithOrder()
        {
            _orderServiceMock.Setup(service => service.GetOrderById(OrderId)).ReturnsAsync(CreateOrder());

            ActionResult<OrderDTOResponse> result = await _ordersController.Get(OrderId);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            OrderDTOResponse orderResponse = Assert.IsType<OrderDTOResponse>(okResult.Value);
            Assert.Equal(OrderId, orderResponse.OrderId);
            Assert.Equal(TotalPrice, orderResponse.totalPrice);
            OrderItemDto orderItem = Assert.Single(orderResponse.OrderItems);
            Assert.Equal(ProductId, orderItem.productId);
        }

        [Fact]
        public async Task Get_MissingOrder_ReturnsNotFound()
        {
            _orderServiceMock.Setup(service => service.GetOrderById(OrderId)).ReturnsAsync((Order)null!);

            ActionResult<OrderDTOResponse> result = await _ordersController.Get(OrderId);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_ValidOrder_MapsItemsAndReturnsCreatedAtGet()
        {
            OrderDTORequest orderRequest = new OrderDTORequest(UserId, TotalPrice, OrderDate,
                new List<OrderItemDto> { new OrderItemDto(ProductId, Quantity) });
            _orderServiceMock.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync(CreateOrder());

            IActionResult result = await _ordersController.Post(orderRequest);

            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(OrderId, createdResult.RouteValues!["id"]);
            _orderServiceMock.Verify(service => service.AddOrder(It.Is<Order>(order =>
                order.UserId == UserId && order.OrderItems.Single().ProductId == ProductId)), Times.Once);
        }

        private static Order CreateOrder()
        {
            return new Order
            {
                OrderId = OrderId,
                UserId = UserId,
                TotalPrice = TotalPrice,
                OrderDate = OrderDate,
                OrderItems = new List<OrderItem> { new OrderItem { ProductId = ProductId, Quentity = Quantity } }
            };
        }
    }
}
