namespace Veyra.Application.Features.Catalog.ChangeStatus;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Operations;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles publishing and withdrawing.
/// </summary>
/// <param name="ingredients">The ingredients.</param>
/// <param name="foods">The foods.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="audit">The audit log.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class ChangeCatalogStatusCommandHandler(
	IIngredientRepository ingredients,
	IFoodRepository foods,
	IRecipeRepository recipes,
	IAuditTrail audit,
	IUnitOfWork unitOfWork)
	: ICommandHandler<ChangeCatalogStatusCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(ChangeCatalogStatusCommand request, CancellationToken cancellationToken)
	{
		var changed = request.Kind switch
		{
			CatalogKind.Ingredient => await ChangeIngredientAsync(request, cancellationToken).ConfigureAwait(false),
			CatalogKind.Food => await ChangeFoodAsync(request, cancellationToken).ConfigureAwait(false),
			_ => await ChangeRecipeAsync(request, cancellationToken).ConfigureAwait(false),
		};
		if (changed.IsFailure)
		{
			return changed;
		}

		var kind = request.Kind switch
		{
			CatalogKind.Ingredient => "ingredient",
			CatalogKind.Food => "food",
			_ => "recipe",
		};
		var action = request.IsPublication ? "publish" : "withdraw";
		audit.Record($"catalog.{kind}.{action}", request.Kind.ToString(), request.Id);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Changes an ingredient.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The outcome.</returns>
	private async Task<Result> ChangeIngredientAsync(ChangeCatalogStatusCommand request, CancellationToken cancellationToken)
	{
		var ingredient = await ingredients.FindAsync(new IngredientId(request.Id), cancellationToken).ConfigureAwait(false);
		if (ingredient is null)
		{
			return Result.Failure(CatalogErrors.IngredientNotFound, ResultExceptionType.NotFound);
		}

		return request.IsPublication ? ingredient.Publish() : ingredient.Withdraw();
	}

	/// <summary>
	/// Changes a shared food.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The outcome.</returns>
	private async Task<Result> ChangeFoodAsync(ChangeCatalogStatusCommand request, CancellationToken cancellationToken)
	{
		var food = await foods.FindAsync(new FoodId(request.Id), cancellationToken).ConfigureAwait(false);
		if (food is null || food.OwnerAccountId is not null)
		{
			return Result.Failure(CatalogErrors.FoodNotFound, ResultExceptionType.NotFound);
		}

		return request.IsPublication ? food.Publish() : food.Withdraw();
	}

	/// <summary>
	/// Changes a shared recipe.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The outcome.</returns>
	private async Task<Result> ChangeRecipeAsync(ChangeCatalogStatusCommand request, CancellationToken cancellationToken)
	{
		var recipe = await recipes.FindAsync(new RecipeId(request.Id), cancellationToken).ConfigureAwait(false);
		if (recipe is null || recipe.OwnerAccountId is not null)
		{
			return Result.Failure(CatalogErrors.RecipeNotFound, ResultExceptionType.NotFound);
		}

		if (!request.IsPublication)
		{
			return recipe.Withdraw();
		}

		var all = await ingredients.ListAllAsync(cancellationToken).ConfigureAwait(false);
		return recipe.Publish(all.ToDictionary(ingredient => ingredient.Id.Value, ingredient => ingredient.Status));
	}
	#endregion
}
