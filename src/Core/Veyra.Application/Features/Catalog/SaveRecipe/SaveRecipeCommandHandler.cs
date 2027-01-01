namespace Veyra.Application.Features.Catalog.SaveRecipe;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the saving of a recipe; a custom recipe is offered to its owner at once.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="catalog">The ingredients.</param>
/// <param name="audit">The audit log.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveRecipeCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IRecipeRepository recipes,
	CatalogReader catalog,
	IAuditTrail audit,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveRecipeCommand, RecipeRecordView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<RecipeRecordView>> Handle(SaveRecipeCommand request, CancellationToken cancellationToken)
	{
		var owner = request.IsCustom ? context.AccountId : null;
		if (owner is not null)
		{
			var gate = await featureGate.EnsureActiveAsync(owner, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
			if (gate.IsFailure)
			{
				return gate.ForwardFailure<RecipeRecordView>();
			}
		}

		// A person's own recipe takes offered ingredients only; the shared catalogue may also use unpublished ones.
		var ingredients = owner is null
			? await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false)
			: await catalog.PublishedIngredientsAsync(cancellationToken).ConfigureAwait(false);
		if (request.Content?.IsValid != true || !request.Content.CanBeMeasured(ingredients))
		{
			return Result.Failure<RecipeRecordView>(CatalogErrors.RecipeInvalid);
		}

		var saved = request.Id is { } id
			? await ChangeAsync(new RecipeId(id), owner, request, cancellationToken).ConfigureAwait(false)
			: Add(request.Content, owner);
		if (saved.IsFailure)
		{
			return saved.ForwardFailure<RecipeRecordView>();
		}

		return await StoreAsync(saved.Value, request.Id is null, ingredients, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Publishes a custom recipe or records a staff change, then saves.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <param name="isNew">Whether it was just created.</param>
	/// <param name="ingredients">The usable ingredients.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored recipe, or the failure.</returns>
	private async Task<Result<RecipeRecordView>> StoreAsync(
		Recipe recipe,
		bool isNew,
		IReadOnlyDictionary<Guid, IngredientDetails> ingredients,
		CancellationToken cancellationToken)
	{
		if (recipe.OwnerAccountId is null)
		{
			audit.Record(isNew ? "catalog.recipe.create" : "catalog.recipe.update", nameof(Recipe), recipe.Id.Value);
		}
		else
		{
			var published = recipe.Publish(ingredients.Keys.ToDictionary(id => id, _ => CatalogStatus.Published));
			if (published.IsFailure)
			{
				return published.ForwardFailure<RecipeRecordView>();
			}
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? RecipeRecordView.From(recipe) : stored.ForwardFailure<RecipeRecordView>();
	}

	/// <summary>
	/// Stages a new recipe.
	/// </summary>
	/// <param name="content">The content.</param>
	/// <param name="owner">The owner, or null.</param>
	/// <returns>The recipe, or the validation failure.</returns>
	private Result<Recipe> Add(RecipeContent content, AccountId? owner)
	{
		var created = Recipe.Create(content, owner);
		if (created.IsSuccess)
		{
			recipes.Add(created.Value);
		}

		return created;
	}

	/// <summary>
	/// Changes a stored recipe of the same owner.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="owner">The owner, or null for a shared recipe.</param>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The recipe, or the failure.</returns>
	private async Task<Result<Recipe>> ChangeAsync(RecipeId id, AccountId? owner, SaveRecipeCommand request, CancellationToken cancellationToken)
	{
		var recipe = await recipes.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (recipe is null || recipe.OwnerAccountId != owner)
		{
			return Result.Failure<Recipe>(CatalogErrors.RecipeNotFound, ResultExceptionType.NotFound);
		}

		if (request.ExpectedVersion != recipe.Version)
		{
			return Result.Failure<Recipe>(CatalogErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var edited = recipe.Edit(request.Content);
		return edited.IsSuccess ? recipe : edited.ForwardFailure<Recipe>();
	}
	#endregion
}
