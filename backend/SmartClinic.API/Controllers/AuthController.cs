using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartClinic.API.Data;
using SmartClinic.API.DTOs;
using SmartClinic.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartClinic.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(UserManager<ApplicationUser> userManager,AppDbContext db,IConfiguration conf)
        {
            _userManager = userManager;
            _db = db;
            _config = conf;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var user = new ApplicationUser
            {
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                UserName = registerDto.Email,
                PhoneNumber = registerDto.Phone,
            };
            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    errors = result.Errors.Select(e => e.Description)
                });
            }
            await _userManager.AddToRoleAsync(user, "Patient");
            var newPatient = new Patient
            {
                UserId = user.Id,
                Phone = registerDto.Phone,
            };
            _db.Patients.Add(newPatient);

            await _db.SaveChangesAsync();

            return Ok(new {message = "Registration Successful"});
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if ( user == null || !await _userManager.CheckPasswordAsync(user,loginDto.Password))
            {
                return Unauthorized(new {message = "Invalid email or password "});
            }
            var roles = await _userManager.GetRolesAsync(user);

            return Ok(new AuthResponseDto
            {
                Token = GenerateToken(user,roles),
                Email = user.Email!,
                FullName = user.FullName,
                Role = roles.FirstOrDefault() ?? ""
            });
        }

        [NonAction]
        private string GenerateToken(ApplicationUser user, IList<string> roles)
        {
            var claims = new List<Claim> {
                new(ClaimTypes.NameIdentifier , user.Id),
                new(ClaimTypes.Email , user.Email),
                new("fullName",user.FullName)
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role , r ) ));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(8),
                    signingCredentials: new SigningCredentials(key,SecurityAlgorithms.HmacSha256)

                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // GET api/auth/test  (token test karva mate)
        [Authorize]
        [HttpGet("test")]
        public IActionResult test()
        {
            return Ok(new
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                email = User.FindFirstValue(ClaimTypes.Email),
                fullName = User.FindFirstValue("fullName"),
                role = User.FindFirstValue(ClaimTypes.Role)
            });
        }
    }
}
