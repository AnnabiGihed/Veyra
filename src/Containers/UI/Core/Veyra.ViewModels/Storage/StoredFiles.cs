namespace Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the encrypted files the app keeps, so that a reset removes every one of them.
/// </summary>
public static class StoredFiles
{
	#region Constants
	/// <summary>
	/// The file that holds the protected sign-in tokens.
	/// </summary>
	public const string Session = "session.bin";

	/// <summary>
	/// The copy of what was last read from the server.
	/// </summary>
	public const string Cache = "cache.bin";

	/// <summary>
	/// The actions that wait to be sent.
	/// </summary>
	public const string Actions = "actions.bin";

	/// <summary>
	/// The file that holds the alarms set on this device.
	/// </summary>
	public const string Alarms = "alarms.bin";

	/// <summary>
	/// The file that holds the reminders set on this device.
	/// </summary>
	public const string Reminders = "reminders.bin";

	/// <summary>
	/// The workout that is not finished and the night that began.
	/// </summary>
	public const string Drafts = "drafts.bin";
	#endregion

	#region Properties
	/// <summary>
	/// Gets every file.
	/// </summary>
	public static IReadOnlyList<string> All { get; } = [Session, Cache, Actions, Alarms, Reminders, Drafts];
	#endregion
}
