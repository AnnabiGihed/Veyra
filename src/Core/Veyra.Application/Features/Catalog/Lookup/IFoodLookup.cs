namespace Veyra.Application.Features.Catalog.Lookup;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Looks a barcode up in an outside food database.
/// </summary>
public interface IFoodLookup
{
	#region Methods
	/// <summary>
	/// Finds a food with complete nutrients.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The prefilled food; a not found failure when unknown, partial or switched off; a conflict when the database cannot be reached.</returns>
	Task<Result<FoodDetails>> FindAsync(string barcode, CancellationToken cancellationToken);
	#endregion
}
