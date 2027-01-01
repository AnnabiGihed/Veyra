namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the ingredient lines a recipe really uses under the rules of one person, or why it cannot be used.
/// </summary>
/// <param name="Lines">The lines used, substitutes applied and omitted lines gone.</param>
/// <param name="Substitutions">Ingredients replaced.</param>
/// <param name="OmittedIngredientIds">Optional ingredients left out.</param>
/// <param name="BlockedBy">The rule that rules the recipe out, or null.</param>
public sealed record ResolvedRecipe(
	IReadOnlyList<RecipeLine> Lines,
	IReadOnlyList<IngredientSubstitution> Substitutions,
	IReadOnlyList<Guid> OmittedIngredientIds,
	MealConstraint? BlockedBy)
{
	#region Factory Methods
	/// <summary>
	/// Applies the rules to every line: the named ingredient, else the first acceptable substitute, else omission of an
	/// optional line.
	/// </summary>
	/// <param name="content">The recipe.</param>
	/// <param name="rules">The rules of the person.</param>
	/// <param name="ingredients">The published ingredients.</param>
	/// <returns>The resolution.</returns>
	public static ResolvedRecipe From(RecipeContent content, DietaryRules rules, IReadOnlyDictionary<Guid, IngredientDetails> ingredients)
	{
		ArgumentNullException.ThrowIfNull(content);
		ArgumentNullException.ThrowIfNull(rules);
		ArgumentNullException.ThrowIfNull(ingredients);
		List<RecipeLine> lines = [];
		List<IngredientSubstitution> substitutions = [];
		List<Guid> omitted = [];
		MealConstraint? blocked = null;
		foreach (var line in content.Lines)
		{
			var usable = line.SubstituteIds.Prepend(line.IngredientId)
				.Where(id => rules.Reject(id, ingredients.GetValueOrDefault(id)) is null)
				.Cast<Guid?>()
				.FirstOrDefault();
			if (usable is { } chosen)
			{
				lines.Add(line with { IngredientId = chosen });
				if (chosen != line.IngredientId)
				{
					substitutions.Add(new IngredientSubstitution(line.IngredientId, chosen));
				}
			}
			else if (line.IsOptional)
			{
				omitted.Add(line.IngredientId);
			}
			else
			{
				var broken = rules.Reject(line.IngredientId, ingredients.GetValueOrDefault(line.IngredientId));
				blocked = blocked is null || broken < blocked ? broken : blocked;
			}
		}

		return new ResolvedRecipe(lines, substitutions, omitted, blocked);
	}
	#endregion
}
