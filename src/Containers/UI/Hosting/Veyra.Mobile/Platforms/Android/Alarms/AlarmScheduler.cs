namespace Veyra.Mobile.Alarms;

using AndroidX.Core.App;
using Veyra.Mobile.Device;
using Veyra.Mobile.Notifications;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers wake alarms with Android and keeps the alarm book in step, which rings and restores them without
///               the app.
/// </summary>
/// <param name="book">The alarm book.</param>
/// <param name="registrar">Decides what is armed and cancelled.</param>
/// <param name="ringer">Knows which alarm sounds.</param>
/// <param name="clock">Tells the time.</param>
public sealed class AlarmScheduler(AlarmBook book, AlarmRegistrar registrar, AlarmRinger ringer, TimeProvider clock) : IAlarmScheduler
{
	#region Public Methods
	/// <inheritdoc />
	public Task<bool> RegisterAsync(AlarmRegistration registration, CancellationToken cancellationToken) =>
		Task.FromResult(registrar.Register(registration, ringer.Ringing?.RequestCode));

	/// <inheritdoc />
	public Task CancelAsync(int requestCode, Guid stableId, CancellationToken cancellationToken)
	{
		Remove(requestCode, requestCode);
		return Task.CompletedTask;
	}

	/// <inheritdoc />
	public Task CancelRangeAsync(int firstRequestCode, int lastRequestCode, CancellationToken cancellationToken)
	{
		Remove(firstRequestCode, lastRequestCode);
		return Task.CompletedTask;
	}

	/// <inheritdoc />
	public Task<bool> NotifyMissedAsync(MissedAlarmNotice notice, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(notice);
		if (HasEndedOnPhone(notice.StableId))
		{
			// The phone already dismissed it or announced it as missed; only the record of that is still waiting.
			return Task.FromResult(true);
		}

		return Task.FromResult(AlarmNotifications.Missed(Android.App.Application.Context, notice.StableId, notice.Title, notice.Body));
	}

	/// <inheritdoc />
	public Task<bool> ScheduleTestAsync(TimeSpan delay, string title, CancellationToken cancellationToken)
	{
		var context = Android.App.Application.Context;
		if (!NotificationCenter.CanPost(context, NotificationCenter.AlarmChannel))
		{
			return Task.FromResult(false);
		}

		var at = clock.GetUtcNow() + delay;
		var local = TimeOnly.FromDateTime(clock.GetLocalNow().Add(delay).DateTime);
		var zone = Java.Util.TimeZone.Default?.ID ?? TimeZoneInfo.Local.Id;
		var registration = new AlarmRegistration(AlarmIntents.TestCode, AlarmIntents.TestId, at, local, zone, IsExact: true, title, title);
		return Task.FromResult(registrar.Register(registration, ringer.Ringing?.RequestCode));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Says whether the book holds an end of the occurrence, dismissed or missed on the phone, that still waits to be
	/// recorded. An unreadable book says no, because a second notice is better than none.
	/// </summary>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>True when it does.</returns>
	private bool HasEndedOnPhone(Guid stableId)
	{
		try
		{
			return book.IsDismissalWaiting(stableId);
		}
		catch (IOException)
		{
			return false;
		}
	}

	/// <summary>
	/// Cancels, silences and forgets a range of request codes.
	/// </summary>
	/// <param name="first">The first code, included.</param>
	/// <param name="last">The last code, included.</param>
	private void Remove(int first, int last)
	{
		if (ringer.Cancel(first, last))
		{
			AlarmRingService.RequestStop(Android.App.Application.Context);
		}
	}
	#endregion
}
