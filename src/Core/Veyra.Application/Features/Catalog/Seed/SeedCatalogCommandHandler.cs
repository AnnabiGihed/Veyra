namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the shipped ingredients, recipes and foods that are missing, already published.
/// </summary>
/// <param name="source">Reads the shipped content.</param>
/// <param name="ingredients">The ingredients.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="foods">The foods.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SeedCatalogCommandHandler(
	ICatalogSampleSource source,
	IIngredientRepository ingredients,
	IRecipeRepository recipes,
	IFoodRepository foods,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SeedCatalogCommand>
{
	#region Public Methods
	/// <summary>
	/// Adds what is missing.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A success, also when nothing was missing, or why shipped content was refused.</returns>
	public async Task<Result> Handle(SeedCatalogCommand request, CancellationToken cancellationToken)
	{
		var sample = source.Read();
		var stored = await ingredients.ListAllAsync(cancellationToken).ConfigureAwait(false);
		var byKey = StarterIdentifiers.Match(sample.Ingredients, stored);
		var added = AddIngredients(sample.Ingredients, byKey);
		if (added.IsSuccess)
		{
			added = AddRecipes(sample.Recipes, await recipes.ListSharedAsync(cancellationToken).ConfigureAwait(false), byKey);
		}

		if (added.IsSuccess)
		{
			added = AddFoods(sample.Foods, await foods.ListSharedAsync(cancellationToken).ConfigureAwait(false), byKey);
		}

		return added.IsSuccess ? await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false) : added;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Adds the missing ingredients and completes the map with them.
	/// </summary>
	/// <param name="shipped">The shipped ingredients.</param>
	/// <param name="byKey">The stored ingredients by key, which gains the added ones.</param>
	/// <returns>A success, or why an ingredient was refused.</returns>
	private Result AddIngredients(IReadOnlyList<SampleIngredient> shipped, Dictionary<string, Ingredient> byKey)
	{
		foreach (var item in shipped.Where(item => !byKey.ContainsKey(item.Key)))
		{
			var created = Ingredient.Create(item.Details, StarterIdentifiers.ForIngredient(item.Key));
			var published = created.IsSuccess ? created.Value.Publish() : created;
			if (published.IsFailure)
			{
				return published;
			}

			ingredients.Add(created.Value);
			byKey.Add(item.Key, created.Value);
		}

		return Result.Success();
	}

	/// <summary>
	/// Adds the missing recipes. A recipe that needs an ingredient staff withdrew is left out.
	/// </summary>
	/// <param name="shipped">The shipped recipes.</param>
	/// <param name="stored">The stored shared recipes.</param>
	/// <param name="byKey">The ingredients by key.</param>
	/// <returns>A success, or why a recipe was refused.</returns>
	private Result AddRecipes(IReadOnlyList<SampleRecipe> shipped, IReadOnlyList<Recipe> stored, Dictionary<string, Ingredient> byKey)
	{
		var ids = stored.Select(recipe => recipe.Id.Value).ToHashSet();
		var names = stored.Select(recipe => recipe.Latest.Content.Name.En).ToHashSet(StringComparer.OrdinalIgnoreCase);
		var statuses = byKey.Values.ToDictionary(item => item.Id.Value, item => item.Status);
		foreach (var item in shipped)
		{
			var id = StarterIdentifiers.For("recipe", item.Key);
			if (ids.Contains(id) || names.Contains(item.Content.Name.En) || !CanBeCooked(item, byKey))
			{
				continue;
			}

			var content = item.Content with { Lines = [.. item.Lines.Select(line => ToLine(line, byKey))] };
			var created = Recipe.Create(content, null, new RecipeId(id));
			var published = created.IsSuccess ? created.Value.Publish(statuses) : created;
			if (published.IsFailure)
			{
				return published;
			}

			recipes.Add(created.Value);
		}

		return Result.Success();
	}

	/// <summary>
	/// Adds the missing foods.
	/// </summary>
	/// <param name="shipped">The shipped foods.</param>
	/// <param name="stored">The stored shared foods.</param>
	/// <param name="byKey">The ingredients by key.</param>
	/// <returns>A success, or why a food was refused.</returns>
	private Result AddFoods(IReadOnlyList<SampleFood> shipped, IReadOnlyList<Food> stored, Dictionary<string, Ingredient> byKey)
	{
		var ids = stored.Select(food => food.Id.Value).ToHashSet();
		var names = stored.Where(food => food.Details.Brand is null).Select(food => food.Details.Name.En).ToHashSet(StringComparer.OrdinalIgnoreCase);
		foreach (var item in shipped)
		{
			var id = StarterIdentifiers.For("food", item.Key);
			if (ids.Contains(id) || names.Contains(item.Details.Name.En))
			{
				continue;
			}

			var details = item.Details with { IngredientId = item.Ingredient is { } key ? byKey[key].Id.Value : null };
			var created = Food.Create(details, null, new FoodId(id));
			var published = created.IsSuccess ? created.Value.Publish() : created;
			if (published.IsFailure)
			{
				return published;
			}

			foods.Add(created.Value);
		}

		return Result.Success();
	}

	/// <summary>
	/// Checks whether every ingredient of a recipe, substitutes included, is still offered.
	/// </summary>
	/// <param name="recipe">The shipped recipe.</param>
	/// <param name="byKey">The ingredients by key.</param>
	/// <returns><see langword="true"/> when the recipe can be published.</returns>
	private static bool CanBeCooked(SampleRecipe recipe, Dictionary<string, Ingredient> byKey) =>
		recipe.Lines.SelectMany(line => line.Substitutes.Prepend(line.Ingredient)).All(key => byKey[key].Status == CatalogStatus.Published);

	/// <summary>
	/// Turns a shipped line into a recipe line.
	/// </summary>
	/// <param name="line">The shipped line.</param>
	/// <param name="byKey">The ingredients by key.</param>
	/// <returns>The line.</returns>
	private static RecipeLine ToLine(SampleLine line, Dictionary<string, Ingredient> byKey) =>
		new(byKey[line.Ingredient].Id.Value, line.Quantity, line.Unit, line.IsOptional, [.. line.Substitutes.Select(key => byKey[key].Id.Value)]);
	#endregion
}
