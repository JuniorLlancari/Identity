using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Identity.WebUi.Modules.Auth.Models;

public class LoginDtoRequest
{
    public string Username { get; set; } 
    public string Password { get; set; }
}