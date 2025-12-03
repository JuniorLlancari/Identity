using Identity.WebUi.Modules.Roles.Models;

namespace Identity.WebUi.Modules.Usuario.Models;

 

public class UserDto
{
    public string Id { get; set; }
    public string Password { get; set; } = string.Empty;
    public string Username { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? FullName { get; set; }
    public List<RoleDto> Roles { get; set; }


}