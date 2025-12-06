using Identity.Application.Contracts;
using Identity.Application.DTOs;
using Identity.Infraestructure.Configuration.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Identity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IAuthService authservice)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _authservice = authservice;
        }

        public IAuthService _authservice { get; }
 
  

 

 

    }
}
