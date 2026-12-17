using System;
using System.Collections.Generic;
using System.Text;
using Entity;
using repository;

namespace Service
{
    public class OrderService : IOrderService
    {
        private IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            this._repository = repository;
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await _repository.GetOrderById(id);
        }
        public async Task<Order> AddOrder(Order order)
        {
            return await this._repository.AddOrder(order);
        }
    }
}
