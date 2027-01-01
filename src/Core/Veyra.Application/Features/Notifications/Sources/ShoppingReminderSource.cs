namespace Veyra.Application.Features.Notifications.Sources;

using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes the reminder of the planned shopping trip and, when switched on, a summary the evening before it.
///               Both are settled once the list is bought, completed or skipped.
/// </summary>
/// <param name="trips">Suggests the trips.</param>
/// <param name="lists">The lists.</param>
public sealed class ShoppingReminderSource(ShoppingTripReader trips, IShoppingListRepository lists) : IReminderSource
{
	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => VeyraFeature.Shopping;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		var dayStart = window.Today.ToDateTime(TimeOnly.MinValue);
		List<ReminderCandidate> candidates = [];
		var open = await trips.FindAsync(window.AccountId, cancellationToken).ConfigureAwait(false);
		if (open is { List.Lines.Count: > 0 })
		{
			var planned = await trips.SuggestAsOfAsync(window.AccountId, open.List, dayStart, cancellationToken).ConfigureAwait(false);
			candidates.AddRange(OpenCandidates(window, open, planned.Trip));
		}

		var closed = await lists.ListClosedSinceAsync(window.AccountId, window.At(dayStart), cancellationToken).ConfigureAwait(false);
		foreach (var list in closed.Where(list => list.Lines.Count > 0))
		{
			var choices = await trips.ChoicesAsync(window.AccountId, cancellationToken).ConfigureAwait(false);
			var planned = await trips.SuggestAsOfAsync(window.AccountId, list, dayStart, cancellationToken).ConfigureAwait(false);
			candidates.AddRange(Candidates(window, list, choices, planned.Trip, true));
		}

		return [.. candidates.Distinct()];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Proposes the reminders of the open list. A time of today comes only from the trip suggested at the start of the day:
	/// the live suggestion moves on once a time passed, and follows the clock while food has to be bought today.
	/// </summary>
	/// <param name="window">The days.</param>
	/// <param name="open">The list, the choices and the live suggestion.</param>
	/// <param name="atDayStart">The trip suggested at the start of the day.</param>
	/// <returns>The proposals.</returns>
	private static IEnumerable<ReminderCandidate> OpenCandidates(ReminderWindow window, PlannedTrip open, TripSlot? atDayStart)
	{
		var isSettled = !open.List.IsIncomplete;
		var ofToday = Candidates(window, open.List, open.Choices, atDayStart, isSettled)
			.Where(candidate => IsToday(window, candidate) && candidate.AtUtc >= open.List.CreatedAtUtc)
			.ToList();

		// While the trip of the start of the day is today, it stays the trip of this list.
		if (atDayStart?.Date == window.Today && ofToday.Count > 0)
		{
			return ofToday;
		}

		return ofToday.Concat(Candidates(window, open.List, open.Choices, open.Trip, isSettled)
			.Where(candidate => !IsToday(window, candidate)));
	}

	/// <summary>
	/// Checks whether a proposal falls on the current local date.
	/// </summary>
	/// <param name="window">The days.</param>
	/// <param name="candidate">The proposal.</param>
	/// <returns>True when it is of today.</returns>
	private static bool IsToday(ReminderWindow window, ReminderCandidate candidate) =>
		DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(candidate.AtUtc, window.Zone).DateTime) == window.Today;

	/// <summary>
	/// Proposes the reminders of one trip.
	/// </summary>
	/// <param name="window">The days.</param>
	/// <param name="list">The list.</param>
	/// <param name="choices">The shopping choices.</param>
	/// <param name="trip">The planned moment, or null without one.</param>
	/// <param name="isSettled">Whether nothing is left to do.</param>
	/// <returns>The proposals.</returns>
	private static IEnumerable<ReminderCandidate> Candidates(
		ReminderWindow window,
		ShoppingList list,
		ShoppingPreferenceDetails choices,
		TripSlot? trip,
		bool isSettled)
	{
		if (trip is not { } slot)
		{
			yield break;
		}

		var id = list.Id.Value;
		yield return new ReminderCandidate(ReminderCategory.Shopping, window.At(slot.Date, slot.Time), id, 0, "ShoppingTrip", null, isSettled);
		if (choices.IsEveningSummaryOn)
		{
			var evening = window.At(slot.Date.AddDays(-1), choices.EveningSummaryTime);
			yield return new ReminderCandidate(ReminderCategory.Shopping, evening, id, 0, "ShoppingEveningSummary", null, isSettled);
		}
	}
	#endregion
}
