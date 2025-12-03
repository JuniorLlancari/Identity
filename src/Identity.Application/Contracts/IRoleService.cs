using Identity.Application.DTOs;

namespace Identity.Application.Contracts
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetRolesAsync();
        Task<List<RoleDto>> GetRolesByUserIdAsync(string userId);

    }
}
