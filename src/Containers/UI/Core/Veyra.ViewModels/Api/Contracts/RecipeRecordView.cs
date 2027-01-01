namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the newest version of a recipe with every language, for those who may change it.
/// </summary>
/// <param name="Id">The recipe.</param>
/// <param name="Status">Whether it is a draft, published or withdrawn.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Number">The number of the newest version.</param>
/// <param name="PublishedNumber">The number on offer, zero before the first publication.</param>
/// <param name="Content">The newest content.</param>
public sealed record RecipeRecordView(
	Guid Id,
	CatalogStatus Status,
	int Version,
	int Number,
	int PublishedNumber,
	RecipeContent Content);
