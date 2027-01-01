namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a replayable entry of something eaten; the server works out the values.
/// </summary>
/// <param name="OperationId">The identifier the phone chose.</param>
/// <param name="RecordedAtUtc">When the person acted.</param>
/// <param name="Source">Where it comes from.</param>
/// <param name="ReferenceId">The food, recipe or planned meal.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">The unit of the quantity, or <see langword="null"/> when it counts servings.</param>
/// <param name="Meal">The part of the day it was eaten as.</param>
/// <param name="ConsumedAtUtc">When it was eaten.</param>
/// <param name="Kcal">The energy of a quick entry, per unit.</param>
/// <param name="Protein">The protein of a quick entry, per unit.</param>
/// <param name="Name">The name of a quick entry.</param>
public sealed record LogFoodRequest(
	Guid OperationId,
	DateTimeOffset RecordedAtUtc,
	FoodSource Source,
	Guid? ReferenceId,
	decimal Quantity,
	MeasureUnit? Unit,
	MealKind Meal,
	DateTimeOffset ConsumedAtUtc,
	decimal? Kcal,
	decimal? Protein,
	string? Name);
