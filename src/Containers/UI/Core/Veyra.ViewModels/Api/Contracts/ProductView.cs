namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a product.
/// </summary>
/// <param name="Id">The product.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Details">The description.</param>
public sealed record ProductView(
	Guid Id,
	int Version,
	ProductDetails Details);
