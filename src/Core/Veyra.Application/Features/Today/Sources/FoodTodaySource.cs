namespace Veyra.Application.Features.Today.Sources;

using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.FoodTracking.Day;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the food progress of the date.
/// </summary>
/// <param name="sender">Reads the day.</param>
public sealed class FoodTodaySource(ISender sender) : ITodaySource
{
	#region Constants
	/// <summary>
	/// The reason of a date without food entries.
	/// </summary>
	private const string NothingLogged = "NothingLogged";
	#endregion

	#region ITodaySource Implementation
	/// <inheritdoc />
	public VeyraFeature Feature => VeyraFeature.FoodTracking;

	/// <inheritdoc />
	public async Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(view);
		var day = await sender.Send(new GetFoodDayQuery(view.Date), cancellationToken).ConfigureAwait(false);
		return TodaySections.From(
			day,
			food => view with { Food = new TodayFood(food, food.Entries.Count == 0 ? NothingLogged : null) },
			reason => view with { Food = new TodayFood(null, reason) });
	}
	#endregion
}
