namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a text of the catalogue in the app languages; English is required and stands in for a missing
///               translation.
/// </summary>
/// <param name="En">The English text.</param>
/// <param name="Fr">The French text.</param>
/// <param name="Nl">The Dutch text.</param>
public sealed record LocalizedText(
	string En,
	string? Fr,
	string? Nl);
