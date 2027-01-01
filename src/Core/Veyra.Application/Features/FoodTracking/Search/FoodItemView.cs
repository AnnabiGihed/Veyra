namespace Veyra.Application.Features.FoodTracking.Search;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a food that can be logged.
/// </summary>
/// <param name="Id">The food.</param>
/// <param name="IsCustom">Whether it is the person's own.</param>
/// <param name="Name">The name.</param>
/// <param name="Brand">The brand.</param>
/// <param name="Barcode">The code.</param>
/// <param name="Unit">Grams or millilitres.</param>
/// <param name="ServingSize">One serving.</param>
/// <param name="PerHundred">The values per 100 grams or millilitres.</param>
/// <param name="Allergens">The allergens.</param>
public sealed record FoodItemView(
	Guid Id,
	bool IsCustom,
	string Name,
	string? Brand,
	string? Barcode,
	MeasureUnit Unit,
	decimal ServingSize,
	Nutrients PerHundred,
	IReadOnlyList<Allergen> Allergens)
{
	#region Factory Methods
	/// <summary>
	/// Shows a food.
	/// </summary>
	/// <param name="food">The food.</param>
	/// <param name="language">The language.</param>
	/// <returns>The view.</returns>
	public static FoodItemView From(Food food, AppLanguage language)
	{
		ArgumentNullException.ThrowIfNull(food);
		var details = food.Details;
		return new(
			food.Id.Value,
			food.OwnerAccountId is not null,
			details.Name.For(language),
			details.Brand,
			details.Barcode,
			details.Unit,
			details.ServingSize,
			details.Nutrients,
			details.Allergens);
	}
	#endregion
}
