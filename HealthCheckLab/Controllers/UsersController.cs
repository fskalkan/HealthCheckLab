using HealthCheckLab.Entities;
using HealthCheckLab.Requests;
using HealthCheckLab.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthCheckLab.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var user = new User
            {
                Name = request.Name,
                Email = request.Email
            };

            var createdUser = await _userService.CreateUserAsync(user);
            return Ok(createdUser);
        }
    }
}
