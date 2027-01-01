namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a recipe as staff see it.
/// </summary>
/// <param name="Id">The identifier of the recipe.</param>
/// <param name="Status">The state.</param>
/// <param name="Version">The version that a change must name.</param>
/// <param name="Number">The number of the latest content.</param>
/// <param name="PublishedNumber">The number of the published content, or 0.</param>
/// <param name="Content">The latest content.</param>
public sealed record RecipeRecordView(
	Guid Id,
	CatalogStatus Status,
	int Version,
	int Number,
	int PublishedNumber,
	RecipeContent Content);
