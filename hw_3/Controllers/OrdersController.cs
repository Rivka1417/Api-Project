using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace hw_3.Controllers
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


        // POST api/<OrdersController>
        [HttpPost]
        public IActionResult Post([FromBody] OrderDTORequest orderDTO)
        {
            Order order = this._mapper.Map<OrderDTORequest, Order>(orderDTO);
            return Ok(this._orderService.AddOrder(order));
        }

    }
}
