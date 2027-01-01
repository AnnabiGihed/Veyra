namespace Veyra.Application.Features.Scheduling;

using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Sleep;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Derives working hours from the sleep profile and the day overrides.
/// </summary>
/// <param name="profiles">The sleep profiles.</param>
/// <param name="overrides">The day overrides.</param>
/// <param name="featureGate">The feature switches.</param>
public sealed class WorkCalendar(ISleepProfileRepository profiles, IDayOverrideRepository overrides, IFeatureGate featureGate) : IWorkCalendar
{
	#region IWorkCalendar Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyDictionary<DateOnly, TimeSpanOfWork>> ReadAsync(
		AccountId accountId,
		DateOnly first,
		DateOnly last,
		CancellationToken cancellationToken)
	{
		var days = new Dictionary<DateOnly, TimeSpanOfWork>();
		var allowed = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		var profile = allowed.IsSuccess ? await profiles.FindAsync(accountId, cancellationToken).ConfigureAwait(false) : null;
		if (profile is null)
		{
			return days;
		}

		var settings = profile.ToSettings();
		var changes = await overrides.ListAsync(accountId, first, last, cancellationToken).ConfigureAwait(false);
		var byDate = changes.ToDictionary(change => change.Date, change => change.ToChange());
		for (var date = first; date <= last; date = date.AddDays(1))
		{
			var day = EffectiveDay.Resolve(date, settings.HoursOf(date.DayOfWeek), byDate.GetValueOrDefault(date));
			if (day is { IsWorking: true, Start: { } start, End: { } end })
			{
				days[date] = new TimeSpanOfWork(start, end);
			}
		}

		return days;
	}
	#endregion
}
