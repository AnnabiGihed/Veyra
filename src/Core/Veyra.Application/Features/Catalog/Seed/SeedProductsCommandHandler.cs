namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Adds the shipped packs that are not stored yet, by their barcode or their own identifier.
/// </summary>
/// <param name="source">Reads the shipped content.</param>
/// <param name="ingredients">The ingredients.</param>
/// <param name="products">The packs.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SeedProductsCommandHandler(
	ICatalogSampleSource source,
	IIngredientRepository ingredients,
	IProductRepository products,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SeedProductsCommand>
{
	#region Public Methods
	/// <summary>
	/// Adds what is missing.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A success, also when nothing was missing, or why a pack was refused.</returns>
	public async Task<Result> Handle(SeedProductsCommand request, CancellationToken cancellationToken)
	{
		var sample = source.Read();
		var byKey = StarterIdentifiers.Match(sample.Ingredients, await ingredients.ListAllAsync(cancellationToken).ConfigureAwait(false));
		var known = await products.ListBarcodesAsync(cancellationToken).ConfigureAwait(false);
		var missing = sample.Products
			.Where(item => item.Details.Barcode is { } barcode && !known.ContainsKey(barcode) && byKey.ContainsKey(item.Ingredient))
			.Select(item => (Item: item, Id: StarterIdentifiers.For("product", item.Details.Barcode!))) // The filter keeps packs with a barcode.
			.ToList();

		// Staff may have corrected the barcode of a shipped pack; it keeps its identifier and is not added again.
		var stored = (await products.ListByIdsAsync([.. missing.Select(pack => pack.Id)], cancellationToken).ConfigureAwait(false))
			.Select(product => product.Id.Value)
			.ToHashSet();
		foreach (var (item, id) in missing.Where(pack => !stored.Contains(pack.Id)))
		{
			var details = item.Details with { IngredientId = byKey[item.Ingredient].Id.Value };
			var created = Product.Create(details, new ProductId(id));
			if (created.IsFailure)
			{
				return created.ForwardFailure();
			}

			products.Add(created.Value);
		}

		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
