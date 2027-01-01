namespace Veyra.Application.Features.Retail.Imports;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the lookups a running import needs.
/// </summary>
/// <param name="Chains">The chains.</param>
/// <param name="Products">The product of each barcode.</param>
/// <param name="Stores">The store of each external key; new stores are added to it.</param>
public sealed record ImportContext(
	IReadOnlyList<Chain> Chains,
	IReadOnlyDictionary<string, ProductId> Products,
	IDictionary<string, StoreId> Stores);
