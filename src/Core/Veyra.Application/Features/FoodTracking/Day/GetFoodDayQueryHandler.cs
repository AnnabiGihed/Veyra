namespace Veyra.Application.Features.FoodTracking.Day;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the day summary.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="entries">The entries.</param>
/// <param name="targets">The nutrition targets.</param>
/// <param name="profiles">The health profile.</param>
/// <param name="policyGate">The health policy.</param>
/// <param name="calendar">The current date.</param>
public sealed class GetFoodDayQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IFoodEntryRepository entries,
	INutritionTargetRepository targets,
	IHealthProfileRepository profiles,
	IHealthPolicyGate policyGate,
	AccountCalendar calendar)
	: IQueryHandler<GetFoodDayQuery, DaySummaryView>
{
	#region Constants
	/// <summary>
	/// The warning of a finished day under the policy minimum.
	/// </summary>
	public const string LowIntakeWarning = "LowIntake";
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<DaySummaryView>> Handle(GetFoodDayQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<DaySummaryView>();
		}

		var day = await entries.ListAsync(context.AccountId, request.Date, request.Date, cancellationToken).ConfigureAwait(false);
		var total = day.Aggregate(Nutrients.Zero, (sum, entry) => sum.Plus(entry.Total));
		var hasHealth = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		var active = hasHealth.IsSuccess
			? await targets.ListAsync(context.AccountId, TargetStatus.Active, cancellationToken).ConfigureAwait(false)
			: [];
		var target = active.Count > 0 ? active[0] : null;
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var isLow = request.Date < today && day.Count > 0 && await IsUnderMinimumAsync(total.Kcal, hasHealth.IsSuccess, cancellationToken).ConfigureAwait(false);
		return new DaySummaryView(
			request.Date,
			[.. day.Select(FoodEntryView.From)],
			total.Rounded(),
			target?.Kcal,
			target?.ProteinGrams,
			target is null ? null : target.Kcal - (int)Math.Round(total.Kcal),
			target is null ? null : target.ProteinGrams - (int)Math.Round(total.Protein),
			isLow ? [LowIntakeWarning] : [],
			true,
			target?.IsReviewed);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Compares an intake with the minimum of a usable policy.
	/// </summary>
	/// <param name="kcal">The intake.</param>
	/// <param name="hasHealth">Whether the profile may be read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when the intake is under the minimum.</returns>
	private async Task<bool> IsUnderMinimumAsync(decimal kcal, bool hasHealth, CancellationToken cancellationToken)
	{
		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return false;
		}

		var profile = hasHealth ? await profiles.FindProfileAsync(context.AccountId, cancellationToken).ConfigureAwait(false) : null;
		return kcal < EnergyNeed.Minimum(profile?.FormulaReference ?? FormulaReference.Unspecified, policy.Value.Policy);
	}
	#endregion
}
