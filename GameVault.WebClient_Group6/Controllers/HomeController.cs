using Microsoft.AspNetCore.Mvc;

namespace GameVault.WebClient.Controllers;

/// <summary>
/// Landing page controller. Owner: Caleb (Part A).
/// </summary>
public class HomeController : Controller
{
    /// <summary>Shows the landing page.</summary>
    public IActionResult Index() => View();

    /// <summary>Shows the error page.</summary>
    public IActionResult Error() => View();
}
