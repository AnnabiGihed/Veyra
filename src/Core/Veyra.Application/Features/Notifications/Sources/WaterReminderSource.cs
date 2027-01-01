namespace Veyra.Application.Features.Notifications.Sources;

using Veyra.Application.Features.Hydration;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes the water reminders of today and the coming days.
/// </summary>
/// <param name="hydration">The drinks and settings.</param>
/// <param name="pacer">Paces the reminders of one day.</param>
public sealed class WaterReminderSource(IHydrationRepository hydration, HydrationPacer pacer) : IReminderSource
{
	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => VeyraFeature.Hydration;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		var settings = await hydration.FindSettingsAsync(window.AccountId, cancellationToken).ConfigureAwait(false);
		if (settings?.RemindersEnabled != true)
		{
			return [];
		}

		List<ReminderCandidate> candidates = [];

		// Waking hours that run past midnight put reminders of the day before on the first date.
		foreach (var date in window.Dates().Prepend(window.First.AddDays(-1)))
		{
			var slots = await pacer.PlanAsync(window.AccountId, date, cancellationToken).ConfigureAwait(false);
			candidates.AddRange(slots.Select(slot =>
				new ReminderCandidate(ReminderCategory.Water, slot.AtUtc, window.AccountId.Value, 0, "Water", null, slot.IsSettled)));
		}

		return candidates;
	}
	#endregion
}
