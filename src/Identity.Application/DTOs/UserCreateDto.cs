using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.DTOs
{
    public class UserCreateDto
    {
        public UserCreateDto(string? username, string? password, string? firstName, string? lastName, string? fullName)
        {
            Username = username;
            Password = password;
            FirstName = firstName;
            LastName = lastName;
            FullName = fullName;    
        }

        public string? Username { get; set; }  
        public string? Password { get; set; }       
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }

        public string Rol { get; set; }

    }

     

}
