namespace Veyra.Application.Features.Catalog.DeleteCustom;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the deletion of a custom entry.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="foods">The foods.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteCustomEntryCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IFoodRepository foods,
	IRecipeRepository recipes,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteCustomEntryCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteCustomEntryCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var removed = request.Kind == CatalogKind.Food
			? await RemoveFoodAsync(new FoodId(request.Id), cancellationToken).ConfigureAwait(false)
			: await RemoveRecipeAsync(new RecipeId(request.Id), cancellationToken).ConfigureAwait(false);
		return removed.IsSuccess ? await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false) : removed;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages the removal of an own food.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The outcome.</returns>
	private async Task<Result> RemoveFoodAsync(FoodId id, CancellationToken cancellationToken)
	{
		var food = await foods.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (food is null || food.OwnerAccountId != context.AccountId)
		{
			return Result.Failure(CatalogErrors.FoodNotFound, ResultExceptionType.NotFound);
		}

		foods.Remove(food);
		return Result.Success();
	}

	/// <summary>
	/// Stages the removal of an own recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The outcome.</returns>
	private async Task<Result> RemoveRecipeAsync(RecipeId id, CancellationToken cancellationToken)
	{
		var recipe = await recipes.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (recipe is null || recipe.OwnerAccountId != context.AccountId)
		{
			return Result.Failure(CatalogErrors.RecipeNotFound, ResultExceptionType.NotFound);
		}

		recipes.Remove(recipe);
		return Result.Success();
	}
	#endregion
}
