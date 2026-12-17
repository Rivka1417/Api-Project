using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        readonly private IOrderService _orderService;
        readonly private IMapper _mapper;


        public OrdersController(IOrderService service,IMapper mapper)
        {
            this._orderService = service;
            this._mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOResponse>> Get(int id)
        {
            Order order = await _orderService.GetOrderById(id);
            if (order != null)
            {
                OrderDTOResponse orderDTOResponse = _mapper.Map<Order, OrderDTOResponse>(order);
                return Ok(orderDTOResponse);
            }
            return NotFound();
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OrderDTORequest orderDTORequest)
        {
            Order order = this._mapper.Map<OrderDTORequest, Order>(orderDTORequest);
            OrderDTOResponse orderDTOResponse= this._mapper.Map<Order,OrderDTOResponse>(await this._orderService.AddOrder(order));
            return CreatedAtAction(nameof(Get), new { id = orderDTOResponse.OrderId }, orderDTOResponse);
        }

    }
}
