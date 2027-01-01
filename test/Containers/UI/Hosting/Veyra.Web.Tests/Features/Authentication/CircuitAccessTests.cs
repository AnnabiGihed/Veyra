namespace Veyra.Web.Tests.Features.Authentication;

using System.Reflection;
using System.Security.Claims;
using Bunit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using Radzen;
using Veyra.Web.Components;
using Veyra.Web.Features.Authentication;
using Veyra.Web.Features.Shared.Api;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that an open circuit shows nothing to a person who is no longer staff. The host only checks the
///               first request, so the router inside the circuit must check every page.
/// </summary>
public sealed class CircuitAccessTests : BunitContext
{
	#region Static Instances
	/// <summary>
	/// The pages that anybody may open.
	/// </summary>
	private static readonly string[] PublicRoutes = ["/account-deletion", "/account-deletion/confirm", "/account-deletion/done", "/error", "/not-configured", "/signed-out", "/signin-failed"];
	#endregion

	#region Fields
	/// <summary>
	/// The fake API.
	/// </summary>
	private readonly FakeApi api = new();
	#endregion

	#region Route Tests
	/// <summary>
	/// Every page asks for staff, or is in the list of public pages.
	/// </summary>
	[Fact]
	public void EveryRoutableComponent_IsStaffOnlyOrPublic()
	{
		var pages = typeof(App).Assembly.GetTypes()
			.SelectMany(type => type.GetCustomAttributes<RouteAttribute>(), (type, route) => (Type: type, Route: route.Template))
			.ToArray();

		var open = pages.Where(page => !PublicRoutes.Contains(page.Route, StringComparer.Ordinal))
			.Where(page => page.Type.GetCustomAttribute<AllowAnonymousAttribute>() is not null
				|| !page.Type.GetCustomAttributes<AuthorizeAttribute>(inherit: true).Any(rule => string.Equals(rule.Roles, StaffClaims.StaffRole, StringComparison.Ordinal)))
			.Select(page => page.Route)
			.ToArray();

		Assert.True(pages.Length >= PublicRoutes.Length + 10, "The pages were not found.");
		Assert.Empty(open);
	}

	/// <summary>
	/// A page that is open when its session is removed, as a sign-out in another tab does, goes to the sign-in and shows
	/// its data no longer.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task OpenPage_WhenTheSessionIsRemoved_GoesToSignInAndShowsNoData()
	{
		var (sessions, key) = SignIn(StaffClaims.StaffRole);
		var navigation = Services.GetRequiredService<NavigationManager>();
		navigation.NavigateTo("/audit");
		var cut = Render<Routes>();
		await cut.WaitForAssertionAsync(() => Assert.Contains("Published", cut.Markup, StringComparison.Ordinal));

		sessions.Remove(key);

		await cut.WaitForAssertionAsync(() => Assert.EndsWith("/signin", navigation.Uri, StringComparison.Ordinal));
		Assert.DoesNotContain("Published", cut.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// A sign-out of this session sends its open page to the signed-out page. Going to the sign-in would cancel the
	/// sign-out request of the browser and end at Google.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task OpenPage_WhenItsOwnerSignsOut_GoesToSignedOut()
	{
		var (sessions, key) = SignIn(StaffClaims.StaffRole);
		var navigation = Services.GetRequiredService<NavigationManager>();
		navigation.NavigateTo("/audit");
		var cut = Render<Routes>();
		await cut.WaitForAssertionAsync(() => Assert.Contains("Published", cut.Markup, StringComparison.Ordinal));

		sessions.Find(key)?.MarkSigningOut();
		sessions.Remove(key);

		await cut.WaitForAssertionAsync(() => Assert.EndsWith("/signed-out", navigation.Uri, StringComparison.Ordinal));
		Assert.DoesNotContain("Published", cut.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Navigation inside the circuit to a page is refused without the staff role, and nothing is read.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Navigation_WithoutTheStaffRole_IsRefused()
	{
		SignIn("member");
		var navigation = Services.GetRequiredService<NavigationManager>();
		navigation.NavigateTo("/signed-out");
		var cut = Render<Routes>();

		await cut.InvokeAsync(() => navigation.NavigateTo("/audit"));

		await cut.WaitForAssertionAsync(() => Assert.EndsWith("/signin", navigation.Uri, StringComparison.Ordinal));
		Assert.Empty(api.Calls);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Sets up a circuit with the real authorization rules and the real identity of a session.
	/// </summary>
	/// <param name="role">The role of the person.</param>
	/// <returns>The sessions and the session of the person.</returns>
	private (StaffSessionStore Sessions, string Key) SignIn(string role)
	{
		var sessions = new StaffSessionStore(new EphemeralDataProtectionProvider(), TimeProvider.System);
		var key = sessions.Add(new SessionTokens("access", DateTimeOffset.UtcNow.AddMinutes(10), "refresh"), clientAddress: null);
		var states = new StaffSessionRevalidator(NullLoggerFactory.Instance, sessions);
		states.SetAuthenticationState(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(
			[new Claim(ClaimTypes.Name, "staff@example.test"), new Claim(ClaimTypes.Role, role), new Claim(StaffClaims.SessionKey, key)], "test")))));
		api.Answer("GET api/v1/admin/audit", Samples.Page(Samples.Audit()));
		JSInterop.Mode = JSRuntimeMode.Loose;
		Services.AddRadzenComponents();
		Services.AddSingleton<IHttpClientFactory>(api);
		Services.AddScoped<ApiTransport>();
		Services.AddSingleton<AntiforgeryStateProvider, NoAntiforgery>();
		Services.AddSingleton<AuthenticationStateProvider>(states);

		// The test context holds stand-ins that only say how to set authorization up; the real services replace them.
		Services.RemoveAll<IAuthorizationService>();
		Services.RemoveAll<IAuthorizationPolicyProvider>();
		Services.AddAuthorizationCore();
		Services.AddCascadingAuthenticationState();
		return (sessions, key);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			api.Dispose();
		}

		base.Dispose(disposing);
	}
	#endregion
}
