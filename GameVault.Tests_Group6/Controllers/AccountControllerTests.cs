// Author: Layan Khalaf
// Purpose: Unit tests for the MVC client's AccountController (requirement 10):
//          login saves the JWT in Session, a failed login stays on the form, logout clears Session.

using System.Net;
using GameVault.Tests.Helpers;
using GameVault.WebClient.Controllers;
using GameVault.WebClient.Infrastructure;
using GameVault.WebClient.Models;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

// Moq fakes IGameVaultApiService, so login/register never call the real API

namespace GameVault.Tests.Controllers;

public class AccountControllerTests
{
    private readonly Mock<IGameVaultApiService> _api = new();

    private AccountController CreateController(string method = "POST") =>
        new AccountController(_api.Object).WithContext(method, "/Account/Login");

    private static LoginViewModel Login(string? returnUrl = null) =>
        new() { Email = "admin@gv.com", Password = "Pass123!", ReturnUrl = returnUrl };

    // Login
    // successful login stores the JWT, email and role in Session
    [Fact]
    public async Task Login_Success_SavesTokenEmailAndRoleInSession()
    {
        var token = TestHelper.FakeJwt(new Dictionary<string, object> { ["email"] = "admin@gv.com", ["role"] = "Admin" });
        _api.Setup(a => a.LoginAsync(It.IsAny<LoginViewModel>()))
            .ReturnsAsync(new ApiResult<string> { Success = true, StatusCode = HttpStatusCode.OK, Data = token });
        var controller = CreateController();

        var result = await controller.Login(Login());

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Games", redirect.ControllerName);

        var session = controller.HttpContext.Session;
        Assert.Equal(token, session.GetString(SessionKeys.Token));
        Assert.Equal("admin@gv.com", session.GetString(SessionKeys.Email));
        Assert.Equal("Admin", session.GetString(SessionKeys.Role));
    }

    // after login, go back to the page the user came from
    [Fact]
    public async Task Login_Success_WithLocalReturnUrl_GoesBackThere()
    {
        _api.Setup(a => a.LoginAsync(It.IsAny<LoginViewModel>()))
            .ReturnsAsync(new ApiResult<string> { Success = true, StatusCode = HttpStatusCode.OK, Data = "a.b.c" });
        var controller = CreateController();
        var url = new Mock<IUrlHelper>();
        url.Setup(u => u.IsLocalUrl("/Games/Details/3")).Returns(true);
        controller.Url = url.Object;

        var result = await controller.Login(Login("/Games/Details/3"));

        Assert.Equal("/Games/Details/3", Assert.IsType<RedirectResult>(result).Url);
    }

    [Fact]
    public async Task Login_Success_WithExternalReturnUrl_IsIgnored()
    {
        // Open redirect protection,  never send the user to another website
        _api.Setup(a => a.LoginAsync(It.IsAny<LoginViewModel>()))
            .ReturnsAsync(new ApiResult<string> { Success = true, StatusCode = HttpStatusCode.OK, Data = "a.b.c" });
        var controller = CreateController();
        var url = new Mock<IUrlHelper>();
        url.Setup(u => u.IsLocalUrl(It.IsAny<string>())).Returns(false);
        controller.Url = url.Object;

        var result = await controller.Login(Login("https://evil.example.com"));

        Assert.Equal("Games", Assert.IsType<RedirectToActionResult>(result).ControllerName);
    }

    // wrong password: stay on the form, nothing saved in Session
    [Fact]
    public async Task Login_Api401_ReturnsView_WithInvalidCredentialsMessage()
    {
        _api.Setup(a => a.LoginAsync(It.IsAny<LoginViewModel>()))
            .ReturnsAsync(new ApiResult<string> { Success = false, StatusCode = HttpStatusCode.Unauthorized });
        var controller = CreateController();

        var result = await controller.Login(Login());

        Assert.IsType<ViewResult>(result);
        Assert.Equal("Invalid email or password.", controller.ModelState[string.Empty]!.Errors[0].ErrorMessage);
        Assert.Null(controller.HttpContext.Session.GetString(SessionKeys.Token));
    }

    // empty form never reaches the API
    [Fact]
    public async Task Login_InvalidModel_DoesNotCallApi()
    {
        var controller = CreateController();
        controller.ModelState.AddModelError("Email", "Required");

        var result = await controller.Login(new LoginViewModel());

        Assert.IsType<ViewResult>(result);
        _api.Verify(a => a.LoginAsync(It.IsAny<LoginViewModel>()), Times.Never);
    }

    // Logout

    // logout removes the JWT and everything else from Session
    [Fact]
    public void Logout_ClearsSession_AndRedirectsHome()
    {
        var controller = CreateController();
        controller.HttpContext.Session.SetString(SessionKeys.Token, "a.b.c");
        controller.HttpContext.Session.SetString(SessionKeys.Role, "Admin");

        var result = controller.Logout();

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Home", redirect.ControllerName);
        Assert.Empty(controller.HttpContext.Session.Keys);
    }

    // Register

    // new account  go to the Login page
    [Fact]
    public async Task Register_Success_RedirectsToLogin()
    {
        _api.Setup(a => a.RegisterAsync(It.IsAny<RegisterViewModel>()))
            .ReturnsAsync(new ApiResult { Success = true, StatusCode = HttpStatusCode.OK });
        var controller = CreateController();

        var result = await controller.Register(new RegisterViewModel
        {
            FullName = "Layan", Email = "layan@gv.com", Password = "Pass123!", Role = "Gamer"
        });

        Assert.Equal(nameof(AccountController.Login), Assert.IsType<RedirectToActionResult>(result).ActionName);
    }

    // 400 from the API for example email taken shows on the form
    [Fact]
    public async Task Register_Api400_ReturnsView_WithApiError()
    {
        _api.Setup(a => a.RegisterAsync(It.IsAny<RegisterViewModel>()))
            .ReturnsAsync(new ApiResult { Success = false, StatusCode = HttpStatusCode.BadRequest, Error = "Email already taken." });
        var controller = CreateController();

        var result = await controller.Register(new RegisterViewModel { Email = "taken@gv.com" });

        Assert.IsType<ViewResult>(result);
        Assert.Equal("Email already taken.", controller.ModelState[string.Empty]!.Errors[0].ErrorMessage);
    }
}
