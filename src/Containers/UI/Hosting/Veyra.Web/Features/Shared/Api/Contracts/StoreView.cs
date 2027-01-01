namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a store as staff see it.
/// </summary>
/// <param name="Id">The identifier of the store.</param>
/// <param name="Version">The version that a change must name.</param>
/// <param name="Details">The content.</param>
public sealed record StoreView(
	Guid Id,
	int Version,
	StoreDetails Details);
