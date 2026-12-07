// Author: Layan Khalaf
// Purpose: Small fakes shared by the unit tests (requirement 10):
//          an in-memory Session, a TempData provider, and a helper that gives a
//          controller a working HttpContext (Session + TempData) without running the web app.
// layan: new file for requirement 10 - every test file uses these helpers

using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace GameVault.Tests.Helpers;

/// <summary>
/// A Session that lives in a Dictionary. The real one needs the whole ASP.NET Core pipeline.
/// GetString / SetString (extension methods) work on top of Set / TryGetValue.
/// </summary>
public class FakeSession : ISession
{
    // layan: the "session" data is just a Dictionary in memory
    private readonly Dictionary<string, byte[]> _store = new();

    public bool IsAvailable => true;
    public string Id { get; } = Guid.NewGuid().ToString();
    public IEnumerable<string> Keys => _store.Keys;

    public void Clear() => _store.Clear();
    public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public void Remove(string key) => _store.Remove(key);
    public void Set(string key, byte[] value) => _store[key] = value;
    public bool TryGetValue(string key, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out byte[]? value) =>
        _store.TryGetValue(key, out value);
}

/// <summary>TempData provider that keeps nothing between requests (enough for unit tests).</summary>
public class FakeTempDataProvider : ITempDataProvider
{
    // layan: returns an empty dictionary so TempData["Error"] / TempData["Success"] work in tests
    public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
    public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
}

public static class TestHelper
{
    /// <summary>
    /// Gives the controller an HttpContext with a FakeSession and TempData,
    /// so HttpContext.Session, TempData and Request work inside the action.
    /// </summary>
    public static T WithContext<T>(this T controller, string method = "GET", string path = "/")
        where T : Controller
    {
        // layan: fake request (GET or POST) with our fake Session
        var httpContext = new DefaultHttpContext { Session = new FakeSession() };
        httpContext.Request.Method = method;
        httpContext.Request.Path = path;

        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());
        return controller;
    }

    /// <summary>
    /// Builds a fake (unsigned) JWT: header.payload.signature, each part Base64Url.
    /// JwtPayloadReader only reads the payload, so the signature can be anything.
    /// </summary>
    public static string FakeJwt(object payload)
    {
        // layan: Base64Url = Base64 without "=" and with - and _ instead of + and /
        static string B64Url(string text) =>
            Convert.ToBase64String(Encoding.UTF8.GetBytes(text))
                .TrimEnd('=').Replace('+', '-').Replace('/', '_');

        return $"{B64Url("{\"alg\":\"HS256\",\"typ\":\"JWT\"}")}.{B64Url(JsonSerializer.Serialize(payload))}.signature";
    }
}
