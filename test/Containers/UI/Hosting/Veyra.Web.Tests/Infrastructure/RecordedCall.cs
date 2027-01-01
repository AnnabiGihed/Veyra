namespace Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one request that reached the fake API.
/// </summary>
/// <param name="Method">The HTTP method.</param>
/// <param name="Path">The path with its query.</param>
/// <param name="Body">The body, or an empty text.</param>
/// <param name="Bearer">The bearer token, or nothing.</param>
/// <param name="ForwardedFor">The forwarded client address, or nothing.</param>
/// <param name="ProxyKey">The proxy key, or nothing.</param>
public sealed record RecordedCall(string Method, string Path, string Body, string? Bearer, string? ForwardedFor, string? ProxyKey);
