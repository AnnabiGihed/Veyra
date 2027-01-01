namespace Veyra.Application.Features.Setup;

using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Sleep;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Finds which features are on but miss the values they need. The data of a feature that is off is not read.
/// </summary>
/// <param name="featureGate">Tells which features are on.</param>
/// <param name="sleep">The sleep profiles.</param>
/// <param name="plans">The sleep plans.</param>
/// <param name="body">Judges the body data.</param>
/// <param name="meals">The meal preferences.</param>
/// <param name="shopping">The shopping preferences.</param>
public sealed class SetupStatusReader(
	IFeatureGate featureGate,
	ISleepProfileRepository sleep,
	ISchedulePlanRepository plans,
	BodySetupReader body,
	IMealPreferencesRepository meals,
	IShoppingPreferencesRepository shopping)
{
	#region Public Methods
	/// <summary>
	/// Lists the unfinished steps.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The steps in the order to ask them; only <see cref="SetupStep.Features"/> when nothing is on.</returns>
	public async Task<IReadOnlyList<SetupStep>> ListMissingAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var active = await ListActiveAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (active.Count == 0)
		{
			return [SetupStep.Features];
		}

		List<SetupStep> missing = [];
		if (active.Contains(VeyraFeature.Sleep) && await IsSleepMissingAsync(accountId, cancellationToken).ConfigureAwait(false))
		{
			missing.Add(SetupStep.Sleep);
		}

		if (active.Contains(VeyraFeature.HealthProfile) && await body.IsMissingAsync(accountId, cancellationToken).ConfigureAwait(false))
		{
			missing.Add(SetupStep.Body);
		}

		if (active.Contains(VeyraFeature.Meals) && await meals.FindAsync(accountId, cancellationToken).ConfigureAwait(false) is null)
		{
			missing.Add(SetupStep.Meals);
		}

		if (active.Contains(VeyraFeature.Shopping) && await shopping.FindAsync(accountId, cancellationToken).ConfigureAwait(false) is null)
		{
			missing.Add(SetupStep.Shopping);
		}

		return missing;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the sleep profile and the plan. A profile without a confirmed plan sets no alarm.
	/// </summary>
	/// <param name="accountId">The account, whose sleep feature is on.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether one of the two is missing.</returns>
	private async Task<bool> IsSleepMissingAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await sleep.FindAsync(accountId, cancellationToken).ConfigureAwait(false) is null
			|| await plans.FindActiveAsync(accountId, cancellationToken).ConfigureAwait(false) is null;

	/// <summary>
	/// Lists the features that are on.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The features whose consent and switch are both given.</returns>
	private async Task<HashSet<VeyraFeature>> ListActiveAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		HashSet<VeyraFeature> active = [];
		foreach (var feature in Enum.GetValues<VeyraFeature>())
		{
			var allowed = await featureGate.EnsureActiveAsync(accountId, feature, cancellationToken).ConfigureAwait(false);
			if (allowed.IsSuccess)
			{
				active.Add(feature);
			}
		}

		return active;
	}
	#endregion
}
