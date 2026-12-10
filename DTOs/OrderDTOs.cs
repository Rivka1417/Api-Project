using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderDTORequest(int userId, decimal totalPrice, DateOnly orderDate, List<OrderItemDto> OrderItems);
}
