namespace Veyra.Mobile.Reminders;

using Android.App;
using Android.Content;
using AndroidX.Core.App;
using Veyra.Mobile.Notifications;
using Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Schedules reminders as inexact alarms that also fire while the phone is idle; reminders need no exact time.
///               It notes which ones are armed, so that all can be cancelled when the app's own list is unreadable.
/// </summary>
public sealed class ReminderScheduler : IReminderScheduler, IReminderReset
{
	#region Constants
	/// <summary>
	/// The preferences that map an armed request code to its reminder.
	/// </summary>
	private const string Armed = "veyra.reminders";
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public Task<bool> ScheduleAsync(ReminderRegistration registration, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(registration);
		return Task.FromResult(Schedule(registration));
	}

	/// <inheritdoc />
	public Task CancelAsync(int requestCode, Guid id, CancellationToken cancellationToken)
	{
		var context = Android.App.Application.Context;
		var existing = ReminderIntents.Broadcast(context, requestCode, ReminderIntents.For(context, id), PendingIntentFlags.NoCreate);
		if (existing is not null)
		{
			(context.GetSystemService(Context.AlarmService) as AlarmManager)?.Cancel(existing);
			existing.Cancel();
		}

		Note(context, requestCode, null);
		return Task.CompletedTask;
	}
	#endregion

	#region IReminderReset Implementation
	/// <inheritdoc />
	public async Task CancelAllAsync(CancellationToken cancellationToken)
	{
		var context = Android.App.Application.Context;
		using var armed = context.GetSharedPreferences(Armed, FileCreationMode.Private);
		foreach (var (code, value) in armed?.All?.ToList() ?? [])
		{
			if (int.TryParse(code, System.Globalization.CultureInfo.InvariantCulture, out var requestCode)
				&& Guid.TryParse(value?.ToString(), out var id))
			{
				await CancelAsync(requestCode, id, cancellationToken).ConfigureAwait(false);
			}
		}

		NotificationManagerCompat.From(context)?.CancelAll();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Keeps or forgets which reminder has a request code.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="id">The armed reminder, or null when the code holds none.</param>
	private static void Note(Context context, int requestCode, Guid? id)
	{
		using var armed = context.GetSharedPreferences(Armed, FileCreationMode.Private);
		using var editor = armed?.Edit();
		var key = requestCode.ToString(System.Globalization.CultureInfo.InvariantCulture);
		if (id is { } known)
		{
			editor?.PutString(key, known.ToString("D"));
		}
		else
		{
			editor?.Remove(key);
		}

		editor?.Apply();
	}

	/// <summary>
	/// Arms one reminder.
	/// </summary>
	/// <param name="registration">The reminder.</param>
	/// <returns>False when its notification would not be shown.</returns>
	private static bool Schedule(ReminderRegistration registration)
	{
		var context = Android.App.Application.Context;
		if (!NotificationCenter.CanPost(context, NotificationCenter.ReminderChannel(registration.Category))
			|| context.GetSystemService(Context.AlarmService) is not AlarmManager alarms)
		{
			return false;
		}

		var intent = ReminderIntents.For(context, registration.Id);
		intent.PutExtra(ReminderIntents.Title, registration.Title);
		intent.PutExtra(ReminderIntents.Body, registration.Body);
		intent.PutExtra(ReminderIntents.Category, (int)registration.Category);
		intent.PutExtra(ReminderIntents.Code, registration.RequestCode);
		var pending = ReminderIntents.Broadcast(context, registration.RequestCode, intent, PendingIntentFlags.UpdateCurrent)!; // Null only with NoCreate.

		// Noted first: a stop in between must not leave an alarm that nothing knows about.
		Note(context, registration.RequestCode, registration.Id);
		try
		{
			alarms.SetAndAllowWhileIdle(AlarmType.RtcWakeup, registration.AtUtc.ToUnixTimeMilliseconds(), pending);
			return true;
		}
		catch (Java.Lang.IllegalStateException)
		{
			// Android refuses more than 500 alarms of one app.
			return false;
		}
	}
	#endregion
}
