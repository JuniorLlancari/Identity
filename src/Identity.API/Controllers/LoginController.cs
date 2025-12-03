using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Identity.API.Controllers
{
	[AllowAnonymous]
	[Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
         public IAuthService _authservice{ get; }

        public LoginController(IAuthService authservice)
        {
            _authservice = authservice;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            return  Ok(await _authservice.LoginAsync(request.Username, request.Password));           
        }
    }
}
