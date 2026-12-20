using System;
using System.Collections.Generic;
using System.Text;
using Entity;
using Microsoft.EntityFrameworkCore;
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
            Order order = await _dbContext.Orders.Include(order=>order.OrderItems)
                .FirstOrDefaultAsync(order=>order.OrderId == id);
            return order;
        }
        public async Task<Order> AddOrder(Order order)
        {
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
            return order;
        }
    }
}
