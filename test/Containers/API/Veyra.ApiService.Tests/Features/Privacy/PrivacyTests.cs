namespace Veyra.ApiService.Tests.Features.Privacy;

using System.Net;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;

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
	#endregion
}
