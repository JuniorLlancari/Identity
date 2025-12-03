using Identity.WebUi.Models;
using Identity.WebUi.Modules.Roles.Models;

namespace Identity.WebUi.Modules.Roles.Services
{
    public interface IRoleService
    {
        Task<Result<List<RoleDto>>> GetRoles();
    }
}
 