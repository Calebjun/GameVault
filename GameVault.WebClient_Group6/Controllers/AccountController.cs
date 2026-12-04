using System.Net;
using GameVault.WebClient.Models;
using GameVault.WebClient.Infrastructure;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;
using GameVault.WebClient.Controllers;

namespace GameVault.WebClient.Controllers;

/// <Summary> 
/// Web Page 2: Register, Login and Logout.
/// </Summary>
public class AccountController : GamevaultControllerBase
{
    private readonly IGameVaultApiService _api;

    public AccountController(IGameVaultApiService api) => _api = api;

    /// <summary>Show the Register form.</summary>
    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());
    
    /// <summary>Posts the form to POST /api/auth/register</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _api.RegisterAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? $"Registration failed ({(int)result.StatusCode}).");
            return View(model);
        }

        TempData["Success"] = $"Account created for {model.Email} as {model.Role}. Please Log in.";
        return RedirectToAction(nameof(Login));
    }

    /// <summary>Shows the Login form.</summary>
    [HttpGet]
    public IActionResult Login(string? returnUrl) => View(new LoginViewModel { ReturnUrl = returnUrl });

    /// <summary>Posts to POST /api/auth/login and saves the JWT in Session</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _api.LoginAsync(model);
        if (!result.Success || string.IsNullOrEmpty(result.Data))
        {
            var message = result.StatusCode == HttpStatusCode.Unauthorized
                ? "Invalid email or password."
                : result.Error ?? $"Login failed ({(int)result.StatusCode}).";
            ModelState.AddModelError(string.Empty, message);
            return View(model);
        }

        var token = result.Data;
        var (email, role) = JwtPayloadReader.Read(token);

        HttpContext.Session.SetString(SessionKeys.Token, token);
        HttpContext.Session.SetString(SessionKeys.Email, email ?? model.Email);
        HttpContext.Session.SetString(SessionKeys.Role, role ?? "unknown");

        TempData["Success"] = $"Logged in as {email ?? model.Email} ({role ?? "no role"}).";

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Games");
    }

    /// <summary>Clears the Session which removes the JWT.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Success"] = "You have logged out.";
        return RedirectToAction("Index", "Home");
    }
}

    
