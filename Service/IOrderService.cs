using Entity;

namespace Service
{
    public interface IOrderService
    {
        //The assignment asks all functions to use async/await: return Task<Order> and await the repository call
        Order AddOrder(Order order);
    }
}