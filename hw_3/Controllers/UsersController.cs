using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Entity;
using Microsoft.AspNetCore.Mvc;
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

        //The assignment asks the users controller to take the password service's interface and call it: where should it be used?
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
            //The assignment asks login with a wrong password to return 204: what should this return instead of NotFound?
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
