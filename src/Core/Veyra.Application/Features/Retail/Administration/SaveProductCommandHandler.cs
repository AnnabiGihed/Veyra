namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveProductCommand"/>.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="catalog">The catalogue.</param>
/// <param name="audit">The record of staff changes.</param>
/// <param name="review">Judges the prices that waited for this barcode.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveProductCommandHandler(IProductRepository products, CatalogReader catalog, IAuditTrail audit, UnknownBarcodeReview review, IUnitOfWork unitOfWork)
	: ICommandHandler<SaveProductCommand, ProductView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ProductView>> Handle(SaveProductCommand request, CancellationToken cancellationToken)
	{
		var refused = await CheckAsync(request, cancellationToken).ConfigureAwait(false);
		if (refused.IsFailure)
		{
			return refused.ForwardFailure<ProductView>();
		}

		var saved = request.Id is { } id
			? await ChangeAsync(new ProductId(id), request, cancellationToken).ConfigureAwait(false)
			: Add(request.Details);
		if (saved.IsFailure)
		{
			return saved.ForwardFailure<ProductView>();
		}

		audit.Record(request.Id is null ? "retail.product.create" : "retail.product.update", nameof(Product), saved.Value.Id.Value);
		await review.ApplyAsync(saved.Value.Id, request.Details.Barcode, cancellationToken).ConfigureAwait(false);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? ProductView.From(saved.Value) : stored.ForwardFailure<ProductView>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the references of a product.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, or the reason.</returns>
	private async Task<Result> CheckAsync(SaveProductCommand request, CancellationToken cancellationToken)
	{
		if (request.Details.IngredientId is { } ingredientId
			&& !(await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false)).ContainsKey(ingredientId))
		{
			return Result.Failure(RetailErrors.ProductInvalid);
		}

		if (request.Details.Barcode is { } barcode
			&& await products.FindByBarcodeAsync(barcode, cancellationToken).ConfigureAwait(false) is { } other
			&& other.Id.Value != request.Id)
		{
			return Result.Failure(RetailErrors.BarcodeTaken, ResultExceptionType.Conflict);
		}

		return Result.Success();
	}

	/// <summary>
	/// Stages a new product.
	/// </summary>
	/// <param name="details">The product.</param>
	/// <returns>The product, or the reason it was refused.</returns>
	private Result<Product> Add(ProductDetails details)
	{
		var created = Product.Create(details);
		if (created.IsSuccess)
		{
			products.Add(created.Value);
		}

		return created;
	}

	/// <summary>
	/// Changes a product.
	/// </summary>
	/// <param name="id">The product.</param>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The product, or the reason it was refused.</returns>
	private async Task<Result<Product>> ChangeAsync(ProductId id, SaveProductCommand request, CancellationToken cancellationToken)
	{
		var product = await products.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (product is null)
		{
			return Result.Failure<Product>(RetailErrors.ProductNotFound, ResultExceptionType.NotFound);
		}

		if (request.ExpectedVersion != product.Version)
		{
			return Result.Failure<Product>(RetailErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var updated = product.Update(request.Details);
		return updated.IsSuccess ? product : updated.ForwardFailure<Product>();
	}
	#endregion
}
