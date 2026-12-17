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
    public class ProductsController : ControllerBase
    {
        readonly private IProductService _productService;
        readonly private IMapper _mapper;


        public ProductsController(IProductService service,IMapper mapper)
        {
            this._productService = service;
            this._mapper = mapper;
        }

        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<List<ProductDTOResponse>> Get()
        {
            List<ProductDTOResponse> products = this._mapper.Map <List<Product>, List<ProductDTOResponse>>(await this._productService.GetAllProducts());
            return products;
        }
    }
}
