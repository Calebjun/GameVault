using System.ComponentModel.DataAnnotations;

namespace GameVault.WebClient.Models;

/// <summary>
/// Register form. Posted to POST /api/auth/register
/// </summary>
public class RegisterViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;
    
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required, DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Gamer|Admin)$", ErrorMessage = "Role must be Gamer or Admin.")]
    public string Role { get; set; } = "Gamer";
}

/// <summary>
/// Login form. Posted to POST /api/auth/login
/// </summary>
public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Page to return to after a 401 redirect</summary>
    public string? ReturnUrl { get; set; }
}