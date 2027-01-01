namespace Veyra.ApiService.Tests.Features.Hosting;

using System.Net;
using Microsoft.AspNetCore.Http;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.ServiceDefaults;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that only the proxy that knows the key decides the client address and scheme.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class ReverseProxyTrustTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The address the proxy reports.
	/// </summary>
	private const string ClientAddress = "203.0.113.1";

	/// <summary>
	/// Another address the proxy reports.
	/// </summary>
	private const string OtherClientAddress = "203.0.113.2";
	#endregion

	#region Forwarded Header Tests
	/// <summary>
	/// Verifies that the forwarded address and scheme are taken with the key, and that the key goes no further.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Request_WithProxyKey_TakesAddressAndScheme()
	{
		await using var api = CreateApi();

		var context = await SendAsync(api, ClientAddress, ProductionHost.ProxyKey);

		Assert.Equal(IPAddress.Parse(ClientAddress), context.Connection.RemoteIpAddress);
		Assert.Equal("https", context.Request.Scheme);
		Assert.False(context.Request.Headers.ContainsKey(ReverseProxyDefaultsExtensions.KeyHeaderName));
	}

	/// <summary>
	/// Verifies that without the key, or with another one, the forwarded values are ignored.
	/// </summary>
	/// <param name="key">The key that the sender presents.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData(null)]
	[InlineData("wrong-key")]
	public async Task Request_WithoutProxyKey_KeepsTheConnectionValues(string? key)
	{
		await using var api = CreateApi();

		var context = await SendAsync(api, ClientAddress, key);

		Assert.Equal(IPAddress.Loopback, context.Connection.RemoteIpAddress);
		Assert.Equal("http", context.Request.Scheme);
	}
	#endregion

	#region Rate Limit Tests
	/// <summary>
	/// Verifies that two clients behind the trusted proxy do not share a limit.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task CreateChallenge_TwoClientsBehindProxy_AreLimitedApart()
	{
		await using var api = CreateApi();

		Assert.Equal(StatusCodes.Status200OK, (await SendAsync(api, ClientAddress, ProductionHost.ProxyKey)).Response.StatusCode);
		Assert.Equal(StatusCodes.Status429TooManyRequests, (await SendAsync(api, ClientAddress, ProductionHost.ProxyKey)).Response.StatusCode);
		Assert.Equal(StatusCodes.Status200OK, (await SendAsync(api, OtherClientAddress, ProductionHost.ProxyKey)).Response.StatusCode);
	}

	/// <summary>
	/// Verifies that a sender without the key cannot escape its limit by naming other addresses.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task CreateChallenge_ForgedAddressWithoutKey_SharesTheLimit()
	{
		await using var api = CreateApi();

		Assert.Equal(StatusCodes.Status200OK, (await SendAsync(api, ClientAddress, key: null)).Response.StatusCode);
		Assert.Equal(StatusCodes.Status429TooManyRequests, (await SendAsync(api, OtherClientAddress, key: null)).Response.StatusCode);
	}
	#endregion

	#region Startup Tests
	/// <summary>
	/// Verifies that a Production host without a key does not start.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_ProductionWithoutKey_Fails()
	{
		var settings = ProductionHost.Settings();
		settings["ReverseProxy:Key"] = string.Empty;
		await using var api = ProductionHost.Create(await server.CreateEmptyDatabaseAsync(), settings);

		var error = Assert.ThrowsAny<Exception>(() => api.CreateClient());

		Assert.Contains("reverse proxy trust", error.ToString(), StringComparison.Ordinal);
	}
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Requests a sign-in challenge as the proxy would forward it.
	/// </summary>
	/// <param name="api">The host.</param>
	/// <param name="address">The forwarded client address.</param>
	/// <param name="key">The presented key, or none.</param>
	/// <returns>The request and its answer as the pipeline left them.</returns>
	private static Task<HttpContext> SendAsync(ApiFactory api, string address, string? key) =>
		api.Server.SendAsync(context =>
		{
			context.Request.Method = HttpMethod.Post.Method;
			context.Request.Scheme = "http";
			context.Request.Path = "/api/v1/sessions/challenges";
			context.Request.Headers["X-Forwarded-For"] = address;
			context.Request.Headers["X-Forwarded-Proto"] = "https";
			if (key is not null)
			{
				context.Request.Headers[ReverseProxyDefaultsExtensions.KeyHeaderName] = key;
			}

			context.Connection.RemoteIpAddress = IPAddress.Loopback;
		});

	/// <summary>
	/// Creates a host that trusts the test key and allows one sign-in request per address.
	/// </summary>
	/// <returns>The host.</returns>
	private ApiFactory CreateApi() => server.CreateApi(new Dictionary<string, string?>(StringComparer.Ordinal)
	{
		["RateLimits:SignInPermits"] = "1",
		["ReverseProxy:Key"] = ProductionHost.ProxyKey,
	});
	#endregion
}
