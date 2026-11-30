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
        public Order AddOrder(Order order)
        {
            _dbContext.Orders.Add(order);
            //The assignment asks all functions to use async/await: use await _dbContext.SaveChangesAsync() here
            _dbContext.SaveChanges();
            return order;
        }
    }
}
