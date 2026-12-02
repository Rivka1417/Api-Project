using Entity;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace hw_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {

        readonly private ICategoryService _categoryService;

        public CategoriesController(ICategoryService service)
        {
            this._categoryService = service;
        }
        // GET: api/<CategoriesController>
        [HttpGet]
        public async Task<List<Category>> Get()
        {
            List<Category> categories = await this._categoryService.GetAllCategories();
            return categories;
        }

        // GET api/<CategoriesController>/5
        [HttpGet("{id}")]
        //The assignment asks all functions to use async/await: return Task and not a plain string
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CategoriesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<CategoriesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CategoriesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
