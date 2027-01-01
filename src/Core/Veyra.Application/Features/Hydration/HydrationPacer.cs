namespace Veyra.Application.Features.Hydration;

using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Hydration;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Places the water reminders of one day. The moments of a day are fixed by its waking window, target and serving; the
///               time of day and the drinks only settle them.
/// </summary>
/// <param name="hydration">The drinks and settings.</param>
/// <param name="targetReader">The target of the day.</param>
/// <param name="calendar">The local time.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="plans">The confirmed plan, which gives the waking hours of a planned day.</param>
/// <param name="clock">The current instant, which tells which reminders of today are still to come.</param>
public sealed class HydrationPacer(
	IHydrationRepository hydration,
	HydrationTargetReader targetReader,
	AccountCalendar calendar,
	IFeatureGate featureGate,
	ISchedulePlanRepository plans,
	TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Gives the reminders of a date.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="date">Yesterday, today or a coming date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The reminders in order; empty for an earlier date, without settings or without a target.</returns>
	public async Task<IReadOnlyList<WaterSlot>> PlanAsync(AccountId accountId, DateOnly date, CancellationToken cancellationToken)
	{
		var target = await targetReader.ReadAsync(accountId, date, false, cancellationToken).ConfigureAwait(false);
		if (target.IsFailure)
		{
			return [];
		}

		var entries = await hydration.ListAsync(accountId, date, date, cancellationToken).ConfigureAwait(false);
		return await PlaceAsync(accountId, date, target.Value.TargetMl, entries, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Gives the local times of the reminders of today that are still to come.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="date">The date; other days than today have none.</param>
	/// <param name="targetMl">The adjusted target, which decides whether a reminder is settled.</param>
	/// <param name="entries">The drinks of the date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The times.</returns>
	public async Task<IReadOnlyList<TimeOnly>> TodayAsync(
		AccountId accountId,
		DateOnly date,
		int targetMl,
		IReadOnlyList<WaterEntry> entries,
		CancellationToken cancellationToken)
	{
		if (date != await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false))
		{
			return [];
		}

		var now = clock.GetUtcNow();
		var slots = await PlaceAsync(accountId, date, targetMl, entries, cancellationToken).ConfigureAwait(false);
		return [.. slots.Where(slot => slot.AtUtc > now && !slot.IsSettled).Select(slot => slot.Time)];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Places the reminders of one date.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="date">The date.</param>
	/// <param name="targetMl">The adjusted target, which decides whether a reminder is settled.</param>
	/// <param name="entries">The drinks of the date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The reminders.</returns>
	private async Task<IReadOnlyList<WaterSlot>> PlaceAsync(
		AccountId accountId,
		DateOnly date,
		int targetMl,
		IReadOnlyList<WaterEntry> entries,
		CancellationToken cancellationToken)
	{
		var zone = await calendar.GetZoneAsync(accountId, cancellationToken).ConfigureAwait(false);
		var today = await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false);
		var settings = await hydration.FindSettingsAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (date < today.AddDays(-1) || settings is null)
		{
			return [];
		}

		var pacing = await targetReader.ReadUnadjustedAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (pacing.IsFailure)
		{
			return [];
		}

		var following = await hydration.ListAsync(accountId, date.AddDays(1), date.AddDays(1), cancellationToken).ConfigureAwait(false);

		var choices = await ChoicesOfDayAsync(accountId, settings.ToDetails(), date, today, zone, cancellationToken).ConfigureAwait(false);
		return
		[
			.. WaterPacing.Slots(choices, pacing.Value.TargetMl).Select(time =>
			{
				var day = time < choices.WakingFrom ? date.AddDays(1) : date;
				var at = LocalTimeResolver.Resolve(day.ToDateTime(time), zone).AtUtc;
				return new WaterSlot(at, time, WaterPacing.IsSettled(at, targetMl, entries, following));
			}),
		];
	}

	/// <summary>
	/// Takes the waking hours from the confirmed plan when sleep planning is on and the plan knows both the wake time of the
	/// day and the wind-down that follows it; otherwise the chosen hours stay.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="choices">The chosen hours and reminder choices.</param>
	/// <param name="date">The day.</param>
	/// <param name="today">The current local date; an earlier day is read from the plan that was confirmed for it.</param>
	/// <param name="zone">The home zone.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The choices that apply to the day.</returns>
	private async Task<HydrationDetails> ChoicesOfDayAsync(
		AccountId accountId,
		HydrationDetails choices,
		DateOnly date,
		DateOnly today,
		TimeZoneInfo zone,
		CancellationToken cancellationToken)
	{
		var sleep = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (sleep.IsFailure)
		{
			return choices;
		}

		// A plan confirmed after midnight no longer holds the day before, whose evening still runs on the plan of then.
		var plan = date < today
			? (await plans.ListCoveringAsync(accountId, date, date, cancellationToken).ConfigureAwait(false))
				.LastOrDefault(revision => revision.Days.Any(day => day.Date == date))
			: await plans.FindActiveAsync(accountId, cancellationToken).ConfigureAwait(false);
		var wake = plan?.Days.FirstOrDefault(day => day.Date == date)?.WakeAtUtc;

		// A day's wind-down belongs to the evening before it, so the one after this wake is on the next date.
		var windDown = plan?.Days.FirstOrDefault(day => day.Date == date.AddDays(1))?.WindDownAtUtc;
		return wake is { } from && windDown is { } to
			? choices.AwakeBetween(LocalTime(from, zone), LocalTime(to, zone))
			: choices;
	}

	/// <summary>
	/// Gives the wall-clock time of an instant.
	/// </summary>
	/// <param name="instant">The instant.</param>
	/// <param name="zone">The home zone.</param>
	/// <returns>The local time.</returns>
	private static TimeOnly LocalTime(DateTimeOffset instant, TimeZoneInfo zone) =>
		TimeOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, zone).DateTime);
	#endregion
}
