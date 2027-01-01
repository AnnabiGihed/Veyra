namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a recipe in a list.
/// </summary>
/// <param name="Id">The recipe.</param>
/// <param name="IsCustom">Whether it is the person's own.</param>
/// <param name="Name">The recipe in the person's language.</param>
/// <param name="Cuisine">The cooking tradition.</param>
/// <param name="MealKinds">The meals it suits.</param>
/// <param name="AttendedMinutes">Minutes at the stove.</param>
/// <param name="Allergens">The computed allergens.</param>
/// <param name="KcalPerServing">Energy of one serving.</param>
public sealed record RecipeSummaryView(
	Guid Id,
	bool IsCustom,
	string Name,
	Cuisine Cuisine,
	IReadOnlyList<MealKind> MealKinds,
	int AttendedMinutes,
	IReadOnlyList<Allergen> Allergens,
	decimal KcalPerServing);
