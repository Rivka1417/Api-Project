using Entity;

namespace repository
{
    public interface IOrderRepository
    {
        Task<Order> GetOrderById(int id);

        Order AddOrder(Order order);
    }
}