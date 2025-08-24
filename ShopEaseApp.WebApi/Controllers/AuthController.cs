using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ShopEaseApp.Business.Operations.User;
using ShopEaseApp.Business.Operations.User.Dtos;
using ShopEaseApp.Data.Enums;
using ShopEaseApp.WebApi.Jwt;
using ShopEaseApp.WebApi.Models;
using System.Security.Claims;

namespace ShopEaseApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        public AuthController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPut("Update-User")]
        public async Task<IActionResult> UpdateUser(UpdateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userIdClaim=User.Claims.FirstOrDefault(x=>x.Type=="Id");
            if (userIdClaim == null)
                return Unauthorized("Token geçersiz veya kullanıcı ID bulunamadı");
            if (!int.TryParse(userIdClaim.Value, out int userId))
                return BadRequest("Geçersiz Kullanıcı Id");

            var updateUser = new UserUpdateDto
            {
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
            };

            var result = await _userService.UpdateUser(userId,updateUser);

            if (!result.IsSuccess)
                return BadRequest(result.Message);

            return Ok(result.Message);


        }
        [HttpGet("Me")]
        public async Task<IActionResult> GetUserInfo()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "Id");
            if (userIdClaim == null)
                return Unauthorized("Token geçersiz veya kullanıcı ID bulunamadı");

            if (!int.TryParse(userIdClaim.Value, out int userId))
                return BadRequest("Geçersiz kullanıcı ID");

            var user = await _userService.GetUserInfo(userId);
            if (user == null)
                return NotFound("Kullanıcı bulunamadı");

            return Ok(user);
        }
        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUser()
        {
            var Users = await _userService.GetAllUser();
            return Ok(Users);
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userDto = new UserAddDto
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Password = request.Password,

            };
            var result = await _userService.UserAdd(userDto);

            if (result.IsSuccess)
            {
                return Ok(result.Message);
            }
            else
            {
                return BadRequest(result.Message);
            }
        }
        [HttpPost("Login")]
        public IActionResult Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userDto = new UserLoginDto
            {
                Email = request.Email,
                Password = request.Password,
            };
          var result = _userService.LoginUser(userDto);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            var user = result.Data;
            var configuation = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            var token = JwtHelper.GenerateToken(new JwtTokenDto
            {
                Id = user.Id,
                Email = user.email,
                FirstName = user.firstName,
                LastName = user.lastName,
                UserType = user.userType,

                SecretKey = configuation["Jwt:SecretKey"]!,
                Issuer = configuation["Jwt:Issuer"]!,
                Audience = configuation["Jwt:Audience"]!,
                ExpireMunites = int.Parse(configuation["Jwt:ExpireMinutes"]!)
            });

            return Ok(new LoginResponse
            {
                Message="Giriş Başarılı",
                Token = token,
            });
        }
        [HttpPatch("{userId}/UserType")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdjustUserType(int userId, UserType changeBy)
        {
            var result = await _userService.AdjustUserType(userId, changeBy);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result.Message);
        }

        [HttpDelete("{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var result = await _userService.DeleteUser(userId);
            if (result.IsSuccess)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPatch("PassWord")]
        public async Task<IActionResult> UpdatePassword(string oldPassword,string newPassword)
        {
            var userIdClaim= User.Claims.FirstOrDefault(x=>x.Type=="Id");
            if (userIdClaim == null)
            {
                return Unauthorized("Token geçersiz veya kullanıcı ID bulunamadı");
            }

            if (!int.TryParse(userIdClaim.Value, out int userId))
                return BadRequest("Geçersiz kullanıcı ID");

            var result = await _userService.UpdatePassword(userId, oldPassword, newPassword);
            if (result.IsSuccess)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
