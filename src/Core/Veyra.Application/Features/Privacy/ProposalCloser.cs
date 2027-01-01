namespace Veyra.Application.Features.Privacy;

using Veyra.Application.Features.Health;
using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Closes the open proposals of features that stop, so that nothing is left to confirm. History stays.
/// </summary>
/// <param name="schedules">The schedule proposals.</param>
/// <param name="meals">The meal plans.</param>
/// <param name="targets">The nutrition targets.</param>
/// <param name="clock">Dates the rejection of a nutrition target.</param>
public sealed class ProposalCloser(
	IScheduleProposalRepository schedules,
	IMealPlanRepository meals,
	INutritionTargetRepository targets,
	TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Stages the closing of the proposals; the caller saves.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="stopped">The features that stop.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the changes are staged: unconfirmed schedules removed, proposed meal plans
	/// superseded and proposed targets rejected.</returns>
	public async Task CloseAsync(AccountId accountId, IReadOnlyCollection<VeyraFeature> stopped, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(stopped);
		if (stopped.Contains(VeyraFeature.Sleep))
		{
			foreach (var proposal in await schedules.ListUnconfirmedAsync(accountId, cancellationToken).ConfigureAwait(false))
			{
				schedules.Remove(proposal);
			}
		}

		if (stopped.Contains(VeyraFeature.Meals))
		{
			foreach (var plan in await meals.ListProposedAsync(accountId, cancellationToken).ConfigureAwait(false))
			{
				plan.Supersede();
			}
		}

		if (stopped.Contains(VeyraFeature.HealthProfile))
		{
			foreach (var target in await targets.ListAsync(accountId, TargetStatus.Proposed, cancellationToken).ConfigureAwait(false))
			{
				target.Reject(clock.GetUtcNow());
			}
		}
	}
	#endregion
}
