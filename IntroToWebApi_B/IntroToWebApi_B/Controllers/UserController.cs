using AutoMapper;
using IntroToWebApi_B.DTOs;
using IntroToWebApi_B.DTOs.Auth;
using IntroToWebApi_B.EF;
using IntroToWebApi_B.Guard;
using IntroToWebApi_B.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntroToWebApi_B.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public UserController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        [SessionAuthorizer]
        public IActionResult getUsers()
        {
            var users = _context.Users.ToList();
            var userDtos = new List<UserDto>();
            foreach (var user in users)
            {
                userDtos.Add(new UserDto
                {
                    id = user.id,
                    email = user.email,
                    role = user.role
                });
            }
            return Ok(userDtos);
        }

        [HttpGet("auto-mapper")]
        public IActionResult getMappingUsers()
        {
            var users = _context.Users.Include(u=>u.UserProfile).ToList();
            var mappedUsers = _mapper.Map<List<UserDto>>(users);
            return Ok(mappedUsers);
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return Created();
        }

        [HttpPatch("{id}")]
        public IActionResult Update(Guid id, User user)
        {
            var existingUser = _context.Users.FirstOrDefault(s=>s.id == id);
            if (existingUser == null)
            {
                return NotFound();
            }
            existingUser.email = user.email;
            existingUser.password = user.password;
            existingUser.role = user.role;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var user = _context.Users.FirstOrDefault(s=>s.id == id);
            if (user == null)
            {
                return NotFound();
            }
            _context.Users.Remove(user);
            _context.SaveChanges();
            return Ok(new { message = "User deleted successfully" });
        }

        [HttpPost("auth/login")]
        public IActionResult Login(LoginDto user)
        {
            var res  = _context.Users.FirstOrDefault(u=>u.email == user.email && u.password == user.password);
            if (res == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }
            HttpContext.Session.SetString("email", res.email);
            return Ok(new { message = "Login successful" });
        }



    }
}
