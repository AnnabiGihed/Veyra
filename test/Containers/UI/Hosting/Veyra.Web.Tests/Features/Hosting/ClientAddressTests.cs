namespace Veyra.Web.Tests.Features.Hosting;

using System.Net;
using Microsoft.AspNetCore.Http;
using Veyra.ServiceDefaults;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that the API counts the sign-in calls against the visitor and not against the web host, under
///               the API's own trust rule.
/// </summary>
public sealed class ClientAddressTests
{
	#region Constants
	/// <summary>
	/// The visitor address the trusted proxy forwards, from a documentation address range.
	/// </summary>
	private const string Visitor = "203.0.113.9";

	/// <summary>
	/// An address forwarded by a caller without the proxy key, which must be ignored.
	/// </summary>
	private const string Forged = "198.51.100.1";

	/// <summary>
	/// The API call that asks for a sign-in challenge.
	/// </summary>
	private const string Challenges = "POST api/v1/sessions/challenges";
	#endregion

	#region Forwarding Tests
	/// <summary>
	/// The challenge is counted against the address the web host sees.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_FromABrowser_IsCountedAgainstItsAddress()
	{
		var seen = await StartSignInAsync(hasProxyKey: false);

		Assert.Equal((Challenges, Visitor), seen);
	}

	/// <summary>
	/// An address that the browser claims itself is not passed on.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_WithAForgedHeader_IsCountedAgainstTheConnection()
	{
		var seen = await StartSignInAsync(hasProxyKey: false, forwarded: Forged);

		Assert.Equal((Challenges, Visitor), seen);
	}

	/// <summary>
	/// Behind the proxy, the address the proxy reports is passed on.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_ThroughTheProxy_IsCountedAgainstTheForwardedAddress()
	{
		var seen = await StartSignInAsync(hasProxyKey: true, forwarded: Forged);

		Assert.Equal((Challenges, Forged), seen);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Starts one sign-in and tells what the API saw.
	/// </summary>
	/// <param name="hasProxyKey">Whether the request comes from the proxy.</param>
	/// <param name="forwarded">The forwarded address the request claims, or nothing.</param>
	/// <returns>The call and its address.</returns>
	private static async Task<(string Route, string? Address)> StartSignInAsync(bool hasProxyKey, string? forwarded = null)
	{
		using var host = WebFactory.Production();
		var api = new TrustingApi((_, context) =>
			context.Response.WriteAsJsonAsync(new SignInChallenge("nonce-of-the-api", DateTimeOffset.UtcNow.AddMinutes(5))));
		await using var disposal = api.ConfigureAwait(false);
		await api.StartAsync().ConfigureAwait(false);
		host.ApiHandler = api.CreateHandler();
		await host.Server.SendAsync(context =>
		{
			context.Connection.RemoteIpAddress = IPAddress.Parse(Visitor);
			context.Request.Method = HttpMethod.Get.Method;
			context.Request.Scheme = "https";
			context.Request.Host = new HostString("admin.veyra.test");
			context.Request.Path = "/signin";
			if (forwarded is not null)
			{
				context.Request.Headers["X-Forwarded-For"] = forwarded;
			}

			if (hasProxyKey)
			{
				context.Request.Headers[ReverseProxyDefaultsExtensions.KeyHeaderName] = WebFactory.ProxyKey;
			}
		}).ConfigureAwait(false);
		return Assert.Single(api.Seen);
	}
	#endregion
}
