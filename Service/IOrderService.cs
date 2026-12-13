using Entity;

namespace Service
{
    public interface IOrderService
    {
        Task<Order> GetOrderById(int id);

        Order AddOrder(Order order);
    }
}