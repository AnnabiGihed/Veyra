namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the new amount or product of a line; at least one of both is needed.
/// </summary>
/// <param name="Quantity">The new amount to buy, in the unit of the line.</param>
/// <param name="ProductId">The product to buy.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record EditShoppingLineRequest(
	decimal? Quantity,
	Guid? ProductId,
	int ExpectedVersion);
