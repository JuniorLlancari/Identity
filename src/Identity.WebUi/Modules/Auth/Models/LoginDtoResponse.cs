namespace Identity.WebUi.Modules.Auth.Models;

public class LoginDtoResponse 
{
    public string AccessToken { get; set; } = default!;
    public int ExpiresIn { get; set; }
    public string TokenType { get; set; } = default!;
    public string Scope { get; set; } = default!;

}
