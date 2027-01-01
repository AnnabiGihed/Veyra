namespace Veyra.Application.Features.Meals;

using Veyra.Application.Features.Health;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Finds the nutrition target that meal planning may use, which is none while the health profile feature is
///               off.
/// </summary>
/// <param name="targets">The targets.</param>
/// <param name="featureGate">Decides whether the health profile may be read.</param>
public sealed class MealTargetReader(INutritionTargetRepository targets, IFeatureGate featureGate)
{
	#region Public Methods
	/// <summary>
	/// Reads the active target.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The target, or <see langword="null"/> without one or with the feature off.</returns>
	public async Task<NutritionTarget?> ActiveAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var allowed = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (allowed.IsFailure)
		{
			return null;
		}

		var active = await targets.ListAsync(accountId, TargetStatus.Active, cancellationToken).ConfigureAwait(false);
		return active.Count > 0 ? active[0] : null;
	}
	#endregion
}
