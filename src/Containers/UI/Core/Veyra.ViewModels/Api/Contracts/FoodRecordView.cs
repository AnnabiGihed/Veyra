namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a food with every language, for those who may change it.
/// </summary>
/// <param name="Id">The food.</param>
/// <param name="Status">Whether it is a draft, published or withdrawn.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Details">What is recorded.</param>
public sealed record FoodRecordView(
	Guid Id,
	CatalogStatus Status,
	int Version,
	FoodDetails Details);
