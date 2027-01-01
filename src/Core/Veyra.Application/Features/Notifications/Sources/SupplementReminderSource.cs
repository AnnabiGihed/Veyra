namespace Veyra.Application.Features.Notifications.Sources;

using Veyra.Application.Features.Supplements;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes a reminder for every planned dose of the items with reminders on; a recorded dose is settled.
/// </summary>
/// <param name="supplements">The items and doses.</param>
public sealed class SupplementReminderSource(ISupplementRepository supplements) : IReminderSource
{
	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => VeyraFeature.Supplements;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		var items = (await supplements.ListAsync(window.AccountId, cancellationToken).ConfigureAwait(false))
			.Where(item => item.RemindersEnabled)
			.ToList();
		List<ReminderCandidate> candidates = [];
		foreach (var date in window.Dates())
		{
			var doses = await supplements.ListDosesAsync(window.AccountId, date, cancellationToken).ConfigureAwait(false);
			candidates.AddRange(items.Where(item => item.IsPlannedOn(date))
				.SelectMany(item => item.Times
					.Select(slot => new ReminderCandidate(
						ReminderCategory.Supplement,
						window.At(date, slot),
						item.Id.Value,
						0,
						$"Dose.{item.Kind}",
						item.Name,
						doses.Any(dose => dose.SupplementId == item.Id && dose.Slot == slot)))));
		}

		return candidates;
	}
	#endregion
}
