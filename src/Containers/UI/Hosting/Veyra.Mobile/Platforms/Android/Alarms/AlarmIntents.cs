namespace Veyra.Mobile.Alarms;

using Android.App;
using Android.Content;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the parts of the alarm intents. A pending alarm is identified by its request code alone, so that it
///               can be cancelled without knowing anything else about it.
/// </summary>
public static class AlarmIntents
{
	#region Constants
	/// <summary>
	/// The action that rings an alarm.
	/// </summary>
	public const string Ring = "com.annabigihed.veyra.ALARM";

	/// <summary>
	/// The action that postpones a ringing alarm.
	/// </summary>
	public const string Snooze = "com.annabigihed.veyra.ALARM_SNOOZE";

	/// <summary>
	/// The action that stops an alarm.
	/// </summary>
	public const string Dismiss = "com.annabigihed.veyra.ALARM_DISMISS";

	/// <summary>
	/// The inexact backup of a wake alarm is due; its own action gives it its own pending intent.
	/// </summary>
	public const string Backup = "com.annabigihed.veyra.ALARM_BACKUP";

	/// <summary>
	/// The time limit of a fallback notification ended.
	/// </summary>
	public const string Expiry = "com.annabigihed.veyra.ALARM_EXPIRY";

	/// <summary>
	/// The notification of an alarm left the phone without its Dismiss button.
	/// </summary>
	public const string Swiped = "com.annabigihed.veyra.ALARM_SWIPED";

	/// <summary>
	/// Tells the running alarm service that what it sounded ended elsewhere; it names no alarm.
	/// </summary>
	public const string Stop = "com.annabigihed.veyra.ALARM_STOP";

	/// <summary>
	/// The extra with the request code.
	/// </summary>
	public const string Code = "code";

	/// <summary>
	/// The extra with the occurrence.
	/// </summary>
	public const string Id = "id";

	/// <summary>
	/// The log tag of the alarm components, and the start of the tags of their notifications.
	/// </summary>
	public const string Tag = "alarm";

	/// <summary>
	/// The request code of the test alarm; the schedule starts at one.
	/// </summary>
	public const int TestCode = 0;
	#endregion

	#region Static Instances
	/// <summary>
	/// The occurrence of the test alarm.
	/// </summary>
	public static readonly Guid TestId = new("00000000-0000-0000-0000-000000000001");
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds an alarm intent for a component.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="component">The receiver, service or activity.</param>
	/// <param name="action">What to do.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>An explicit intent with the action and, as extras, the request code and occurrence; it has no data.</returns>
	public static Intent For(Context context, Type component, string action, int requestCode, Guid stableId)
	{
		var intent = new Intent(context, component);
		intent.SetAction(action);
		intent.PutExtra(Code, requestCode);
		intent.PutExtra(Id, stableId.ToString("D"));
		return intent;
	}

	/// <summary>
	/// Builds an alarm intent that belongs to one occurrence: its data keeps the pending intent of one occurrence from
	/// being taken over by the next one with the same request code.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="component">The receiver, service or activity.</param>
	/// <param name="action">What to do.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>The intent of <see cref="For"/> with the data <c>veyra://alarm/{occurrence}</c>.</returns>
	public static Intent ForOccurrence(Context context, Type component, string action, int requestCode, Guid stableId)
	{
		var intent = For(context, component, action, requestCode, stableId);
		intent.SetData(Android.Net.Uri.Parse($"veyra://alarm/{stableId:D}"));
		return intent;
	}

	/// <summary>
	/// Names the notification of one occurrence, so that removing it never removes that of another; its id is the request
	/// code.
	/// </summary>
	/// <param name="stableId">The occurrence.</param>
	/// <returns><see cref="Tag"/>, a colon and the occurrence, as in <c>alarm:00000000-0000-0000-0000-000000000001</c>.</returns>
	public static string TagFor(Guid stableId) => $"{Tag}:{stableId:D}";

	/// <summary>
	/// Reads which alarm an intent is about.
	/// </summary>
	/// <param name="intent">The intent.</param>
	/// <returns>The request code and occurrence, or null when it names none.</returns>
	public static (int RequestCode, Guid StableId)? Read(Intent? intent) =>
		intent is not null && Guid.TryParse(intent.GetStringExtra(Id), out var stableId)
			? (intent.GetIntExtra(Code, TestCode), stableId)
			: null;

	/// <summary>
	/// Builds the pending broadcast that rings an alarm.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="flags">How to treat an existing one.</param>
	/// <param name="action">The alarm or its backup.</param>
	/// <returns>The pending intent; null only with NoCreate when none exists.</returns>
	public static PendingIntent? Pending(Context context, int requestCode, Guid stableId, PendingIntentFlags flags, string action = Ring) =>
		PendingIntent.GetBroadcast(
			context,
			requestCode,
			For(context, typeof(AlarmReceiver), action, requestCode, stableId),
			flags | PendingIntentFlags.Immutable);
	#endregion
}
