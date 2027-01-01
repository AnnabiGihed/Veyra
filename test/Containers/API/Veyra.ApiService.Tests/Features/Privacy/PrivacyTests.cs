namespace Veyra.ApiService.Tests.Features.Privacy;

using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies feature choices and consents against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class PrivacyTests(PostgresServer server)
{
	#region Consent Tests
	/// <summary>
	/// Verifies that everything is off for a new account.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Get_NewAccount_HasEverythingOff()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var overview = await client.GetAsync<PrivacyOverview>("privacy");

		Assert.DoesNotContain(overview.Features, feature => feature.IsActive);
		Assert.DoesNotContain(overview.Consents, consent => consent.IsGiven);
	}

	/// <summary>
	/// Verifies that a health feature needs consent first.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task EnableFeature_WithoutConsent_Returns409()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Privacy.Consent.Required", HttpMethod.Put, "privacy/features/Hydration");
	}

	/// <summary>
	/// Verifies that consent to an outdated text is refused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task GiveConsent_OutdatedText_Returns409()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Privacy.Consent.TextOutdated", HttpMethod.Put, "privacy/consents/HealthData", new { textVersion = "2020-01" });
	}

	/// <summary>
	/// Verifies that withdrawing consent switches the dependent features off and that they stay off when consent returns.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task WithdrawConsent_ThenGiveAgain_KeepsFeatureOff()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Hydration", "Pantry");
		await client.SendAsync<PrivacyOverview>(HttpMethod.Delete, "privacy/consents/HealthData", body: null);
		await client.EnableAsync();

		var overview = await client.GetAsync<PrivacyOverview>("privacy");

		Assert.False(overview.Features.Single(state => state.Feature == VeyraFeature.Hydration).IsActive);
		Assert.True(overview.Features.Single(state => state.Feature == VeyraFeature.Pantry).IsActive);
	}

	/// <summary>
	/// Verifies that a changed text keeps the earlier consent and its features, marks it, and clears the mark after agreeing again.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Get_ConsentForEarlierText_IsMarkedUntilGivenAgain()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Hydration");
		await MoveConsentsToEarlierTextAsync(client);

		var before = await client.GetAsync<PrivacyOverview>("privacy");
		await client.EnableAsync();
		var after = await client.GetAsync<PrivacyOverview>("privacy");

		Assert.True(HealthConsent(before) is { IsGiven: true, IsForEarlierText: true });
		Assert.True(before.Features.Single(state => state.Feature == VeyraFeature.Hydration).IsActive);
		Assert.True(HealthConsent(after) is { IsGiven: true, IsForEarlierText: false });
		Assert.True(after.Features.Single(state => state.Feature == VeyraFeature.Hydration).IsActive);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the consent for health data.
	/// </summary>
	/// <param name="overview">The answer of the server.</param>
	/// <returns>The consent.</returns>
	private static ConsentState HealthConsent(PrivacyOverview overview) =>
		overview.Consents.Single(consent => consent.Purpose == ConsentPurpose.HealthData);

	/// <summary>
	/// Rewrites the consents of a person as if they were given before the text changed, which the API refuses to record.
	/// </summary>
	/// <param name="client">The signed-in person.</param>
	/// <returns>A task that completes when the consents are saved.</returns>
	private async Task MoveConsentsToEarlierTextAsync(ApiClient client)
	{
		var id = new AccountId((await client.GetAsync<AccountProfile>("account").ConfigureAwait(false)).AccountId);
		using var scope = server.Api.Services.CreateScope();
		var database = scope.ServiceProvider.GetRequiredService<VeyraDbContext>();
		var settings = await database.Set<PrivacySettings>().SingleAsync(candidate => candidate.Id == id).ConfigureAwait(false);
		foreach (var consent in settings.Consents)
		{
			database.Entry(consent).Property(record => record.TextVersion).CurrentValue = "2026-12";
		}

		await database.SaveChangesAsync().ConfigureAwait(false);
	}
	#endregion
}
