namespace Veyra.Application.Features.Setup;

using Veyra.Application.Features.Health;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Tells whether the body data lacks something the person can still add. Someone who cannot get a target, for
///               example with a health concern, is not asked for one again and again.
/// </summary>
/// <param name="profiles">The health profiles.</param>
/// <param name="health">Reads profile, weight, goal and guidance together.</param>
/// <param name="targets">The targets.</param>
/// <param name="policyGate">Tells whether targets may be calculated.</param>
/// <param name="calendar">Gives the local date, which decides the age.</param>
public sealed class BodySetupReader(
	IHealthProfileRepository profiles,
	HealthReader health,
	INutritionTargetRepository targets,
	IHealthPolicyGate policyGate,
	AccountCalendar calendar)
{
	#region Public Methods
	/// <summary>
	/// Checks the profile, the weight and the answer to a target.
	/// </summary>
	/// <param name="accountId">The account, whose health profile is on.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when the profile, a weight or the answer to a possible target is missing.</returns>
	public async Task<bool> IsMissingAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var profile = await profiles.FindProfileAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (profile is null)
		{
			return true;
		}

		if (profile.Concerns != HealthConcern.None)
		{
			return false;
		}

		var inputs = await health.ReadAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return true;
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return false;
		}

		var today = await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false);
		var isEligible = TargetEligibility.Exclusions(inputs.Value.ToRequest(today), policy.Value.Policy).Count == 0;
		return isEligible && !await HasAnsweredAsync(accountId, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether the person accepted or refused a target.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether there is an answer; a proposal that waits is none.</returns>
	private async Task<bool> HasAnsweredAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var active = await targets.ListAsync(accountId, TargetStatus.Active, cancellationToken).ConfigureAwait(false);
		return active.Count > 0
			|| (await targets.ListAsync(accountId, TargetStatus.Rejected, cancellationToken).ConfigureAwait(false)).Count > 0;
	}
	#endregion
}
