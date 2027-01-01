namespace Veyra.ApiService.Tests.Features.Sessions;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies sign-in, refresh and sign-out against the real database (ADR-0016).
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class SessionsTests(PostgresServer server)
{
	#region Sign In Tests
	/// <summary>
	/// Verifies that private endpoints refuse a caller without a token.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task GetAccount_WithoutToken_Returns401()
	{
		using var client = server.Api.CreateAnonymousClient();
		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, code: null, HttpMethod.Get, "account");
	}

	/// <summary>
	/// Verifies that a second sign-in of the same person opens the same account.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SignIn_SamePersonTwice_OpensSameAccount()
	{
		using var first = server.Api.CreateAnonymousClient();
		using var second = server.Api.CreateAnonymousClient();
		await first.SignInAsync("same-person");
		await second.SignInAsync("same-person");

		var profile = await first.GetAsync<AccountProfile>("account");

		Assert.Equal(profile.AccountId, (await second.GetAsync<AccountProfile>("account")).AccountId);
		Assert.Equal("Europe/Brussels", profile.TimeZoneId);
	}

	/// <summary>
	/// Verifies that an ID token works once, because its challenge is spent.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SignIn_ReplayedIdToken_Returns401()
	{
		using var client = server.Api.CreateAnonymousClient();
		var idToken = await client.CreateIdTokenAsync("replayed");
		await client.PostAsync<SessionTokens>("sessions", new { idToken });

		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, "Account.SignIn.Refused", HttpMethod.Post, "sessions", new { idToken });
	}

	/// <summary>
	/// Verifies that a token for another client is refused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SignIn_ForeignAudience_Returns401()
	{
		using var client = server.Api.CreateAnonymousClient();
		var idToken = await client.CreateIdTokenAsync("foreign", "another-app.apps.googleusercontent.com");

		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, "Account.SignIn.Refused", HttpMethod.Post, "sessions", new { idToken });
	}
	#endregion

	#region Refresh Tests
	/// <summary>
	/// Verifies that a phone that lost the answer to a refresh can repeat it while the successor is unused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Refresh_RepeatedWhileSuccessorUnused_IssuesNewTokens()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var original = client.Tokens;
		await client.PostAsync<SessionTokens>("sessions/refresh", new { original?.RefreshToken });

		client.Use(await client.PostAsync<SessionTokens>("sessions/refresh", new { original?.RefreshToken }));

		Assert.NotEqual(Guid.Empty, (await client.GetAsync<AccountProfile>("account")).AccountId);
	}

	/// <summary>
	/// Verifies that a stolen token that comes back after its successor was used ends the device session.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Refresh_OldTokenAfterSuccessorWasUsed_EndsDeviceSession()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var original = client.Tokens;
		var second = await client.PostAsync<SessionTokens>("sessions/refresh", new { original?.RefreshToken });
		client.Use(await client.PostAsync<SessionTokens>("sessions/refresh", new { second.RefreshToken }));

		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, "Account.Session.Refused", HttpMethod.Post, "sessions/refresh", new { original?.RefreshToken });

		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, code: null, HttpMethod.Get, "account");
	}

	/// <summary>
	/// Verifies that a staff token cannot be repeated at all.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Refresh_RepeatedStaffToken_EndsDeviceSession()
	{
		using var client = server.Api.CreateAnonymousClient();
		await client.SignInAsync(ApiFactory.StaffSubject, TestGoogleIssuer.StaffAudience);
		var original = client.Tokens;
		await client.PostAsync<SessionTokens>("sessions/refresh", new { original?.RefreshToken });

		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, "Account.Session.Refused", HttpMethod.Post, "sessions/refresh", new { original?.RefreshToken });
	}
	#endregion

	#region Sign Out Tests
	/// <summary>
	/// Verifies that sign-out refuses the still valid access token at once and leaves other devices alone.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SignOut_OneOfTwoDevices_EndsOnlyThatDevice()
	{
		using var first = server.Api.CreateAnonymousClient();
		using var second = server.Api.CreateAnonymousClient();
		await first.SignInAsync("two-devices");
		await second.SignInAsync("two-devices");

		using var response = await first.SendAsync(HttpMethod.Delete, "sessions/current");

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
		await first.AssertFailsAsync(HttpStatusCode.Unauthorized, code: null, HttpMethod.Get, "account");
		Assert.NotEqual(Guid.Empty, (await second.GetAsync<AccountProfile>("account")).AccountId);
	}
	#endregion

	#region Contract Tests
	/// <summary>
	/// Verifies that the host serves its contract and the interactive reference (API Documentation and OpenAPI / R16).
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Contract_InDevelopment_IsServedWithReferencePage()
	{
		using var http = server.Api.CreateClient();
		using var contract = JsonDocument.Parse(await http.GetStringAsync(new Uri("/openapi/v1.json", UriKind.Relative)));
		using var reference = await http.GetAsync(new Uri("/scalar", UriKind.Relative));

		Assert.Equal("createSession", contract.RootElement.GetProperty("paths").GetProperty("/api/v1/sessions").GetProperty("post").GetProperty("operationId").GetString());
		Assert.Equal(HttpStatusCode.OK, reference.StatusCode);
	}
	#endregion
}
