namespace Veyra.Domain.Features.Meals;

using System.Globalization;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What the guidance in force excludes, expanded from its stored values.
/// </summary>
/// <param name="Allergens">The excluded allergens.</param>
/// <param name="Groups">The excluded food groups.</param>
/// <param name="IngredientIds">The individually excluded ingredients.</param>
public sealed record GuidanceExclusions(
	IReadOnlyList<Allergen> Allergens,
	IReadOnlyList<FoodGroup> Groups,
	IReadOnlyList<Guid> IngredientIds)
{
	#region Static Instances
	/// <summary>
	/// Gets the exclusions of someone without guidance: none.
	/// </summary>
	public static GuidanceExclusions None { get; } = new([], [], []);
	#endregion

	#region Factory Methods
	/// <summary>
	/// Expands stored guidance values into what they exclude.
	/// </summary>
	/// <param name="values">Canonical vocabulary values and ingredient identifiers.</param>
	/// <returns>The exclusions.</returns>
	/// <exception cref="InvalidOperationException">A value is neither, which would otherwise let an excluded food through unnoticed.</exception>
	public static GuidanceExclusions From(IEnumerable<string> values)
	{
		ArgumentNullException.ThrowIfNull(values);
		List<Allergen> allergens = [];
		List<FoodGroup> groups = [];
		List<Guid> ids = [];
		foreach (var value in values)
		{
			if (GuidanceVocabulary.Find(value) is { } entry)
			{
				allergens.AddRange(entry.Allergens);
				groups.AddRange(entry.Groups);
			}
			else
			{
				ids.Add(Guid.TryParse(value, CultureInfo.InvariantCulture, out var id)
					? id
					: throw new InvalidOperationException($"The stored guidance exclusion '{value}' is not known."));
			}
		}

		return new([.. allergens.Distinct()], [.. groups.Distinct()], [.. ids.Distinct()]);
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Checks whether an ingredient is excluded.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="ingredient">Its details.</param>
	/// <returns><see langword="true"/> when guidance excludes it.</returns>
	public bool Excludes(Guid ingredientId, IngredientDetails ingredient)
	{
		ArgumentNullException.ThrowIfNull(ingredient);
		return IngredientIds.Contains(ingredientId)
			|| ingredient.Allergens.Intersect(Allergens).Any()
			|| ingredient.Groups.Intersect(Groups).Any();
	}
	#endregion
}
