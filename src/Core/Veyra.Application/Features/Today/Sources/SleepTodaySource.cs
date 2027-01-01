namespace Veyra.Application.Features.Today.Sources;

using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Scheduling.GetAlarms;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the alarm of the date, while it is still to ring.
/// </summary>
/// <param name="sender">Reads the alarms.</param>
public sealed class SleepTodaySource(ISender sender) : ITodaySource
{
	#region ITodaySource Implementation
	/// <inheritdoc />
	public VeyraFeature Feature => VeyraFeature.Sleep;

	/// <inheritdoc />
	public async Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(view);
		var alarms = await sender.Send(new GetAlarmsQuery(), cancellationToken).ConfigureAwait(false);
		return TodaySections.From(
			alarms,
			schedule =>
			{
				var next = schedule.Alarms.FirstOrDefault(alarm => alarm.Date == view.Date);
				return view with { Sleep = new TodaySleep(next, next is null ? TodaySections.NothingPlanned : null) };
			},
			reason => view with { Sleep = new TodaySleep(null, reason) });
	}
	#endregion
}
