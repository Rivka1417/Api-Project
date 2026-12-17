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
    public class CategoriesController : ControllerBase
    {

        readonly private ICategoryService _categoryService;
        readonly private IMapper _mapper;


        public CategoriesController(ICategoryService service,IMapper mapper)
        {
            this._categoryService = service;
            this._mapper = mapper;
        }
        // GET: api/<CategoriesController>
        [HttpGet]
        public async Task<List<CategoryDTOResponse>> Get()
        {
            List<CategoryDTOResponse> categories = this._mapper.Map< List<Category>, List<CategoryDTOResponse>> (await this._categoryService.GetAllCategories());
            return categories;
        }
    }
}
