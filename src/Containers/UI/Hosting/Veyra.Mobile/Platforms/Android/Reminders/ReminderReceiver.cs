namespace Veyra.Mobile.Reminders;

using Android.App;
using Android.Content;
using AndroidX.Core.App;
using Veyra.Mobile.Device;
using Veyra.Mobile.Notifications;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Posts a reminder when its time comes; everything it shows travels in the intent, so it needs no app data.
/// </summary>
[BroadcastReceiver(Enabled = true, Exported = false)]
public sealed class ReminderReceiver : BroadcastReceiver
{
	#region Static Instances
	/// <summary>
	/// How long reading the language and the amount may delay a reminder; well within the time of a broadcast.
	/// </summary>
	private static readonly TimeSpan ReadLimit = TimeSpan.FromSeconds(5);
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public override void OnReceive(Context? context, Intent? intent)
	{
		if (context is null || intent is null)
		{
			return;
		}

		var category = (ReminderCategory)intent.GetIntExtra(ReminderIntents.Category, 0);
		var code = intent.GetIntExtra(ReminderIntents.Code, 0);
		var body = intent.GetStringExtra(ReminderIntents.Body);
		var builder = NotificationCenter.Create(context, NotificationCenter.ReminderChannel(category));
		builder.SetContentTitle(intent.GetStringExtra(ReminderIntents.Title));
		builder.SetContentText(body);
		builder.SetContentIntent(NotificationCenter.OpenApp(context));
		builder.SetAutoCancel(true);
		builder.SetCategory(NotificationCompat.CategoryReminder);

		// The text can name a supplement or a routine, so a locked screen hides it.
		builder.SetVisibility(NotificationCompat.VisibilityPrivate);
		HostServices.Continue(this, async cancellationToken =>
		{
			using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			limit.CancelAfter(ReadLimit);

			// The reminder is posted whatever can be read: its words are in the intent.
			await ApplyLanguageAsync(limit.Token).ConfigureAwait(false);
			builder.SetPublicVersion(LockScreenVersion(context, category));
			if (category == ReminderCategory.Water)
			{
				await AddWaterActionAsync(context, builder, code, limit.Token).ConfigureAwait(false);
			}

			NotificationCenter.Post(context, code, ReminderIntents.Tag, builder);
		});
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Takes the person's language when it can be read in time; otherwise the one in use stays.
	/// </summary>
	/// <param name="cancellationToken">A token that ends the wait.</param>
	/// <returns>A task that completes when the wait ended.</returns>
	private static async Task ApplyLanguageAsync(CancellationToken cancellationToken)
	{
		try
		{
			await HostServices.Get<DeviceRestore>().ApplyLanguageAsync(cancellationToken).WaitAsync(cancellationToken).ConfigureAwait(false);
		}

		// Nothing may keep the reminder from being posted.
		catch (Exception exception) when (exception is not OutOfMemoryException)
		{
			Android.Util.Log.Warn(ReminderIntents.Tag, $"The language could not be read: {exception.GetType().Name}.");
		}
	}

	/// <summary>
	/// Adds the button of the quick drink, only when the amount it records can be read in time, so that its label is never a
	/// guess.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="builder">The reminder.</param>
	/// <param name="code">The request code of the reminder.</param>
	/// <param name="cancellationToken">A token that ends the wait.</param>
	/// <returns>A task that completes when the button was added or left out.</returns>
	private static async Task AddWaterActionAsync(Context context, NotificationCompat.Builder builder, int code, CancellationToken cancellationToken)
	{
		try
		{
			var amount = await HostServices.Get<QuickWater>().AmountAsync(cancellationToken).WaitAsync(cancellationToken).ConfigureAwait(false);
			var tap = new Intent(context, typeof(WaterActionReceiver));
			tap.SetAction(ReminderIntents.AddWater);
			tap.PutExtra(ReminderIntents.Code, code);
			var action = ReminderIntents.Broadcast(context, code, tap, PendingIntentFlags.UpdateCurrent);
			builder.AddAction(0, string.Format(System.Globalization.CultureInfo.CurrentCulture, HostServices.Texts().AddWater, amount), action);
		}

		// Nothing may keep the reminder from being posted.
		catch (Exception exception) when (exception is not OutOfMemoryException)
		{
			Android.Util.Log.Warn(ReminderIntents.Tag, $"The quick amount could not be read: {exception.GetType().Name}.");
		}
	}

	/// <summary>
	/// Makes what a locked screen shows: that there is a reminder, never what it is about.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="category">The category of the reminder.</param>
	/// <returns>The neutral notification.</returns>
	private static Notification LockScreenVersion(Context context, ReminderCategory category)
	{
		var builder = NotificationCenter.Create(context, NotificationCenter.ReminderChannel(category));
		builder.SetContentTitle("Veyra");
		builder.SetContentText(HostServices.Texts().HiddenReminder);
		return builder.Build()!; // The builder always builds.
	}
	#endregion
}
