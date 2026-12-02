using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Entity;
using Microsoft.AspNetCore.Mvc;
//This using isn't used in this file: you can remove it
using Microsoft.Extensions.Configuration.UserSecrets;
//using Microsoft.OpenApi;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace hw_3.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        readonly private IUserService userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService service, ILogger<UsersController> logger)
        {
            this.userService = service;
            _logger = logger;
        }

        // GET: api/<LoginController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<LoginController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(int id)
        {
            User user = await userService.GetUserById(id);
            if (user != null)
                return CreatedAtAction(nameof(Get), user);
            return NotFound();
        }
        

        // POST api/<LoginController>
        [HttpPost]
        //The assignment asks all functions to use async/await: return Task<IActionResult> and await the service call
        public IActionResult Post([FromBody] User user)
        {
            try
            {
                return CreatedAtAction(nameof(Get), userService.AddUser(user));
            }
            catch(ValidationException e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost("login")]

        public async Task<IActionResult> Post([FromBody] UserLogin userLogin)
        {
            _logger.LogInformation($"Login attempted with User Name {userLogin.Email} and password {userLogin.Password}");

            User user =await userService.Login(userLogin);
            if (user != null)
                return CreatedAtAction(nameof(Get), user);
            return NotFound("שם משתמש או סיסמא אינם נכונים");
        }

        // PUT api/<LoginController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> Put(int id, [FromBody] User userToUpdate)
        {
            return  CreatedAtAction(nameof(Get), await userService.UpdateUser(id,userToUpdate));
        }

        // DELETE api/<LoginController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
