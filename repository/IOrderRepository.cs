using Entity;

namespace repository
{
    public interface IOrderRepository
    {
        Task<Order> GetOrderById(int id);

        Task<Order> AddOrder(Order order);
    }
}