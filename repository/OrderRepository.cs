using System;
using System.Collections.Generic;
using System.Text;
using Entity;
using repository.Entity;

namespace repository
{
    public class OrderRepository : IOrderRepository
    {
        MyStoreContext _dbContext;

        public OrderRepository(MyStoreContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Order> GetOrderById(int id)
        {
            Order order = await _dbContext.Orders.FindAsync(id);
            if (order == null)
                return null;
            return order;
        }
        public async Task<Order> AddOrder(Order order)
        {
            await _dbContext.Orders.AddAsync(order);
            await _dbContext.SaveChangesAsync();
            return order;
        }
    }
}
