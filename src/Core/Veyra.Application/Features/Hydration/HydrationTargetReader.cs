namespace Veyra.Application.Features.Hydration;

using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Hydration;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Resolves the target of a day: the own target, or else the confirmed one with the adjustments of that day.
/// </summary>
/// <param name="hydration">The water settings.</param>
/// <param name="targets">The nutrition targets.</param>
/// <param name="guidance">The professional guidance.</param>
/// <param name="activity">The activity logged.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
public sealed class HydrationTargetReader(
	IHydrationRepository hydration,
	INutritionTargetRepository targets,
	IGuidanceRepository guidance,
	IActivityRepository activity,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate)
{
	#region Public Methods
	/// <summary>
	/// Resolves the target.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="date">The day.</param>
	/// <param name="isHot">Whether the person says the day is hot.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The target, or a conflict when there is none or the policy is not approved.</returns>
	public Task<Result<HydrationTarget>> ReadAsync(AccountId accountId, DateOnly date, bool isHot, CancellationToken cancellationToken) =>
		AdjustedAsync(accountId, date, isHot, cancellationToken);

	/// <summary>
	/// Reads the target without any adjustment for a day. Reminder times come from it, so that exercise logged during the
	/// day moves none of them.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The target, or the failure <see cref="ReadAsync"/> gives.</returns>
	public Task<Result<HydrationTarget>> ReadUnadjustedAsync(AccountId accountId, CancellationToken cancellationToken) =>
		AdjustedAsync(accountId, null, false, cancellationToken);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the target, raised for the exercise of a date when one is given.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="exerciseDate">The date whose exercise counts, or nothing.</param>
	/// <param name="isHot">Whether the day is hot.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The target.</returns>
	private async Task<Result<HydrationTarget>> AdjustedAsync(AccountId accountId, DateOnly? exerciseDate, bool isHot, CancellationToken cancellationToken)
	{
		var records = await guidance.ListAsync(accountId, cancellationToken).ConfigureAwait(false);
		var maximum = HealthReader.LimitsOf(records).MaxWaterMl;
		var settings = await hydration.FindSettingsAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (settings?.OverrideTargetMl is { } own)
		{
			return new HydrationTarget(Math.Min(own, maximum ?? own), true, null, null);
		}

		var profile = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		var confirmed = profile.IsSuccess
			? await targets.ListAsync(accountId, TargetStatus.Active, cancellationToken).ConfigureAwait(false)
			: [];
		if (confirmed.Count == 0)
		{
			return Result.Failure<HydrationTarget>(HydrationErrors.TargetMissing, ResultExceptionType.Conflict);
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<HydrationTarget>();
		}

		var minutes = exerciseDate is { } date
			? await ExerciseMinutesAsync(accountId, date, cancellationToken).ConfigureAwait(false)
			: 0;
		var total = WaterAllowance.Adjust(confirmed[0].WaterMl, minutes, isHot, maximum, policy.Value.Policy);
		return new HydrationTarget(total, false, confirmed[0].PolicyVersion, confirmed[0].IsReviewed);
	}

	/// <summary>
	/// Adds up the exercise of a day, only while activity tracking is on. A workout that a watch recorded too counts once.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="date">The day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The minutes.</returns>
	private async Task<int> ExerciseMinutesAsync(AccountId accountId, DateOnly date, CancellationToken cancellationToken)
	{
		var active = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (active.IsFailure)
		{
			return 0;
		}

		var sessions = await activity.ListSessionsAsync(accountId, date.AddDays(-1), date.AddDays(1), cancellationToken).ConfigureAwait(false);
		return CountedSessions.From(sessions).Where(session => session.Date == date).Sum(session => session.Minutes);
	}
	#endregion
}
