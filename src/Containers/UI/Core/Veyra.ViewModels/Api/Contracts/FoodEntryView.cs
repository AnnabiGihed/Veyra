namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one logged food.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="Date">The local day.</param>
/// <param name="ConsumedAtUtc">When.</param>
/// <param name="Meal">The part of the day it was eaten as.</param>
/// <param name="Source">Where it came from.</param>
/// <param name="ReferenceId">The food, recipe or planned meal.</param>
/// <param name="Name">The name at the time of logging.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">What the quantity is counted in.</param>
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
	int Version);
