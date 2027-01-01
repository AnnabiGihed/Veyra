namespace Veyra.Domain.Features.Health;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One thing guidance can ask to avoid, with everything it excludes and the words that name it.
/// </summary>
/// <param name="Value">The canonical name that is stored.</param>
/// <param name="Allergens">The allergens excluded.</param>
/// <param name="Groups">The food groups excluded.</param>
/// <param name="Terms">The other words, in English, French and Dutch, that resolve to this entry.</param>
public sealed record GuidanceExclusionEntry(
	string Value,
	IReadOnlyList<Allergen> Allergens,
	IReadOnlyList<FoodGroup> Groups,
	IReadOnlyList<string> Terms);
