// Author: Utsah
// Purpose: Data transfer objects for authentication: RegisterDto, LoginDto, and AuthResponseDto (JWT and user info returned on login).

using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.DTOs
{
    /// <summary>Payload for POST /api/auth/register.</summary>
    public class RegisterDto
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required, RegularExpression("^(Gamer|Admin)$", ErrorMessage = "Role must be Gamer or Admin.")]
        public string Role { get; set; } = string.Empty;
    }

    /// <summary>Payload for POST /api/auth/login.</summary>
    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>Returned by login: the JWT plus display info for the MVC status badge.</summary>
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}