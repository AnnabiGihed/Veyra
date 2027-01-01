namespace Veyra.ViewModels.Drafts;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The night that began when the person said they were going to sleep.
/// </summary>
/// <param name="OperationId">The identifier the night is sent with.</param>
/// <param name="BedAtUtc">When the person went to bed.</param>
/// <param name="QuietUntilUtc">When reminders sound again, fixed at bedtime.</param>
public sealed record StartedNight(Guid OperationId, DateTimeOffset BedAtUtc, DateTimeOffset QuietUntilUtc)
{
	#region Properties
	/// <summary>
	/// Gets the request fixed when the person woke up, so that a repeat after a crash sends the same night.
	/// </summary>
	public LogSleepRequest? Finished { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether a reminder may sound during this night. Until the silence ends only medicines and
	/// supplements may; a night that is finished but not handed over yet silences nothing.
	/// </summary>
	/// <param name="reminder">The reminder.</param>
	/// <returns><see langword="true"/> when it is kept.</returns>
	public bool Allows(ScheduledReminder reminder)
	{
		ArgumentNullException.ThrowIfNull(reminder);
		return Finished is not null || reminder.Category == ReminderCategory.Supplement || reminder.AtUtc >= QuietUntilUtc;
	}
	#endregion
}
