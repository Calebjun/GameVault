using System.Net;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.WebClient.Controllers;

/// <summary>
/// Shared error handling for evey page that calls the API
/// 401 -> clear session and redirect to login
/// 403 -> TempData error banner, but stay in app
/// </summary>
public abstract class GamevaultControllerBase : Controller
{
    /// <summary>
    /// turns a failed API result into the right response
    /// </summary>
    /// <param name="result">The failed API result</param>
    /// <param name="fallback">Where to send the user for 403, 404 and other errors</param>
    protected IActionResult HandleFailure(ApiResult result, IActionResult fallback)
    {
        switch (result.StatusCode)
        {
            case HttpStatusCode.Unauthorized:
                HttpContext.Session.Clear();
                TempData["Error"] = "401 Unauthorized: Please log in to continue.";
                // Only GET pages are safe to return to after login
                var returnUrl = HttpMethods.IsGet(Request.Method) ? Request.Path + Request.QueryString : null;
                return RedirectToAction("Login", "Account", new { returnUrl });

            case HttpStatusCode.Forbidden:
                TempData["Error"] = "403 Forbidden: this action requires the Admin role.";
                return fallback;

            case HttpStatusCode.NotFound:
                TempData["Error"] = "404 Not Found: that record does not exist.";
                return fallback;

            default:
                TempData["Error"] = result.Error ?? $"The API returned {(int)result.StatusCode}.";
                return fallback;
        }
    }
}