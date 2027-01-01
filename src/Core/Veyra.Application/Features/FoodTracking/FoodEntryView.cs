namespace Veyra.Application.Features.FoodTracking;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.FoodTracking;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one logged food.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="Date">The local day.</param>
/// <param name="ConsumedAtUtc">When.</param>
/// <param name="Meal">The meal.</param>
/// <param name="Source">Where it came from.</param>
/// <param name="ReferenceId">The food, recipe or planned meal.</param>
/// <param name="Name">The name at the time of logging.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">The unit.</param>
/// <param name="Nutrients">The energy and nutrients of the amount.</param>
/// <param name="Version">The version to send with a change.</param>
public sealed record FoodEntryView(
	Guid Id,
	DateOnly Date,
	DateTimeOffset ConsumedAtUtc,
	MealKind Meal,
	FoodSource Source,
	Guid? ReferenceId,
	string Name,
	decimal Quantity,
	MeasureUnit Unit,
	Nutrients Nutrients,
	int Version)
{
	#region Factory Methods
	/// <summary>
	/// Shows an entry.
	/// </summary>
	/// <param name="entry">The entry.</param>
	/// <returns>The view.</returns>
	public static FoodEntryView From(FoodEntry entry)
	{
		ArgumentNullException.ThrowIfNull(entry);
		return new(
			entry.Id.Value,
			entry.Date,
			entry.ConsumedAtUtc,
			entry.Consumption.Meal,
			entry.Snapshot.Source,
			entry.Snapshot.ReferenceId,
			entry.Snapshot.Name,
			entry.Consumption.Quantity,
			entry.Snapshot.Unit,
			entry.Total,
			entry.Version);
	}
	#endregion
}
