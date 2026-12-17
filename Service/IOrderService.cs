using Entity;

namespace Service
{
    public interface IOrderService
    {
        Task<Order> GetOrderById(int id);

        Task<Order> AddOrder(Order order);
    }
}