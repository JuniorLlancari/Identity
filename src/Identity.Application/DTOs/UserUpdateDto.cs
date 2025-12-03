namespace Identity.Application.DTOs
{
    public class UserUpdateDto
    {
        public UserUpdateDto(string id, string? username, string? firstName, string? lastName, string? fullName)
        {
            Id = id;
            Username = username;
            FirstName = firstName;
            LastName = lastName;
            FullName = fullName;
        }
        public string Id { get; set; }
        public string? Username { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? Rol { get; set; }
    }
}
