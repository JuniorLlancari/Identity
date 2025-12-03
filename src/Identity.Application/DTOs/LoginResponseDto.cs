namespace Identity.Application.DTOs
{
    public class LoginResponseDto
    {

        public string AccessToken { get; set; } = default!;

        public int ExpiresIn { get; set; }

        public string TokenType { get; set; } = default!;

        public string Scope { get; set; } = default!;
    }


}
