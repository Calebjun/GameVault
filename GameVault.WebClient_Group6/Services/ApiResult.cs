using System.Net;

namespace GameVault.WebClient.Services;

/// <Summary>
/// Outcome of an API call. Controllers read StatusCode to decide between
/// redirect-to-login (401), the TempData banner (403), and form errors (400)
/// </Summary>
public class ApiResult
{
    public bool Success { get; init; }

    public HttpStatusCode StatusCode { get; init; }

    /// <summary>Error text from the API response body, if any.</summary>
    public string? Error { get; init; }

    public static ApiResult Ok(HttpStatusCode code = HttpStatusCode.OK) =>
        new() { Success = true, StatusCode = code };

    public static ApiResult Fail(HttpStatusCode code, string? error = null) =>
        new() { Success = false, StatusCode = code, Error = error };
}

/// <summary>
/// Outcome of an API call that returns data.
/// </summary>
public class ApiResult<T> : ApiResult
{
    public T? Data { get; init; }

    public static ApiResult<T> Ok(T data, HttpStatusCode code = HttpStatusCode.OK) =>
        new() { Success = true, StatusCode = code, Data = data };

    public static new ApiResult<T> Fail(HttpStatusCode code, string? error = null) =>
        new() { Success = false, StatusCode = code, Error = error };
}
