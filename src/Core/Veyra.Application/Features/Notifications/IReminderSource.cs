namespace Veyra.Application.Features.Notifications;

using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes the reminders of one module. It is asked only while its feature is active.
/// </summary>
public interface IReminderSource
{
	#region Properties
	/// <summary>
	/// Gets the feature the reminders belong to, or null when they belong to the app as a whole.
	/// </summary>
	VeyraFeature? Feature { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Proposes every reminder of the days of a window: past ones too, and done or recorded items marked as settled, so that
	/// they keep their place in the limits of the day.
	/// </summary>
	/// <param name="window">The days.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The proposals.</returns>
	Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken);
	#endregion
}
