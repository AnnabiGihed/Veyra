namespace Veyra.Application.Features.Scheduling;

using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Routines;
using Veyra.Application.Features.Sleep;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gathers what the planner needs from the profile, the routine, the overrides and the home zone of one
///               account.
/// </summary>
/// <param name="accounts">The accounts, which hold the home zone.</param>
/// <param name="profiles">The sleep profiles.</param>
/// <param name="tasks">The routine tasks.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="featureGate">Decides whether routine tasks take part.</param>
public sealed class PlanningReader(
	IAccountRepository accounts,
	ISleepProfileRepository profiles,
	IRoutineTaskRepository tasks,
	IDayOverrideRepository overrides,
	IFeatureGate featureGate)
{
	#region Public Methods
	/// <summary>
	/// Finds the home zone of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The zone.</returns>
	/// <exception cref="InvalidOperationException">The signed-in account does not exist.</exception>
	public async Task<TimeZoneInfo> ZoneOfAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(accountId, cancellationToken).ConfigureAwait(false)
			?? throw new InvalidOperationException("The signed-in account does not exist.");
		return TimeZoneInfo.FindSystemTimeZoneById(account.TimeZoneId);
	}

	/// <summary>
	/// Reads the inputs for a window that starts on a date or the day after.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="firstDate">The first possible date of the window.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The inputs, or <see langword="null"/> without a sleep profile.</returns>
	public async Task<PlanningInputs?> ReadAsync(AccountId accountId, DateOnly firstDate, CancellationToken cancellationToken)
	{
		var profile = await profiles.FindAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (profile is null)
		{
			return null;
		}

		var zone = await ZoneOfAsync(accountId, cancellationToken).ConfigureAwait(false);
		var routines = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		IReadOnlyList<RoutineTask> active = routines.IsSuccess
			? await tasks.ListActiveAsync(accountId, cancellationToken).ConfigureAwait(false)
			: [];
		var changes = await overrides
			.ListAsync(accountId, firstDate.AddDays(-1), firstDate.AddDays(ScheduleProposal.WindowDays), cancellationToken)
			.ConfigureAwait(false);
		return new PlanningInputs(
			profile.ToSettings(),
			profile.Version,
			active,
			changes.ToDictionary(change => change.Date, change => change.ToChange()),
			zone,
			routines.IsSuccess);
	}
	#endregion
}
