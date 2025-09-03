using Core.DTOs;
using Core.DTOs.Auth;
using Core.Entities.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace API.Controllers.Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "Auth")]
    [Area("Auth")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {

        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthController(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        [HttpPost("CreateUser")]
        public async Task<ActionResult<GlobalResponse>> CreateUser(RegisterDto registerDto, string role = "user")
        {
            string msg = "";
            User user = await _userManager.FindByEmailAsync(registerDto.Email);

            if (user is not null)
                return new GlobalResponse<User>() { IsSuccess = false, Message = "Email is already exists" };

            user = await _userManager.FindByNameAsync(registerDto.UserName);
            if (user is not null)
                return BadRequest(new GlobalResponse { IsSuccess = false, Message = "Username is already exists" });

            user = new User
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                Name = registerDto.UserName
            };

            var res = await _userManager.CreateAsync(user, registerDto.Password);

            if (!res.Succeeded)
            {
                foreach (var error in res.Errors)
                {
                    msg = string.Join(";", error.Description);
                }
                return BadRequest(new GlobalResponse { IsSuccess = false, Message = msg });
            }

            bool isRoleExists = await _roleManager.RoleExistsAsync(role);

            if (!isRoleExists)
                await _roleManager.CreateAsync(new IdentityRole<Guid> { Name = role });


            await _userManager.AddClaimsAsync(user, new List<Claim> {
                new Claim(ClaimTypes.Role,role),
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
            });

            await _userManager.AddToRoleAsync(user, role);


            return Ok(new GlobalResponse<User> { IsSuccess = true, Message = msg, Data = new() {UserName = user.UserName, Email = user.Email } });

        }

        [HttpPost("LoginUser")]
        public async Task<ActionResult<GlobalResponse>> Login([FromBody]SigninDTOs.Request request)
        {
            User user = await _userManager.FindByNameAsync(request.UserNameOrEmail);
            if (user == null)
                return BadRequest(new GlobalResponse { IsSuccess = false, Message = "invalid username or password" });

            var checkPassword = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!checkPassword)
                return BadRequest(new GlobalResponse { IsSuccess = false, Message = "invalid username or password" });

            //return new GlobalResponse<User> { Data = user, IsSuccess = true, Message = "Logged in!" };

            var claims = await _userManager.GetClaimsAsync(user);
            string audience = _configuration.GetSection("JWT").GetValue<string>("Audience");
            string issuer = _configuration.GetSection("JWT").GetValue<string>("Issuer");
            string role =  _userManager.GetRolesAsync(user).Result.FirstOrDefault();

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration.GetSection("JWT").GetValue<string>("SecretKey")));
            DateTime expireyDateTime = DateTime.Now.AddDays(15);
            string token = 
                new JwtSecurityTokenHandler().WriteToken(
                new JwtSecurityToken(
                signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(key, SecurityAlgorithms.HmacSha256),
                audience: audience,
                issuer: issuer,
                expires: expireyDateTime,
                claims: claims
                ));

            return Ok(new GlobalResponse<SigninDTOs.Response>
            {
                IsSuccess = true,
                Message = "Loggedin",
                StatusCode = HttpStatusCode.OK,
                Data = new SigninDTOs.Response
                {
                    Email = user.Email,
                    Id = user.Id,
                    UserName = user.UserName,
                    Token = token,
                    ExpiresOn = expireyDateTime,
                    IsLocked = false,
                    Role = role
                }
            });
        }
    }
}
