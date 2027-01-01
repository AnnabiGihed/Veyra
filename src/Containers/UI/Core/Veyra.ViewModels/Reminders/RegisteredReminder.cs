namespace Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one reminder the phone registered or intends to register.
/// </summary>
/// <param name="Id">The server's stable identifier.</param>
/// <param name="RequestCode">The Android request code.</param>
/// <param name="AtUtc">The registered instant.</param>
public sealed record RegisteredReminder(Guid Id, int RequestCode, DateTimeOffset AtUtc)
{
	#region Properties
	/// <summary>
	/// Gets a fingerprint of what the notification says, so that changed text is scheduled again.
	/// </summary>
	public string Content { get; init; } = string.Empty;

	/// <summary>
	/// Gets a value indicating whether Android accepted it.
	/// </summary>
	public bool IsAccepted { get; init; }

	/// <summary>
	/// Gets a value indicating whether it is being removed.
	/// </summary>
	public bool IsCancelling { get; init; }
	#endregion
}
