using System.ComponentModel.DataAnnotations;

namespace SmartClinic.API.DTOs
{
    public class AuthDtos
    {

    }

    public class RegisterDto
    {
        [Required]
        public string FullName { get; set; } = "";
        
        [Required,EmailAddress]
        public string Email { get; set; } = "";

        [Required, MinLength(6)]
        public string Password { get; set; } = "";

        public string? Phone { get; set; }
    }

    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";
        [Required, MinLength(6)]
        public string Password { get; set; } = ""; 
    }
    public class AuthResponseDto
    {
        public string Token { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
    }
}
