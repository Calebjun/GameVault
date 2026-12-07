// Author: Layan Khalaf
// Purpose: Result of one call to the GameVault Web API
// layan fix: removed the stray "qa" typo from the Purpose comment

using System.Net;

namespace GameVault.WebClient.Services;

/// <summary>
/// What came back from one API call: did it work, which status code, and the error text.
/// </summary>
public class ApiResult
{
    /// <summary>True when the API answered 200, 201 or 204.</summary>
    public bool Success { get; set; }

    /// <summary>The HTTP status code (200, 201, 204, 400, 401, 403, 404...).</summary>
    public HttpStatusCode StatusCode { get; set; }

    /// <summary>Error message from the API, or null when it worked.</summary>
    public string? Error { get; set; }
}

/// <summary>
/// Same as ApiResult, but also carries the data the API sent back (for example a list of games).
/// </summary>
public class ApiResult<T> : ApiResult
{
    /// <summary>The JSON body turned into a C# object.</summary>
    public T? Data { get; set; }
}