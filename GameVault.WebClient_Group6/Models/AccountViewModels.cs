using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace GameVault.WebClient.Models;

/// <Summary>
/// register Form. Posted to POST /api/auth/register.
/// </Summary>
public class RegisterViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Gamer|Admin)$", ErrorMessage = "Role must be a Gamer or Admin")]
    public string Role { get; set; } = "Gamer";
}

/// <Summary>
/// Login Form. Posted to POST /api/auth/login.
/// </Summary>
public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    ///<summary>Page to return to after a 401 redirect</summary>
    public string? ReturnUrl { get; set; }
}