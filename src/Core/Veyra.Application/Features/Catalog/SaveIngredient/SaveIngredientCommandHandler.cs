namespace Veyra.Application.Features.Catalog.SaveIngredient;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the saving of an ingredient.
/// </summary>
/// <param name="ingredients">The ingredients.</param>
/// <param name="recipes">Tells whether recipes depend on how an ingredient is measured.</param>
/// <param name="audit">The audit log.</param>
/// <param name="unitOfWork">Saves both.</param>
public sealed class SaveIngredientCommandHandler(IIngredientRepository ingredients, IRecipeRepository recipes, IAuditTrail audit, IUnitOfWork unitOfWork)
	: ICommandHandler<SaveIngredientCommand, IngredientRecordView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IngredientRecordView>> Handle(SaveIngredientCommand request, CancellationToken cancellationToken)
	{
		var saved = request.Id is { } id
			? await ChangeAsync(new IngredientId(id), request, cancellationToken).ConfigureAwait(false)
			: Add(request.Details);
		if (saved.IsFailure)
		{
			return saved.ForwardFailure<IngredientRecordView>();
		}

		audit.Record(request.Id is null ? "catalog.ingredient.create" : "catalog.ingredient.update", nameof(Ingredient), saved.Value.Id.Value);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? IngredientRecordView.From(saved.Value) : stored.ForwardFailure<IngredientRecordView>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a change would leave recipe amounts meaning something else, or nothing.
	/// </summary>
	/// <param name="current">The stored details.</param>
	/// <param name="changed">The new ones.</param>
	/// <returns>Whether recipes would break.</returns>
	private static bool BreaksAmounts(IngredientDetails current, IngredientDetails? changed) =>
		changed is not null && (changed.Unit != current.Unit || (current.GramsPerPiece is not null && changed.GramsPerPiece is null));

	/// <summary>
	/// Stages a new draft.
	/// </summary>
	/// <param name="details">The details.</param>
	/// <returns>The ingredient, or the validation failure.</returns>
	private Result<Ingredient> Add(IngredientDetails details)
	{
		var created = Ingredient.Create(details);
		if (created.IsSuccess)
		{
			ingredients.Add(created.Value);
		}

		return created;
	}

	/// <summary>
	/// Changes a stored ingredient.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The ingredient, or the failure.</returns>
	private async Task<Result<Ingredient>> ChangeAsync(IngredientId id, SaveIngredientCommand request, CancellationToken cancellationToken)
	{
		var ingredient = await ingredients.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (ingredient is null)
		{
			return Result.Failure<Ingredient>(CatalogErrors.IngredientNotFound, ResultExceptionType.NotFound);
		}

		if (request.ExpectedVersion != ingredient.Version)
		{
			return Result.Failure<Ingredient>(CatalogErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		if (BreaksAmounts(ingredient.Details, request.Details)
			&& await recipes.IsIngredientUsedAsync(id.Value, cancellationToken).ConfigureAwait(false))
		{
			return Result.Failure<Ingredient>(CatalogErrors.IngredientInUse, ResultExceptionType.Conflict);
		}

		var updated = ingredient.Update(request.Details);
		return updated.IsSuccess ? ingredient : updated.ForwardFailure<Ingredient>();
	}
	#endregion
}
