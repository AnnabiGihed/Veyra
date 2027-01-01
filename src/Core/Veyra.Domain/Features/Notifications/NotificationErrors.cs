namespace Veyra.Domain.Features.Notifications;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the failures of the notification module.
/// </summary>
public static class NotificationErrors
{
	#region Static Instances
	/// <summary>
	/// The choices are outside their limits.
	/// </summary>
	public static readonly Error SettingsInvalid = new("Notifications.Settings.Invalid", "The notification settings are not valid.");

	/// <summary>
	/// The choices changed since they were read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Notifications.Settings.VersionMismatch", "The notification settings changed; read them again.");

	/// <summary>
	/// The push token is empty or too long.
	/// </summary>
	public static readonly Error TokenInvalid = new("Notifications.PushToken.Invalid", "The push token is not valid.");
	#endregion
}
