using Interfaces.IManager;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace MainAPI.Controller
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthManager _authManager;
        
        public AuthController(IAuthManager authManager)
        {
            _authManager = authManager;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Register registerDto)
        {
            var result = await _authManager.Register(registerDto);
            if (!result.Success)
            {
                return BadRequest(result.Message);
            }
            ValidateCookie(result.Data!);
            return Ok(result.Message);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login loginDto)
        {
            var result = await _authManager.LoginAsync(loginDto);
            if (!result.Success)
            {
                return Unauthorized(result.Message);
            }
            ValidateCookie(result.Data!);
            return Ok(result.Data);
        }
        private async void ValidateCookie(AuthResponse authResponse)
        {
            var claims=new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,authResponse.IdentityUserId),
                new Claim(ClaimTypes.Email,authResponse.Email)
            };
            foreach(var role in authResponse.Roles.Split(','))
            {
                claims.Add(new Claim(ClaimTypes.Role,role));
            }
            var claimsIdentity=new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal=new ClaimsPrincipal(claimsIdentity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,claimsPrincipal,new AuthenticationProperties
            {
                IsPersistent=true,
                ExpiresUtc=DateTime.UtcNow.AddHours(1)
                
            });  
        }
    }
}