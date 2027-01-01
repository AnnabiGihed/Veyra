namespace Veyra.Application.Features.Today.Sources;

using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Supplements.GetSupplementDay;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the doses of the date.
/// </summary>
/// <param name="sender">Reads the day.</param>
public sealed class SupplementTodaySource(ISender sender) : ITodaySource
{
	#region ITodaySource Implementation
	/// <inheritdoc />
	public VeyraFeature Feature => VeyraFeature.Supplements;

	/// <inheritdoc />
	public async Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(view);
		var day = await sender.Send(new GetSupplementDayQuery(view.Date), cancellationToken).ConfigureAwait(false);
		return TodaySections.From(
			day,
			doses => view with { Supplements = new TodaySupplements(doses, doses.Count == 0 ? TodaySections.NothingPlanned : null) },
			reason => view with { Supplements = new TodaySupplements([], reason) });
	}
	#endregion
}
