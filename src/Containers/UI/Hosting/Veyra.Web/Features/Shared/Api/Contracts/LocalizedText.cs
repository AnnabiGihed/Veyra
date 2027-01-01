namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a text in the languages of the catalog.
/// </summary>
/// <param name="En">The English text.</param>
/// <param name="Fr">The French text.</param>
/// <param name="Nl">The Dutch text.</param>
public sealed record LocalizedText(
	string En,
	string? Fr,
	string? Nl);
