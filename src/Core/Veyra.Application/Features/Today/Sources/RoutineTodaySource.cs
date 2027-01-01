namespace Veyra.Application.Features.Today.Sources;

using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Scheduling.GetPlanDay;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the routine tasks of the date.
/// </summary>
/// <param name="sender">Reads the planned day.</param>
public sealed class RoutineTodaySource(ISender sender) : ITodaySource
{
	#region ITodaySource Implementation
	/// <inheritdoc />
	public VeyraFeature Feature => VeyraFeature.Routines;

	/// <inheritdoc />
	public async Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(view);
		var day = await sender.Send(new GetPlanDayQuery(view.Date), cancellationToken).ConfigureAwait(false);
		return TodaySections.From(
			day,
			planned => view with { Routines = new TodayRoutines(planned.Tasks, planned.Tasks.Count == 0 ? TodaySections.NothingPlanned : null) },
			reason => view with { Routines = new TodayRoutines([], reason) });
	}
	#endregion
}
