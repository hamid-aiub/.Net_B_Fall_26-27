using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tier_B.BLL.DTOs;
using Tier_B.BLL.Services;
using Tier_B.DAL.Model;

namespace Tier_B.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsers();
            return Ok(users);
        }

        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}
            //var newUser = new Tier_B.DAL.Model.User
            //{
            //    email = user.email,
            //    password = user.password
            //};
            _userService.CreateUser(user);
            return Ok(new { message = "User created successfully" });
        }
    }
}
