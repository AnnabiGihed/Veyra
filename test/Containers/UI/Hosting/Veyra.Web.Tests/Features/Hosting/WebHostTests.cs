namespace Veyra.Web.Tests.Features.Hosting;

using System.Net;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Veyra.ServiceDefaults;
using Veyra.Web.Features.Hosting;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what the web host offers without a sign-in, how it starts and what it trusts.
/// </summary>
public sealed class WebHostTests
{
	#region Anonymous Surface Tests
	/// <summary>
	/// No page shows anything before a sign-in.
	/// </summary>
	/// <param name="path">The page.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("/")]
	[InlineData("/ingredients")]
	[InlineData("/foods")]
	[InlineData("/recipes")]
	[InlineData("/stores")]
	[InlineData("/products")]
	[InlineData("/sources")]
	[InlineData("/observations")]
	[InlineData("/imports")]
	[InlineData("/audit")]
	[InlineData("/no-such-page")]
	[InlineData("/health")]
	public async Task Get_Anonymously_RedirectsToSignIn(string path)
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		using var response = await browser.GetAsync(new Uri(path, UriKind.Relative));

		Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
		Assert.Equal("/signin", response.Headers.Location?.AbsolutePath);
		Assert.Empty(host.Api.Calls);
	}

	/// <summary>
	/// The interactive connection is not open to anonymous visitors.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Negotiate_Anonymously_IsChallenged()
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		using var response = await browser.PostAsync(new Uri("/_blazor/negotiate?negotiateVersion=1", UriKind.Relative), content: null);

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	/// <summary>
	/// The public pages, the framework script and the probes answer without a sign-in and without the API.
	/// </summary>
	/// <param name="path">The path.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("/account-deletion")]
	[InlineData("/signin-failed")]
	[InlineData("/signed-out")]
	[InlineData("/not-configured")]
	[InlineData("/error")]
	[InlineData("/_framework/blazor.web.js")]
	[InlineData("/health/live")]
	[InlineData("/health/ready")]
	public async Task Get_PublicResource_Answers(string path)
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		using var response = await browser.GetAsync(new Uri(path, UriKind.Relative));

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Empty(host.Api.Calls);
	}

	/// <summary>
	/// The deletion page is plain markup that asks for nothing, so it cannot tell whether an account exists.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task AccountDeletion_IsStaticAndAsksNothing()
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		var page = await browser.GetStringAsync(new Uri("/account-deletion", UriKind.Relative));

		Assert.DoesNotContain("<input", page, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain("<!--Blazor:", page, StringComparison.Ordinal);
	}

	/// <summary>
	/// Without Google settings a development host says that sign-in is not configured and keeps every page closed.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_InDevelopmentWithoutGoogle_ExplainsIt()
	{
		using var host = new WebFactory(Environments.Development, new Dictionary<string, string>(StringComparer.Ordinal));
		using var browser = host.CreateBrowser();

		using var closed = await browser.GetAsync(new Uri("/", UriKind.Relative));
		using var signIn = await browser.GetAsync(new Uri("/signin", UriKind.Relative));
		var page = await browser.GetStringAsync(new Uri("/not-configured", UriKind.Relative));

		Assert.Equal("/signin", closed.Headers.Location?.AbsolutePath);
		Assert.Equal("/not-configured", signIn.Headers.Location?.OriginalString);
		Assert.Contains("not configured", page, StringComparison.OrdinalIgnoreCase);
	}
	#endregion

	#region Style Tests
	/// <summary>
	/// Every public page takes its look from the shared stylesheet and names the product, without inline styles.
	/// </summary>
	/// <param name="path">The page.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("/account-deletion")]
	[InlineData("/signin-failed")]
	[InlineData("/signed-out")]
	[InlineData("/not-configured")]
	[InlineData("/error")]
	public async Task PublicPage_HasTheSharedStyleAndHeader(string path)
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		var page = await browser.GetStringAsync(new Uri(path, UriKind.Relative));
		using var stylesheet = await browser.GetAsync(new Uri("/css/public.css", UriKind.Relative));

		Assert.Contains("href=\"css/public.css\"", page, StringComparison.Ordinal);
		Assert.Contains("<header class=\"public-header\">", page, StringComparison.Ordinal);
		Assert.Contains("Veyra", page, StringComparison.Ordinal);
		Assert.DoesNotContain("style=", page, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain("<style", page, StringComparison.OrdinalIgnoreCase);
		Assert.Equal(HttpStatusCode.OK, stylesheet.StatusCode);
	}

	/// <summary>
	/// Links of public pages load a whole page. Blazor would otherwise fetch the sign-in, follow it to Google, be stopped by
	/// the content security policy and waste one of the limited sign-in challenges.
	/// </summary>
	/// <param name="path">The page.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("/signin-failed")]
	[InlineData("/signed-out")]
	[InlineData("/error")]
	public async Task PublicPage_LinksAreNotEnhanced(string path)
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		var page = await browser.GetStringAsync(new Uri(path, UriKind.Relative));

		var start = page.IndexOf("data-enhance-nav=\"false\"", StringComparison.Ordinal);
		Assert.InRange(start, 0, page.IndexOf("<a ", StringComparison.Ordinal));
	}

	/// <summary>
	/// What a browser asks for by itself or from a script, such as its icon or the farewell of an open page after a
	/// sign-out, is refused and not sent to the sign-in, which would waste one of the limited sign-in challenges.
	/// </summary>
	/// <param name="method">The HTTP method.</param>
	/// <param name="path">The address.</param>
	/// <param name="destination">What the browser says the answer is for.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("GET", "/favicon.ico", "image")]
	[InlineData("POST", "/_blazor/disconnect", "empty")]
	[InlineData("GET", "/ingredients", "empty")]
	public async Task Request_ThatIsNoPageVisit_IsRefusedWithoutASignIn(string method, string path, string destination)
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();
		using var request = new HttpRequestMessage(new HttpMethod(method), path);
		request.Headers.Add("Sec-Fetch-Dest", destination);

		using var response = await browser.SendAsync(request);

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
		Assert.Null(response.Headers.Location);
	}

	/// <summary>
	/// A person who visits a page is still sent to the sign-in.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Request_ThatVisitsAPage_GoesToTheSignIn()
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();
		using var request = new HttpRequestMessage(HttpMethod.Get, "/ingredients");
		request.Headers.Add("Sec-Fetch-Dest", "document");

		using var response = await browser.SendAsync(request);

		Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
		Assert.Equal("/signin", response.Headers.Location?.AbsolutePath);
	}

	/// <summary>
	/// The sign-in shows as a button where a person ends up after leaving or being refused.
	/// </summary>
	/// <param name="path">The page.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("/signed-out")]
	[InlineData("/signin-failed")]
	public async Task SignInAction_ShowsAsAButton(string path)
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		var page = await browser.GetStringAsync(new Uri(path, UriKind.Relative));

		Assert.Contains("<a class=\"public-button\" href=\"/signin\">", page, StringComparison.Ordinal);
	}
	#endregion

	#region Header Tests
	/// <summary>
	/// Every answer carries the browser security headers, the content security policy and strict transport security.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Get_InProduction_CarriesTheSecurityHeaders()
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		using var response = await browser.GetAsync(new Uri("/account-deletion", UriKind.Relative));

		Assert.Equal(SecurityHeaderExtensions.ContentSecurityPolicy, Assert.Single(response.Headers.GetValues("Content-Security-Policy")));
		Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
		Assert.Equal("no-referrer", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
		Assert.True(response.Headers.Contains("Permissions-Policy"));
		Assert.True(response.Headers.Contains("Strict-Transport-Security"));
	}

	/// <summary>
	/// Scripts may only come from the host itself; no inline script or inline handler is allowed.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task ContentSecurityPolicy_AllowsNoInlineScript()
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		using var response = await browser.GetAsync(new Uri("/account-deletion", UriKind.Relative));

		var policy = Assert.Single(response.Headers.GetValues("Content-Security-Policy"));
		var scripts = policy.Split(';', StringSplitOptions.TrimEntries).Where(directive => directive.StartsWith("script-src", StringComparison.Ordinal));
		Assert.Equal("script-src 'self'", Assert.Single(scripts));
	}
	#endregion

	#region Startup Tests
	/// <summary>
	/// A published host does not start without a setting that it cannot work safely without.
	/// </summary>
	/// <param name="setting">The missing setting.</param>
	/// <param name="message">Words of the failure.</param>
	[Theory]
	[InlineData("Authentication:Google:ClientId", "are required outside Development")]
	[InlineData("Authentication:Google:ClientSecret", "are required outside Development")]
	[InlineData("Api:BaseAddress", "Api:BaseAddress is required")]
	[InlineData("DataProtection:KeysPath", "DataProtection:KeysPath is required")]
	[InlineData("ReverseProxy:Key", "reverse proxy trust")]
	public void Start_ProductionWithoutSetting_Fails(string setting, string message)
	{
		var settings = WebFactory.Settings();
		settings[setting] = string.Empty;
		using var host = new WebFactory(Environments.Production, settings);

		var error = Assert.ThrowsAny<Exception>(() => host.CreateClient());

		Assert.Contains(message, error.ToString(), StringComparison.Ordinal);
	}

	/// <summary>
	/// A second instance on the same key folder reads what the first one protected.
	/// </summary>
	[Fact]
	public void DataProtection_SecondInstanceOnTheSameFolder_ReadsTheValue()
	{
		var settings = WebFactory.Settings();
		using var first = new WebFactory(Environments.Production, settings);
		using var second = new WebFactory(Environments.Production, settings);
		var sealedValue = first.Services.GetRequiredService<IDataProtectionProvider>().CreateProtector("test").Protect("value");

		var value = second.Services.GetRequiredService<IDataProtectionProvider>().CreateProtector("test").Unprotect(sealedValue);

		Assert.Equal("value", value);
		Assert.NotEmpty(Directory.GetFiles(settings["DataProtection:KeysPath"], "*.xml"));
	}
	#endregion

	#region Proxy Trust Tests
	/// <summary>
	/// With the proxy key the sign-in limit counts per forwarded client; without it a forged address changes nothing.
	/// </summary>
	/// <param name="hasKey">Whether the request carries the key.</param>
	/// <param name="expected">The answer to a second client after the first used up its limit.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(true, StatusCodes.Status302Found)]
	[InlineData(false, StatusCodes.Status429TooManyRequests)]
	public async Task SignIn_Limit_FollowsTheClientOnlyBehindTheProxy(bool hasKey, int expected)
	{
		using var host = WebFactory.Production();
		var key = hasKey ? WebFactory.ProxyKey : null;
		var last = StatusCodes.Status200OK;
		for (var attempt = 0; attempt <= 10; attempt++)
		{
			last = await SignInFromAsync(host, "203.0.113.1", key);
		}

		var other = await SignInFromAsync(host, "203.0.113.2", key);

		Assert.Equal(StatusCodes.Status429TooManyRequests, last);
		Assert.Equal(expected, other);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Starts a sign-in as the proxy would pass it on.
	/// </summary>
	/// <param name="host">The host.</param>
	/// <param name="address">The forwarded client address.</param>
	/// <param name="key">The proxy key, or nothing.</param>
	/// <returns>The status.</returns>
	private static async Task<int> SignInFromAsync(WebFactory host, string address, string? key)
	{
		var context = await host.Server.SendAsync(request =>
		{
			request.Request.Method = HttpMethod.Get.Method;
			request.Request.Scheme = "https";
			request.Request.Host = new HostString("admin.veyra.test");
			request.Request.Path = "/signin";
			request.Request.Headers["X-Forwarded-For"] = address;
			if (key is not null)
			{
				request.Request.Headers[ReverseProxyDefaultsExtensions.KeyHeaderName] = key;
			}
		}).ConfigureAwait(false);
		return context.Response.StatusCode;
	}
	#endregion
}
