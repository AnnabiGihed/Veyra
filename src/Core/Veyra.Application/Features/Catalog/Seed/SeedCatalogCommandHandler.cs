namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles seeding; it does nothing when any ingredient exists.
/// </summary>
/// <param name="source">The sample content.</param>
/// <param name="ingredients">The ingredients.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="unitOfWork">Saves everything at once.</param>
public sealed class SeedCatalogCommandHandler(
	ICatalogSampleSource source,
	IIngredientRepository ingredients,
	IRecipeRepository recipes,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SeedCatalogCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(SeedCatalogCommand request, CancellationToken cancellationToken)
	{
		var existing = await ingredients.ListAllAsync(cancellationToken).ConfigureAwait(false);
		if (existing.Count > 0)
		{
			return Result.Success();
		}

		var sample = source.Read();
		var ids = AddIngredients(sample);
		if (ids.IsFailure)
		{
			return ids.ForwardFailure();
		}

		var added = AddRecipes(sample, ids.Value);
		return added.IsSuccess ? await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false) : added;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages every sample ingredient as published.
	/// </summary>
	/// <param name="sample">The sample content.</param>
	/// <returns>The identifiers by key, or the first failure.</returns>
	private Result<Dictionary<string, Guid>> AddIngredients(SampleCatalog sample)
	{
		Dictionary<string, Guid> ids = new(StringComparer.Ordinal);
		foreach (var item in sample.Ingredients)
		{
			var created = Ingredient.Create(item.Details);
			var published = created.IsSuccess ? created.Value.Publish() : created;
			if (published.IsFailure)
			{
				return published.ForwardFailure<Dictionary<string, Guid>>();
			}

			ingredients.Add(created.Value);
			ids.Add(item.Key, created.Value.Id.Value);
		}

		return ids;
	}

	/// <summary>
	/// Stages every sample recipe as published.
	/// </summary>
	/// <param name="sample">The sample content.</param>
	/// <param name="ids">The ingredient identifiers by key.</param>
	/// <returns>The outcome.</returns>
	private Result AddRecipes(SampleCatalog sample, IReadOnlyDictionary<string, Guid> ids)
	{
		var statuses = ids.Values.ToDictionary(id => id, _ => CatalogStatus.Published);
		foreach (var item in sample.Recipes)
		{
			List<RecipeLine> lines = [.. item.Lines.Select(line => ToLine(line, ids))];
			var content = item.Content with { Lines = lines };
			var created = Recipe.Create(content, null);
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
	/// Replaces the keys of a sample line by identifiers.
	/// </summary>
	/// <param name="line">The sample line.</param>
	/// <param name="ids">The ingredient identifiers by key.</param>
	/// <returns>The recipe line.</returns>
	private static RecipeLine ToLine(SampleLine line, IReadOnlyDictionary<string, Guid> ids) =>
		new(ids[line.Ingredient], line.Quantity, line.Unit, line.IsOptional, [.. line.Substitutes.Select(key => ids[key])]);
	#endregion
}
