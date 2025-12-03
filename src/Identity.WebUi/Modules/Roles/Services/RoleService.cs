using Identity.WebUi.Models;
using Identity.WebUi.Modules.Roles.Models;
using Identity.WebUi.Proxy.Implementation;

namespace Identity.WebUi.Modules.Roles.Services
{
    public class RoleService : RestBase, IRoleService
    {
        public RoleService(HttpClient httpClient)
            : base("api/role", httpClient)
        {
        }

        public async Task<Result<List<RoleDto>>> GetRoles()
        {
            return await SendAsync<Result<List<RoleDto>>>("");
        }
    }
}
