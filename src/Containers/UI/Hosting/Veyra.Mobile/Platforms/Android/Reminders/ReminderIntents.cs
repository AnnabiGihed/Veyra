namespace Veyra.Mobile.Reminders;

using Android.App;
using Android.Content;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the parts of the reminder intents, so that the scheduler and the receivers agree.
/// </summary>
public static class ReminderIntents
{
	#region Constants
	/// <summary>
	/// The action that posts a reminder.
	/// </summary>
	public const string Post = "com.annabigihed.veyra.REMINDER";

	/// <summary>
	/// The action of the quick drink.
	/// </summary>
	public const string AddWater = "com.annabigihed.veyra.ADD_WATER";

	/// <summary>
	/// The tag of posted reminders.
	/// </summary>
	public const string Tag = "reminder";

	/// <summary>
	/// The extra with the title.
	/// </summary>
	public const string Title = "title";

	/// <summary>
	/// The extra with the text.
	/// </summary>
	public const string Body = "body";

	/// <summary>
	/// The extra with the category.
	/// </summary>
	public const string Category = "category";

	/// <summary>
	/// The extra with the request code.
	/// </summary>
	public const string Code = "code";
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the intent of one reminder; action and data identify it, the extras do not.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="id">The reminder.</param>
	/// <returns>An explicit intent to <see cref="ReminderReceiver"/> with the data <c>veyra://reminder/{id}</c> and no extras.</returns>
	public static Intent For(Context context, Guid id)
	{
		var intent = new Intent(context, typeof(ReminderReceiver));
		intent.SetAction(Post);
		intent.SetData(Android.Net.Uri.Parse($"veyra://reminder/{id}"));
		return intent;
	}

	/// <summary>
	/// Wraps a broadcast so that Android can send it later.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="intent">The broadcast.</param>
	/// <param name="flags">How to treat an existing one.</param>
	/// <returns>The pending intent; null only with NoCreate when none exists.</returns>
	public static PendingIntent? Broadcast(Context context, int requestCode, Intent intent, PendingIntentFlags flags) =>
		PendingIntent.GetBroadcast(context, requestCode, intent, flags | PendingIntentFlags.Immutable);
	#endregion
}
