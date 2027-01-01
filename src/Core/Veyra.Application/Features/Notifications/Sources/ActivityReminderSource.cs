namespace Veyra.Application.Features.Notifications.Sources;

using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes a reminder to get ready for every planned activity; a logged or paused one is settled, so that it keeps its
///               place in the budget of the day. A slot tied to work needs a known working day.
/// </summary>
/// <param name="activity">The plans, sessions and pauses.</param>
/// <param name="work">The working hours.</param>
public sealed class ActivityReminderSource(IActivityRepository activity, IWorkCalendar work) : IReminderSource
{
	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => VeyraFeature.Activity;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		var plans = await activity.ListPlansAsync(window.AccountId, cancellationToken).ConfigureAwait(false);

		// The lead time of an activity just after midnight reminds on the evening before, so the day after the window counts too.
		var last = window.Last.AddDays(1);
		var sessions = await activity.ListSessionsAsync(window.AccountId, window.First, last, cancellationToken).ConfigureAwait(false);
		var pauses = await activity.ListPausesAsync(window.AccountId, cancellationToken).ConfigureAwait(false);
		var days = await work.ReadAsync(window.AccountId, window.First, last, cancellationToken).ConfigureAwait(false);
		return
		[
			.. window.Dates().Append(last)
				.SelectMany(date => plans
					.Where(plan => plan.OccursOn(date))
					.Select(plan => Candidate(
						plan,
						date,
						days.GetValueOrDefault(date),
						pauses.Any(pause => pause.Covers(date)) || sessions.Any(session => session.Date == date && (session.PlanId == plan.Id.Value || session.Kind == plan.Kind)),
						window))
					.OfType<ReminderCandidate>()),
		];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Places the reminder of one slot: preparation and travel before the start, or the end of work.
	/// </summary>
	/// <param name="plan">The slot.</param>
	/// <param name="date">The date.</param>
	/// <param name="hours">The working hours, or null on a free or unknown day.</param>
	/// <param name="isSettled">Whether nothing is left to do that day.</param>
	/// <param name="window">The days.</param>
	/// <returns>The proposal, or null when the slot has no time that day.</returns>
	private static ReminderCandidate? Candidate(ActivityPlan plan, DateOnly date, TimeSpanOfWork? hours, bool isSettled, ReminderWindow window)
	{
		var lead = plan.PreparationMinutes + plan.TravelMinutes;

		// The lead is taken off a date and a time, because a time of day alone wraps to the wrong end of the same day.
		var local = plan.Anchor switch
		{
			ActivityAnchor.AtTime => plan.Time is { } start ? date.ToDateTime(start).AddMinutes(-lead) : (DateTime?)null,
			ActivityAnchor.BeforeWork => hours is null ? null : date.ToDateTime(hours.Start).AddMinutes(-(lead + plan.Minutes)),
			_ => hours is null ? null : date.ToDateTime(hours.End),
		};
		return local is { } at
			? new ReminderCandidate(ReminderCategory.Activity, window.At(at), plan.Id.Value, plan.Minutes, $"Activity.{plan.Kind}", null, isSettled)
			: null;
	}
	#endregion
}
