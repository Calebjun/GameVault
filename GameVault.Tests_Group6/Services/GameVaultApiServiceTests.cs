// Author: Layan Khalaf
// Purpose: Unit tests for GameVaultApiService (requirement 10).
//          Moq fakes the HttpMessageHandler, so no real API is called. We check that
//          the JWT from Session is sent as "Authorization: Bearer <token>" and that
//          status codes / error messages come back correctly in ApiResult.

using System.Net;
using System.Text;
using GameVault.Tests.Helpers;
using GameVault.WebClient.Infrastructure;
using GameVault.WebClient.Models;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Http;
using Moq;
using Moq.Protected;

namespace GameVault.Tests.Services;

public class GameVaultApiServiceTests
{
    private readonly Mock<HttpMessageHandler> _handler = new();
    private readonly DefaultHttpContext _httpContext = new() { Session = new FakeSession() };
    private HttpRequestMessage? _sentRequest;   // the request the service sent (captured by the mock)

    /// <summary>
    /// Builds the service with a mocked IHttpClientFactory and IHttpContextAccessor.
    /// Every request returns the given status code and JSON body.
    /// </summary>
    private GameVaultApiService CreateService(HttpStatusCode status, string body = "")
    {
        // HttpClient calls the protected SendAsync of its handler -> Moq.Protected sets it up
        _handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => _sentRequest = request)
            .ReturnsAsync(() => new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });

        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(f => f.CreateClient(GameVaultApiService.ClientName))
               .Returns(() => new HttpClient(_handler.Object) { BaseAddress = new Uri("https://localhost:7001/") });

        var accessor = new Mock<IHttpContextAccessor>();
        accessor.Setup(a => a.HttpContext).Returns(_httpContext);

        return new GameVaultApiService(factory.Object, accessor.Object);
    }

    // the JWT in Session is sent as Authorization: Bearer <token>
    [Fact]
    public async Task GetGamesAsync_AttachesBearerTokenFromSession()
    {
        // Arrange a token is in Session as if the user logged in
        _httpContext.Session.SetString(SessionKeys.Token, "abc.def.ghi");
        var service = CreateService(HttpStatusCode.OK, "[]");

        // Act
        await service.GetGamesAsync();

        // Assert
        Assert.NotNull(_sentRequest);
        Assert.Equal("Bearer", _sentRequest!.Headers.Authorization?.Scheme);
        Assert.Equal("abc.def.ghi", _sentRequest.Headers.Authorization?.Parameter);
        Assert.Equal("/api/games", _sentRequest.RequestUri!.AbsolutePath);
    }

    // not logged in  ,no Authorization header, API answers 401
    [Fact]
    public async Task GetGamesAsync_NoTokenInSession_SendsNoAuthorizationHeader()
    {
        var service = CreateService(HttpStatusCode.Unauthorized);

        var result = await service.GetGamesAsync();

        Assert.Null(_sentRequest!.Headers.Authorization);
        Assert.False(result.Success);
        Assert.Equal(HttpStatusCode.Unauthorized, result.StatusCode);
    }

    // API JSON camelCase is read into GameDto PascalCase
    [Fact]
    public async Task GetGamesAsync_Success_ReadsCamelCaseJsonIntoData()
    {
        // The API sends camelCase ("title"); GameDto uses PascalCase ("Title")
        var json = "[{\"id\":1,\"title\":\"Hades\",\"genre\":\"Roguelike\",\"releaseYear\":2020,\"price\":24.99,\"gameStudioId\":2}]";
        var service = CreateService(HttpStatusCode.OK, json);

        var result = await service.GetGamesAsync();

        Assert.True(result.Success);
        var game = Assert.Single(result.Data!);
        Assert.Equal("Hades", game.Title);
        Assert.Equal(2020, game.ReleaseYear);
        Assert.Equal(24.99m, game.Price);
    }

    // 400: the API's message  becomes result.Error
    [Fact]
    public async Task CreateGameAsync_Api400_ReturnsMessageFromBody()
    {
        var service = CreateService(HttpStatusCode.BadRequest, "{\"message\":\"Studio 9 does not exist.\"}");

        var result = await service.CreateGameAsync(new GameDto { Title = "X", GameStudioId = 9 });

        Assert.False(result.Success);
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Equal("Studio 9 does not exist.", result.Error);
        Assert.Equal(HttpMethod.Post, _sentRequest!.Method);
    }

    // 403 with an empty body  Error = "403 Forbidden"
    [Fact]
    public async Task DeleteGameAsync_Api403WithEmptyBody_ReturnsStatusTextAsError()
    {
        var service = CreateService(HttpStatusCode.Forbidden);

        var result = await service.DeleteGameAsync(3);

        Assert.False(result.Success);
        Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
        Assert.Equal("403 Forbidden", result.Error);
        Assert.Equal(HttpMethod.Delete, _sentRequest!.Method);
        Assert.Equal("/api/games/3", _sentRequest.RequestUri!.AbsolutePath);
    }

    // 404: the error body is never turned into a GameDto
    [Fact]
    public async Task GetGameAsync_Api404_DataIsNull()
    {
        var service = CreateService(HttpStatusCode.NotFound);

        var result = await service.GetGameAsync(999);

        Assert.False(result.Success);
        Assert.Null(result.Data);   // an error body is never turned into a GameDto
    }

    // a genre with a space is made safe for the URL
    [Fact]
    public async Task GetGamesByGenreAsync_EscapesTheGenreInTheUrl()
    {
        var service = CreateService(HttpStatusCode.OK, "[]");

        await service.GetGamesByGenreAsync("Action RPG");

        Assert.Equal("/api/games/genre/Action%20RPG", _sentRequest!.RequestUri!.AbsolutePath);
    }

    // login keeps only the token from the API's answer
    [Fact]
    public async Task LoginAsync_Success_ReturnsTokenFromBody()
    {
        var service = CreateService(HttpStatusCode.OK,
            "{\"token\":\"jwt-123\",\"email\":\"a@b.com\",\"fullName\":\"A\",\"role\":\"Gamer\"}");

        var result = await service.LoginAsync(new LoginViewModel { Email = "a@b.com", Password = "secret1" });

        Assert.True(result.Success);
        Assert.Equal("jwt-123", result.Data);
        Assert.Equal("/api/auth/login", _sentRequest!.RequestUri!.AbsolutePath);
    }

    // wrong password  not successful, no token
    [Fact]
    public async Task LoginAsync_Api401_IsNotSuccess()
    {
        var service = CreateService(HttpStatusCode.Unauthorized, "{\"message\":\"Invalid email or password.\"}");

        var result = await service.LoginAsync(new LoginViewModel { Email = "a@b.com", Password = "wrong" });

        Assert.False(result.Success);
        Assert.Null(result.Data);
        Assert.Equal("Invalid email or password.", result.Error);
    }
}
