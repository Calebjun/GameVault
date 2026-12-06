// Author: Alison
// Purpose: Domain model for AppUser entity in GameVault application.

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GameVault.Api.Models;

/// <summary>
/// Represents an app user in the GameVault application.
/// Inherits Id, UserName, Email, PassWordHash, and SecurityStamp from IdentityUser.
/// </summary>
public class AppUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; }
}