using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;
using Producer.Core.Enums;


namespace Producer.Controllers
{
   
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwtService;

        public AuthController(IUserRepository userRepo, IJwtService jwtService)
        {
            _userRepo = userRepo;
            _jwtService = jwtService;
        }

        // Login endpoint
        [HttpPost("login")]
        public async Task<IActionResult> Login(string username, string password)
        {
            var users =  await _userRepo.GetAllUsersAsync();
            var user = users.FirstOrDefault(v => v.UserName == username && v.Password == password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = _jwtService.GenerateJwtToken(user);

            return Ok(new { token, role = user.UserRole.ToString() });
        }

        // Register endpoint
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
           
            var success = Enum.TryParse(request.Role, true, out UserRole parsedRole);

            var vendor = new User
            {
                UserName = request.Username,
                Password = request.Password,
                UserRole = success ? parsedRole : UserRole.Sales
            };

           await _userRepo.AddAsync(vendor);

            return Ok("User registered successfully");
        }
    }
}