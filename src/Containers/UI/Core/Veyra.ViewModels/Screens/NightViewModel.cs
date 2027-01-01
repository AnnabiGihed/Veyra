namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Records a night with two taps, at any hour: one when the person goes to sleep and one when they wake up.
///               Reminders stay silent in between.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="drafts">Keeps the night that began.</param>
/// <param name="submitter">Hands over the night.</param>
/// <param name="alarms">Knows the next wake alarm.</param>
/// <param name="reminders">Silences the reminders and brings them back.</param>
/// <param name="synchronizer">Sends the night.</param>
public sealed class NightViewModel(
	ScreenServices services,
	IDraftStore drafts,
	DraftSubmitter submitter,
	IAlarmCoordinator alarms,
	IReminderCoordinator reminders,
	IDeviceSynchronizer synchronizer) : ScreenViewModel(services)
{
	#region Static Instances
	/// <summary>
	/// The shortest night the server accepts.
	/// </summary>
	private static readonly TimeSpan Shortest = TimeSpan.FromMinutes(30);

	/// <summary>
	/// The longest night the server accepts.
	/// </summary>
	private static readonly TimeSpan Longest = TimeSpan.FromHours(18);

	/// <summary>
	/// How long reminders stay silent when no alarm rings earlier.
	/// </summary>
	private static readonly TimeSpan LongestSilence = TimeSpan.FromHours(12);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the night that began, or <see langword="null"/>.
	/// </summary>
	public StartedNight? Night { get; private set; }

	/// <summary>
	/// Gets the home time zone in which times are shown and typed.
	/// </summary>
	public TimeZoneInfo Zone { get; private set; } = TimeZoneInfo.Utc;

	/// <summary>
	/// Gets or sets how well the person slept, from 1 to 5, or <see langword="null"/>.
	/// </summary>
	public int? Quality { get; set; }

	/// <summary>
	/// Gets or sets the time the person woke up when they forgot to say so.
	/// </summary>
	public TimeOnly? WokeAt { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Begins the night now and silences the reminders.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the phone is silent.</returns>
	public async Task GoToSleepAsync(CancellationToken cancellationToken)
	{
		var now = Services.Clock.GetUtcNow();
		var known = alarms.Latest;
		var night = new StartedNight(Guid.CreateVersion7(), now, FindQuietEnd(known, now));
		if (!await StoreAsync(state => state.Night is null ? state with { Night = night } : state, cancellationToken).ConfigureAwait(false))
		{
			return;
		}

		await reminders.RestoreAsync(cancellationToken).ConfigureAwait(false);
		if (known is null)
		{
			await ShortenSilenceAsync(night, cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Forgets the night that began, because the person stays up.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the reminders are back.</returns>
	public async Task StayUpAsync(CancellationToken cancellationToken)
	{
		if (await StoreAsync(state => state with { Night = null }, cancellationToken).ConfigureAwait(false))
		{
			await reminders.RestoreAsync(cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Ends the night now, or at the time kept from an earlier try that could not be stored.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the night is saved or the person is told why not.</returns>
	public Task WakeUpAsync(CancellationToken cancellationToken) =>
		EndAsync(Night?.Finished?.WokeAtUtc ?? Services.Clock.GetUtcNow(), cancellationToken);

	/// <summary>
	/// Ends the night at the first time after bedtime that the clock showed <see cref="WokeAt"/>.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the night is saved or the person is told why not.</returns>
	public Task WakeUpEarlierAsync(CancellationToken cancellationToken)
	{
		if (WokeAt is not { } time)
		{
			SayFillIn();
			return Task.CompletedTask;
		}

		if (Night is not { } night)
		{
			return Task.CompletedTask;
		}

		var bedDay = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(night.BedAtUtc, Zone).DateTime);
		var woke = ToUtc(bedDay, time);
		if (woke <= night.BedAtUtc)
		{
			woke = ToUtc(bedDay.AddDays(1), time);
		}

		if (woke > Services.Clock.GetUtcNow())
		{
			Say("Night.NotYet", isProblem: true);
			return Task.CompletedTask;
		}

		return EndAsync(woke, cancellationToken);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		Zone = await HomeZoneAsync(cancellationToken).ConfigureAwait(false);
		Night = (await drafts.ReadAsync(cancellationToken).ConfigureAwait(false)).Night;
		Quality ??= Night?.Finished?.Quality;
		if (Night is { } night && night.QuietUntilUtc <= Services.Clock.GetUtcNow())
		{
			WokeAt ??= TimeOnly.FromDateTime(TimeZoneInfo.ConvertTime(night.QuietUntilUtc, Zone).DateTime);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Chooses when reminders sound again. It is fixed at bedtime: an alarm that is moved or switched off later must not
	/// lengthen the silence.
	/// </summary>
	/// <param name="report">The registered alarms, or <see langword="null"/> when they are not known yet.</param>
	/// <param name="bedAtUtc">When the person went to bed.</param>
	/// <returns>The next alarm, or the longest silence when none rings before that.</returns>
	private static DateTimeOffset FindQuietEnd(AlarmReport? report, DateTimeOffset bedAtUtc) =>
		(report?.Statuses ?? [])
			.Select(status => status.Alarm.RingAtUtc)
			.Where(ring => ring > bedAtUtc)
			.Append(bedAtUtc + LongestSilence)
			.Min();

	/// <summary>
	/// Ends the silence at the next alarm when the app had not read the alarms yet at bedtime. The silence began before this,
	/// because reading them can wait for a slow connection.
	/// </summary>
	/// <param name="night">The night that began.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the reminders are registered again.</returns>
	private async Task ShortenSilenceAsync(StartedNight night, CancellationToken cancellationToken)
	{
		var quietUntil = FindQuietEnd(await alarms.RestoreAsync(cancellationToken).ConfigureAwait(false), night.BedAtUtc);
		if (quietUntil < night.QuietUntilUtc
			&& await StoreAsync(state => state.Night?.OperationId == night.OperationId ? state with { Night = state.Night with { QuietUntilUtc = quietUntil } } : state, cancellationToken).ConfigureAwait(false))
		{
			await reminders.RestoreAsync(cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Saves the night and brings the reminders back.
	/// </summary>
	/// <param name="wokeAtUtc">When the person woke up.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the night is saved or the person is told why not.</returns>
	private async Task EndAsync(DateTimeOffset wokeAtUtc, CancellationToken cancellationToken)
	{
		if (Night is not { } night)
		{
			return;
		}

		var problem = FindLengthProblem(wokeAtUtc - night.BedAtUtc)
			?? (await IsNightTakenAsync(wokeAtUtc, cancellationToken).ConfigureAwait(false) ? "Night.AlreadyLogged" : null);
		if (problem is not null)
		{
			Say(problem, isProblem: true);
			return;
		}

		var request = new LogSleepRequest(
			night.BedAtUtc, wokeAtUtc, SleepSource.Manual, null, Quality, night.OperationId, Services.Clock.GetUtcNow());
		if (!await StoreAsync(state => state.Night is null ? state : state with { Night = state.Night with { Finished = request } }, cancellationToken).ConfigureAwait(false))
		{
			return;
		}

		var outcome = await submitter.SubmitAsync(cancellationToken).ConfigureAwait(false);
		await reminders.RestoreAsync(cancellationToken).ConfigureAwait(false);
		await LoadAsync(cancellationToken).ConfigureAwait(false);
		if (!DraftSubmitter.IsStored(outcome))
		{
			Say($"Outbox.{outcome}", isProblem: true);
			return;
		}

		Quality = null;
		WokeAt = null;
		Say("Night.Saved", isProblem: false);
		await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Explains a length the server would refuse.
	/// </summary>
	/// <param name="length">The time in bed.</param>
	/// <returns>The key of the message, or <see langword="null"/>.</returns>
	private static string? FindLengthProblem(TimeSpan length)
	{
		if (length < Shortest)
		{
			return "Night.TooShort";
		}

		return length > Longest ? "Night.TooLong" : null;
	}

	/// <summary>
	/// Tells whether the person already typed in a night for that morning, which the server accepts once.
	/// </summary>
	/// <param name="wokeAtUtc">When the person woke up.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when there is one; an unreachable server counts as none and decides later.</returns>
	private async Task<bool> IsNightTakenAsync(DateTimeOffset wokeAtUtc, CancellationToken cancellationToken)
	{
		var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(wokeAtUtc, Zone).DateTime);
		var waiting = await PendingAsync(OfflineActionKind.LogSleep, cancellationToken).ConfigureAwait(false);
		if (waiting.Any(action => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(action.Body.GetProperty("wokeAtUtc").GetDateTimeOffset(), Zone).DateTime) == date))
		{
			return true;
		}

		var logs = await Services.Api.SendAsync(Endpoints.SleepLogs(date, date), cancellationToken).ConfigureAwait(false);
		return logs.Value?.Any(log => log.Date == date && log.Source == SleepSource.Manual) == true;
	}

	/// <summary>
	/// Turns a time on the home clock into an instant.
	/// </summary>
	/// <param name="date">The local date.</param>
	/// <param name="time">The local time.</param>
	/// <returns>The instant; a time skipped by the change to summer time moves one hour on.</returns>
	private DateTimeOffset ToUtc(DateOnly date, TimeOnly time)
	{
		var local = date.ToDateTime(time);
		if (Zone.IsInvalidTime(local))
		{
			local = local.AddHours(1);
		}

		return new DateTimeOffset(local, Zone.GetUtcOffset(local)).ToUniversalTime();
	}

	/// <summary>
	/// Saves a change on the phone and shows it.
	/// </summary>
	/// <param name="change">The change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when it is saved.</returns>
	private async Task<bool> StoreAsync(Func<DraftState, DraftState> change, CancellationToken cancellationToken)
	{
		if (await drafts.UpdateAsync(change, cancellationToken).ConfigureAwait(false) is not { } state)
		{
			Say("Outbox.NotStored", isProblem: true);
			return false;
		}

		Night = state.Night;
		ClearMessage();
		return true;
	}
	#endregion
}
