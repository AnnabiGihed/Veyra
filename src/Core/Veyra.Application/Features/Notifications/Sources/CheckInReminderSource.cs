namespace Veyra.Application.Features.Notifications.Sources;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes the optional check-in on the Mondays on which it is due; one answered that day is settled.
/// </summary>
/// <param name="profiles">The check-ins.</param>
public sealed class CheckInReminderSource(IHealthProfileRepository profiles) : IReminderSource
{
	#region Static Instances
	/// <summary>
	/// The local time of the reminder.
	/// </summary>
	private static readonly TimeOnly Morning = new(10, 0);
	#endregion

	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => VeyraFeature.HealthProfile;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		var checkIn = await profiles.FindCheckInAsync(window.AccountId, cancellationToken).ConfigureAwait(false);
		if (checkIn is null)
		{
			return [];
		}

		return
		[
			.. window.Dates()
				.Where(date => date.DayOfWeek == DayOfWeek.Monday && (checkIn.IsDueOn(date) || (checkIn.IsEnabled && checkIn.LastAnsweredOn == date)))
				.Select(date => new ReminderCandidate(
					ReminderCategory.CheckIn,
					window.At(date, Morning),
					window.AccountId.Value,
					0,
					"CheckIn",
					null,
					!checkIn.IsDueOn(date))),
		];
	}
	#endregion
}
