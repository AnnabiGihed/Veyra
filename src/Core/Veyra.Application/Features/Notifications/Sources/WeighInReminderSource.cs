namespace Veyra.Application.Features.Notifications.Sources;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes a weekly weigh-in on Monday morning; it is settled once a weight is recorded for that day.
/// </summary>
/// <param name="weights">The weights.</param>
public sealed class WeighInReminderSource(IWeightRepository weights) : IReminderSource
{
	#region Static Instances
	/// <summary>
	/// The local time of the reminder.
	/// </summary>
	private static readonly TimeOnly Morning = new(8, 0);
	#endregion

	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => VeyraFeature.HealthProfile;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		var recorded = await weights.ListAsync(window.AccountId, window.First, window.Last, cancellationToken).ConfigureAwait(false);
		return
		[
			.. window.Dates()
				.Where(date => date.DayOfWeek == DayOfWeek.Monday)
				.Select(date => new ReminderCandidate(
					ReminderCategory.WeighIn,
					window.At(date, Morning),
					window.AccountId.Value,
					0,
					"WeighIn",
					null,
					recorded.Any(entry => entry.Date == date))),
		];
	}
	#endregion
}
