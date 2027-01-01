namespace Veyra.Application.Features.Health;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Withdraws the open and confirmed targets of a person who is no longer eligible, in the same save as the
///               change that caused it.
/// </summary>
/// <param name="profiles">The profile and goal.</param>
/// <param name="weights">The weights.</param>
/// <param name="targets">The targets.</param>
/// <param name="guidance">The professional guidance.</param>
/// <param name="calendar">The local date.</param>
/// <param name="clock">The clock.</param>
public sealed class TargetEligibilityReview(
	IHealthProfileRepository profiles,
	IWeightRepository weights,
	INutritionTargetRepository targets,
	IGuidanceRepository guidance,
	AccountCalendar calendar,
	TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Stages the retirement of every target when the changed records rule out automatic numbers or no longer fit the guidance
	/// limits.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="change">The staged change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the targets are staged.</returns>
	public async Task ReviewAsync(AccountId accountId, HealthChange change, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(change);
		var open = await ListOpenAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (open.Count == 0 || await IsEligibleAsync(accountId, change, cancellationToken).ConfigureAwait(false))
		{
			return;
		}

		foreach (var target in open)
		{
			target.Supersede(clock.GetUtcNow());
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Lists the proposed and confirmed targets.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The targets.</returns>
	private async Task<IReadOnlyList<NutritionTarget>> ListOpenAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var proposed = await targets.ListAsync(accountId, TargetStatus.Proposed, cancellationToken).ConfigureAwait(false);
		var active = await targets.ListAsync(accountId, TargetStatus.Active, cancellationToken).ConfigureAwait(false);
		return [.. proposed, .. active];
	}

	/// <summary>
	/// Checks the state after the change. Without a profile or a weight nothing can be verified, so it does not count as eligible.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="change">The staged change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when nothing rules out automatic numbers.</returns>
	private async Task<bool> IsEligibleAsync(AccountId accountId, HealthChange change, CancellationToken cancellationToken)
	{
		var profile = change.Profile ?? await profiles.FindProfileAsync(accountId, cancellationToken).ConfigureAwait(false);
		var latest = await FindLatestAsync(accountId, change, cancellationToken).ConfigureAwait(false);
		if (profile is null || latest is null)
		{
			return false;
		}

		var goal = await profiles.FindGoalAsync(accountId, cancellationToken).ConfigureAwait(false);
		var records = await guidance.ListAsync(accountId, cancellationToken).ConfigureAwait(false);
		var today = await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false);
		var request = new TargetContext(profile, latest, goal, HealthReader.LimitsOf(records), string.Empty).ToRequest(today);
		return TargetEligibility.Exclusions(request, HealthPolicy.Draft).Count == 0;
	}

	/// <summary>
	/// Finds the newest weight as it will be after the save.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="change">The staged change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The entry, or null when none remains.</returns>
	private async Task<WeightEntry?> FindLatestAsync(AccountId accountId, HealthChange change, CancellationToken cancellationToken)
	{
		var stored = change.RemovedWeight is { } removed
			? await weights.FindLatestExceptAsync(accountId, removed, cancellationToken).ConfigureAwait(false)
			: await weights.FindLatestAsync(accountId, cancellationToken).ConfigureAwait(false);
		IEnumerable<WeightEntry> candidates = stored is null ? [] : [stored];
		return candidates.Concat(change.AddedWeights ?? [])
			.OrderByDescending(entry => entry.Date).ThenBy(entry => entry.Source).ThenByDescending(entry => entry.Id.Value)
			.FirstOrDefault();
	}
	#endregion
}
