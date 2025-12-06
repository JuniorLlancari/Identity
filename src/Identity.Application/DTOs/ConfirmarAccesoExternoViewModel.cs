using System.ComponentModel.DataAnnotations;

namespace Identity.Application.DTOs
{
    public class ConfirmarAccesoExternoViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
