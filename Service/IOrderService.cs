using Entity;

namespace Service
{
    public interface IOrderService
    {
        //The assignment asks all functions to use async/await: return Task<Order> here
        Order AddOrder(Order order);
    }
}