using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
//using Microsoft.OpenApi;
using Service;
using DTOs;
using AutoMapper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyStore.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        readonly private IUserService userService;
        private readonly ILogger<UsersController> _logger;
        private readonly IMapper _mapper;



        public UsersController(IUserService service, ILogger<UsersController> logger, IMapper mapper)
        {
            this.userService = service;
            _logger = logger;
            this._mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {
            User user = await userService.GetUserById(id);
            if (user != null)
            {
                UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>(user);
                return Ok(userDTOResponse);
            }
            return NotFound();
        }


        // POST api/<LoginController>
        [HttpPost]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserDtoRequest userDtoRegister)
        {

            User user = _mapper.Map<UserDtoRequest, User>(userDtoRegister);

            if (!userService.CheckUserPassword(user))
                return BadRequest("The password is too weak");

            UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>(await userService.AddUser(user));

            return CreatedAtAction(nameof(Get), new { id = userDTOResponse.userId }, userDTOResponse);
        }


        [HttpPost("login")]

        public async Task<ActionResult<UserDTOResponseLogin>> Post([FromBody] UserDTOLogin userDTOLogin)
        {
            _logger.LogInformation($"Login attempted with User Name {userDTOLogin.email}");

            User user = _mapper.Map<UserDTOLogin, User>(userDTOLogin);

            UserDTOResponseLogin userDTOResponse = _mapper.Map<User, UserDTOResponseLogin>(await userService.Login(user));
            if (userDTOResponse != null)
                return CreatedAtAction(nameof(Get), new { id = userDTOResponse.userId }, userDTOResponse);
            return NotFound("Username or password is incorrect");
        }

        // PUT api/<LoginController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Put(int id, [FromBody] UserDtoRequest userToUpdate)
        {
            User user = _mapper.Map<UserDtoRequest, User>(userToUpdate);
            user.UserId = id;
            if (!userService.CheckUserPassword(user))
                return BadRequest("The password is too weak");
            UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>(await userService.UpdateUser(user));
            if (userDTOResponse == null)
                return NotFound();
            return Ok(userDTOResponse);
        }
    }
}
