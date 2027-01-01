namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a product as staff see it.
/// </summary>
/// <param name="Id">The identifier of the retail product.</param>
/// <param name="Version">The version that a change must name.</param>
/// <param name="Details">The content.</param>
public sealed record ProductView(
	Guid Id,
	int Version,
	ProductDetails Details);
