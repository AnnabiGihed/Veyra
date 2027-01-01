namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the reading of one shared recipe.
/// </summary>
/// <param name="recipes">The recipes.</param>
public sealed class GetRecipeRecordQueryHandler(IRecipeRepository recipes) : IQueryHandler<GetRecipeRecordQuery, RecipeRecordView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<RecipeRecordView>> Handle(GetRecipeRecordQuery request, CancellationToken cancellationToken)
	{
		var recipe = await recipes.FindAsync(new RecipeId(request.Id), cancellationToken).ConfigureAwait(false);
		return recipe is null || recipe.OwnerAccountId is not null
			? Result.Failure<RecipeRecordView>(CatalogErrors.RecipeNotFound, ResultExceptionType.NotFound)
			: RecipeRecordView.From(recipe);
	}
	#endregion
}
