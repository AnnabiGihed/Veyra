namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a food as staff see it.
/// </summary>
/// <param name="Id">The identifier of the food.</param>
/// <param name="Status">The state.</param>
/// <param name="Version">The version that a change must name.</param>
/// <param name="Details">The content.</param>
public sealed record FoodRecordView(
	Guid Id,
	CatalogStatus Status,
	int Version,
	FoodDetails Details);
