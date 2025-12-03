using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Infraestructure.Configuration.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infraestructure.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleService(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<List<RoleDto>> GetRolesAsync()
        {
            var roles = await _roleManager.Roles.ToListAsync();

            return roles.Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name!
            }).ToList();
        }

        public async Task<List<RoleDto>> GetRolesByUserIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return new List<RoleDto>();

            var roles = await _userManager.GetRolesAsync(user);

            return roles.Select(x => new RoleDto { Name = x }).ToList();
        }
    }
}
