namespace Veyra.Application.Features.Notifications;

using Veyra.Application.Features.Hydration;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Plans the notifications of an account from the modules that are active now, so that a module switched off
///               loses its reminders at once.
/// </summary>
/// <param name="sources">The modules.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="settings">The reminder choices.</param>
/// <param name="hydration">The water settings, which cap the water reminders.</param>
/// <param name="calendar">The home zone.</param>
/// <param name="clock">The clock.</param>
public sealed class ReminderService(
	IEnumerable<IReminderSource> sources,
	IFeatureGate featureGate,
	INotificationSettingsRepository settings,
	IHydrationRepository hydration,
	AccountCalendar calendar,
	TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Plans the reminders that are still to come on a range of dates.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="first">The first local date.</param>
	/// <param name="last">The last local date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The notifications after now and the proposals left out.</returns>
	public async Task<ReminderPlan> PlanAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken)
	{
		var zone = await calendar.GetZoneAsync(accountId, cancellationToken).ConfigureAwait(false);
		var window = new ReminderWindow(accountId, first, last, zone, clock.GetUtcNow());
		List<ReminderCandidate> candidates = [];
		foreach (var source in sources)
		{
			if (source.Feature is not { } feature
				|| (await featureGate.EnsureActiveAsync(accountId, feature, cancellationToken).ConfigureAwait(false)).IsSuccess)
			{
				candidates.AddRange(await source.ReadAsync(window, cancellationToken).ConfigureAwait(false));
			}
		}

		var choices = (await settings.FindAsync(accountId, cancellationToken).ConfigureAwait(false))?.Details ?? NotificationSettingsDetails.Default;
		var water = await hydration.FindSettingsAsync(accountId, cancellationToken).ConfigureAwait(false);
		var inRange = candidates.Where(candidate => IsInRange(candidate, window));
		return ReminderPlanner.Plan(inRange, new ReminderRules(choices, water?.MaxRemindersPerDay ?? 0, zone, window.Now));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a proposal falls on a date of the window.
	/// </summary>
	/// <param name="candidate">The proposal.</param>
	/// <param name="window">The days.</param>
	/// <returns>True when it does.</returns>
	private static bool IsInRange(ReminderCandidate candidate, ReminderWindow window)
	{
		var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(candidate.AtUtc, window.Zone).DateTime);
		return date >= window.First && date <= window.Last;
	}
	#endregion
}
