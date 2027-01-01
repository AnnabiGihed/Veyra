namespace Veyra.ApiService.Tests.Features.Accounts;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the account settings, the export and the deletion against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class AccountTests(PostgresServer server)
{
	#region Preference Tests
	/// <summary>
	/// Verifies that new preferences are stored.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ChangePreferences_ValidZone_IsStored()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.SendAsync<AccountProfile>(HttpMethod.Put, "account/preferences", new { language = "French", timeZoneId = "Europe/Paris" });

		Assert.Equal("Europe/Paris", (await client.GetAsync<AccountProfile>("account")).TimeZoneId);
	}

	/// <summary>
	/// Verifies that an unknown zone is refused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ChangePreferences_UnknownZone_Returns400()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Account.TimeZone.Unknown", HttpMethod.Put, "account/preferences", new { language = "French", timeZoneId = "Mars/Olympus" });
	}
	#endregion

	#region Name Tests
	/// <summary>
	/// Verifies that a name is stored, exported and removed again with an empty text.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ChangeName_SetThenEmptied_IsStoredExportedAndRemoved()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.SendAsync<AccountProfile>(HttpMethod.Put, "account/name", new { name = " Kim " });

		Assert.Equal("Kim", (await client.GetAsync<AccountProfile>("account")).Name);
		var export = await client.GetAsync<JsonElement>("account/export");
		Assert.Equal("Kim", export.GetProperty("sections").GetProperty("account").GetProperty("account").GetProperty("name").GetString());

		await client.SendAsync<AccountProfile>(HttpMethod.Put, "account/name", new { name = "" });
		Assert.Null((await client.GetAsync<AccountProfile>("account")).Name);
	}

	/// <summary>
	/// Verifies that a name over the limit is refused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ChangeName_TooLong_Returns400()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Account.Name.Invalid", HttpMethod.Put, "account/name", new { name = new string('a', 61) });
	}
	#endregion

	#region Export Tests
	/// <summary>
	/// Verifies that the export has the account section and no token hash.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Export_NewAccount_HasSectionsWithoutTokenHashes()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var export = await client.GetAsync<JsonElement>("account/export");

		Assert.True(export.GetProperty("sections").TryGetProperty("account", out _), export.ToString());
		Assert.DoesNotContain("tokenHash", export.ToString(), StringComparison.OrdinalIgnoreCase);
	}
	#endregion

	#region Deletion Tests
	/// <summary>
	/// Verifies that a deleted account signs out at once and that the same person starts again with a new account.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Delete_SignInAgain_OpensNewAccount()
	{
		using var client = server.Api.CreateAnonymousClient();
		await client.SignInAsync("leaving");
		await client.EnableAsync("Sleep");
		var before = await client.GetAsync<AccountProfile>("account");

		using var response = await client.SendAsync(HttpMethod.Delete, "account");

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, code: null, HttpMethod.Get, "account");
		await client.SignInAsync("leaving");
		Assert.NotEqual(before.AccountId, (await client.GetAsync<AccountProfile>("account")).AccountId);
	}
	#endregion
}
