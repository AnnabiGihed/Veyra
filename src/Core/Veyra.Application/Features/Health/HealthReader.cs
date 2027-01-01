namespace Veyra.Application.Features.Health;

using System.Globalization;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the inputs of a target calculation and applies the adaptive step when the trend asks for one.
/// </summary>
/// <param name="profiles">The profiles and goals.</param>
/// <param name="weights">The weights.</param>
/// <param name="targets">The targets.</param>
/// <param name="guidance">The professional guidance.</param>
public sealed class HealthReader(
	IHealthProfileRepository profiles,
	IWeightRepository weights,
	INutritionTargetRepository targets,
	IGuidanceRepository guidance)
{
	#region Public Methods
	/// <summary>
	/// Reads the inputs.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The inputs, or a conflict when the profile or a weight is missing.</returns>
	public async Task<Result<TargetContext>> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var profile = await profiles.FindProfileAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (profile is null)
		{
			return Result.Failure<TargetContext>(HealthProfileErrors.Missing, ResultExceptionType.Conflict);
		}

		var latest = await weights.FindLatestAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (latest is null)
		{
			return Result.Failure<TargetContext>(WeightErrors.Missing, ResultExceptionType.Conflict);
		}

		var goal = await profiles.FindGoalAsync(accountId, cancellationToken).ConfigureAwait(false);
		var records = await guidance.ListAsync(accountId, cancellationToken).ConfigureAwait(false);
		return new TargetContext(profile, latest, goal, LimitsOf(records), MarkOf(records));
	}

	/// <summary>
	/// Calculates the candidate, adjusted when the weight trend left the goal pace since the confirmed target.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="context">The inputs.</param>
	/// <param name="applicable">The usable policy.</param>
	/// <param name="today">The current date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The candidate and whether the trend changed it.</returns>
	public async Task<(TargetCandidate Candidate, bool IsAdapted)> CalculateAsync(
		AccountId accountId,
		TargetContext context,
		ApplicablePolicy applicable,
		DateOnly today,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(context);
		ArgumentNullException.ThrowIfNull(applicable);
		var request = context.ToRequest(today);
		var confirmed = await targets.ListAsync(accountId, TargetStatus.Active, cancellationToken).ConfigureAwait(false);
		var active = confirmed.Count > 0 ? confirmed[0] : null;
		if (context.Goal is null || active is null || !IsBuiltFrom(active, context))
		{
			return (NutritionTargetCalculator.Calculate(request, applicable.Policy, applicable.IsReviewed), false);
		}

		var since = await weights.ListAsync(accountId, active.EffectiveDate, today, cancellationToken).ConfigureAwait(false);
		var step = AdaptiveTarget.Suggest(active.Kcal, context.Goal.ToDetails(), WeightTrend.Calculate(since, applicable.Policy), applicable.Policy);
		var candidate = NutritionTargetCalculator.Calculate(request with { RequestedKcal = step?.Kcal }, applicable.Policy, applicable.IsReviewed);
		return step is { } adjusted && candidate.Outcome == TargetOutcome.Eligible
			? (candidate with { Reasons = [.. candidate.Reasons, adjusted.Reason] }, true)
			: (candidate, false);
	}

	/// <summary>
	/// Combines the limits of every applied guidance.
	/// </summary>
	/// <param name="records">The records.</param>
	/// <returns>The combined limits.</returns>
	public static GuidanceLimits LimitsOf(IEnumerable<ProfessionalGuidance> records) =>
		records.Select(record => record.InForce).OfType<GuidanceRevision>()
			.Aggregate(GuidanceLimits.None, (combined, revision) => combined.Combine(revision.ToContent().Limits));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a target was built from the current goal and profile, so that a small step may start from it.
	/// </summary>
	/// <param name="active">The confirmed target.</param>
	/// <param name="context">The current records.</param>
	/// <returns><see langword="true"/> when the goal revision and profile version still match.</returns>
	private static bool IsBuiltFrom(NutritionTarget active, TargetContext context) =>
		active.GoalRevision == context.Goal?.Revision && active.ProfileVersion == context.Profile.Version;

	/// <summary>
	/// Names the applied guidance revisions, so that a change of guidance is noticed.
	/// </summary>
	/// <param name="records">The guidance records.</param>
	/// <returns>The mark, empty without applied guidance.</returns>
	private static string MarkOf(IEnumerable<ProfessionalGuidance> records) =>
		string.Join(';', records.Where(record => record.InForce is not null)
			.OrderBy(record => record.Id.Value)
			.Select(record => string.Create(CultureInfo.InvariantCulture, $"{record.Id.Value:N}:{record.AppliedRevision}")));
	#endregion
}
