namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the reading of one ingredient.
/// </summary>
/// <param name="ingredients">The ingredients.</param>
public sealed class GetIngredientRecordQueryHandler(IIngredientRepository ingredients) : IQueryHandler<GetIngredientRecordQuery, IngredientRecordView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IngredientRecordView>> Handle(GetIngredientRecordQuery request, CancellationToken cancellationToken)
	{
		var ingredient = await ingredients.FindAsync(new IngredientId(request.Id), cancellationToken).ConfigureAwait(false);
		return ingredient is null
			? Result.Failure<IngredientRecordView>(CatalogErrors.IngredientNotFound, ResultExceptionType.NotFound)
			: IngredientRecordView.From(ingredient);
	}
	#endregion
}
