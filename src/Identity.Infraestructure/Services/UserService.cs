using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Infraestructure.Configuration.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infraestructure.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }


        public async Task<string?> CreateUserAsync(UserCreateDto userDto)
        {
            var user = new ApplicationUser
            {
                UserName = userDto.Username,
                Email = userDto.Username,
                EmailConfirmed = true,
                FullName = userDto.FullName,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName
            };

            var result = await _userManager.CreateAsync(user, userDto.Password);

            return result.Succeeded ? user.Id : null;
        }

        public async Task<List<UserDto>> GetUsers()
        {
            var users = await _userManager.Users.ToListAsync();

            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.UserName,
                FirstName = u.FirstName,
                LastName = u.LastName,
                FullName = u.FullName
            }).ToList();
        }

  
        public async Task<UserDto?> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName
            };
        }


        public async Task<bool> UpdateUserAsync(UserUpdateDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.Id);
            if (user == null) return false;

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.FullName = dto.FullName;
            user.Email = dto.Username;
            user.UserName = dto.Username;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return false;

            if (!string.IsNullOrWhiteSpace(dto.Rol))
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Any())
                    await _userManager.RemoveFromRolesAsync(user, roles);

                var addRoleResult = await _userManager.AddToRoleAsync(user, dto.Rol);
                if (!addRoleResult.Succeeded) return false;
            }

            return true;
        }


        public async Task<bool> DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }

     
        public async Task<bool> ExistsUserAsync(string username)
        {
            return await _userManager.FindByNameAsync(username) != null;
        }

        public async Task<bool> AssignRolesToUserAsync(string userId, List<string> roles)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return false;

            var result = await _userManager.AddToRolesAsync(user, roles);

            return result.Succeeded;
        }

 

        public async Task<bool> UpdateUserRolesAsync(string userId, List<string> roles)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return false;

            var currentRoles = await _userManager.GetRolesAsync(user);

            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
                return false;

            var addResult = await _userManager.AddToRolesAsync(user, roles);
            return addResult.Succeeded;
        }
    }
}
