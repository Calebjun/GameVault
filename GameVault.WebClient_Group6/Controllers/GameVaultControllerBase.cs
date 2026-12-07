// Author: Layan Khalaf
// Purpose: Shared 401 / 403 handling for every MVC controller that calls the API (requirement 9).

using System.Net;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.WebClient.Controllers;

/// <summary>
/// Base class for the Games, Studios and Account controllers.
/// 401 Unauthorized goes to the Login page, 403 Forbidden shows a red TempData banner.
/// </summary>
public abstract class GameVaultControllerBase : Controller
{
    /// <summary>
    /// Decides what the user sees when an API call did not succeed.
    /// </summary>
    /// <param name="result">The failed API result.</param>
    /// <param name="fallback">Where to go for 403, 404 and other errors.</param>
    protected IActionResult HandleFailure(ApiResult result, IActionResult fallback)
    {
        switch (result.StatusCode)
        {
            case HttpStatusCode.Unauthorized:
                // 401: not logged in, or the JWT expired.
                HttpContext.Session.Clear();
                TempData["Error"] = "401 Unauthorized: please log in to continue.";
                return RedirectToAction("Login", "Account", new { returnUrl = ReturnUrlForLogin() });

            case HttpStatusCode.Forbidden:
                // 403: logged in, but the role is not allowed.
                TempData["Error"] = "403 Forbidden: Admin role required!";
                return fallback;

            case HttpStatusCode.NotFound:
                TempData["Error"] = "404 Not Found: that record does not exist.";
                return fallback;

            default:
                TempData["Error"] = result.Error ?? $"The API returned {(int)result.StatusCode}.";
                return fallback;
        }
    }

    /// <summary>
    /// After login, return the user to the page they were on (GET requests only).
    /// </summary>
    private string? ReturnUrlForLogin() =>
        HttpMethods.IsGet(Request.Method) ? $"{Request.Path}{Request.QueryString}" : null;
}