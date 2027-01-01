namespace Veyra.Application.Features.Today.Sources;

using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the trip of the open list.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="trips">Plans the trip.</param>
public sealed class ShoppingTodaySource(IAccountContext context, ShoppingTripReader trips) : ITodaySource
{
	#region Constants
	/// <summary>
	/// The reason when no list is open.
	/// </summary>
	private const string NoList = "NoList";
	#endregion

	#region ITodaySource Implementation
	/// <inheritdoc />
	public VeyraFeature Feature => VeyraFeature.Shopping;

	/// <inheritdoc />
	public async Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(view);
		var planned = await trips.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var section = planned is null
			? new TodayShopping(null, 0, null, NoList)
			: new TodayShopping(planned.List.Id.Value, planned.List.Lines.Count(line => line.ToBuy > 0 && !line.IsChecked), planned.Trip, null);
		return view with { Shopping = section };
	}
	#endregion
}
