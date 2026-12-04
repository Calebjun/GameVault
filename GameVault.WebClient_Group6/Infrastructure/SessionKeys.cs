namespace GameVault.WebClient.Infrastructure;

/// <summary>
/// Keys for values stored in HttpContext.Session after login.
/// API service reads Token from here
/// </summary>
public static class SessionKeys
{
    public const string Token = "GameVault.JWT";
    public const string Email = "GameVault.Email";
    public const string Role = "GameVault.Role";
}
