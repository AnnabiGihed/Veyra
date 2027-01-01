namespace Veyra.Application.Features.FoodTracking;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.FoodTracking;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what a person says they ate; the server works out the values.
/// </summary>
/// <param name="Source">Where it comes from.</param>
/// <param name="ReferenceId">The food, recipe or planned meal.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">The unit; null takes the unit of the source.</param>
/// <param name="Meal">The meal.</param>
/// <param name="ConsumedAtUtc">When.</param>
/// <param name="Kcal">The energy of a quick entry, per unit of quantity.</param>
/// <param name="Protein">The protein of a quick entry, per unit of quantity.</param>
/// <param name="Name">The name of a quick entry.</param>
public sealed record LoggedFood(
	FoodSource Source,
	Guid? ReferenceId,
	decimal Quantity,
	MeasureUnit? Unit,
	MealKind Meal,
	DateTimeOffset ConsumedAtUtc,
	decimal? Kcal,
	decimal? Protein,
	string? Name);
