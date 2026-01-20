using DataAccess.Entities;
using Interfaces.IManager;
using Interfaces.IRepository;
using Microsoft.AspNetCore.Identity;
using Models.DTOs;
namespace Managers
{
    public class AuthManager : IAuthManager
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IGenericRepository<AppUser> _appUserRepository;
        public AuthManager(UserManager<IdentityUser> userManager,RoleManager<IdentityRole> roleManager, IGenericRepository<AppUser> appUserRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _appUserRepository = appUserRepository;
        }
        public async Task<Result<AuthResponse>> Register(Register register)
        {
            try
            {
                var userExists = await _userManager.FindByEmailAsync(register.Email);
                if (userExists != null)
                {
                    return new Result<AuthResponse> { Success = false, Message = "User already exists!" };
                }
                IdentityUser user = new IdentityUser()
                {
                    Email = register.Email,
                    UserName = register.Email
                };
                var result = await _userManager.CreateAsync(user, register.Password);
                
                if (!result.Succeeded)
                {
                    return new Result<AuthResponse> { Success = false, Message = "User creation failed! Please check user details and try again." };
                }
                if(!await _roleManager.RoleExistsAsync(register.Role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(register.Role));
                }
                await _userManager.AddToRoleAsync(user, register.Role);
                AppUser appUser = new AppUser()
                {
                    IdentityUserId = user.Id,
                    FullName = register.FullName,
                    Email = register.Email
                };
                await _appUserRepository.AddAsync(appUser);
                return new Result<AuthResponse> { Success = true, Message = "User created successfully!", Data = new AuthResponse { IdentityUserId = user.Id, Email = user.Email, Roles = register.Role } };
            }catch(Exception ex)
            {
                return new Result<AuthResponse> { Success = false, Message = $"An error occurred: {ex.Message}" };
            }
        }
        public async Task<Result<AuthResponse>> LoginAsync(Login login)
        {
            var user = await _userManager.FindByEmailAsync(login.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, login.Password))
            {
                return new Result<AuthResponse> { Success = false, Message = "Invalid email or password." };
            }
            var roles = await _userManager.GetRolesAsync(user);
            return new Result<AuthResponse> { Success = true, Message = "Login successful!", Data = new AuthResponse { IdentityUserId = user.Id, Email = user.Email!, Roles = string.Join(",", roles) } };
        }

    }
}