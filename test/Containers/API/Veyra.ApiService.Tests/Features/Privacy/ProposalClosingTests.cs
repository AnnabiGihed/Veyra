namespace Veyra.ApiService.Tests.Features.Privacy;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that stopping a feature closes its open proposals.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class ProposalClosingTests(PostgresServer server)
{
	#region Closing Tests
	/// <summary>
	/// Verifies that a schedule proposal is gone after sleep planning was switched off.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task DisableSleep_OpenProposal_IsRemoved()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		var proposal = await client.PostAsync<ProposalView>("schedule/proposals", body: null);

		await client.SendAsync<JsonElement>(HttpMethod.Delete, "privacy/features/Sleep", body: null);
		await client.EnableAsync("Sleep");

		await client.AssertFailsAsync(
			HttpStatusCode.NotFound,
			null,
			HttpMethod.Post,
			$"schedule/proposals/{proposal.Id}/confirm",
			new { expectedVersion = proposal.Version, acceptConflicts = true });
	}

	/// <summary>
	/// Verifies that a target proposal is rejected after the consent was withdrawn.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task WithdrawConsent_OpenTarget_IsRejected()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);

		await client.SendAsync<JsonElement>(HttpMethod.Delete, "privacy/consents/HealthData", body: null);
		await client.EnableAsync("HealthProfile");

		await client.AssertFailsAsync(
			HttpStatusCode.Conflict,
			"Health.Target.NotProposed",
			HttpMethod.Post,
			$"health/targets/proposals/{proposal.Target?.Id}/confirm");
	}
	#endregion
}
