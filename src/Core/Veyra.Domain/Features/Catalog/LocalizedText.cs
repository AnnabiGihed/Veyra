namespace Veyra.Domain.Features.Catalog;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a text of the catalogue in the app languages; English is required and stands in for a missing
///               translation.
/// </summary>
/// <param name="En">The English text.</param>
/// <param name="Fr">The French text.</param>
/// <param name="Nl">The Dutch text.</param>
public sealed record LocalizedText(string En, string? Fr = null, string? Nl = null)
{
	#region Constants
	/// <summary>
	/// The longest text in any language.
	/// </summary>
	public const int MaximumLength = 400;
	#endregion

	#region Public Methods
	/// <summary>
	/// Chooses the text of a language.
	/// </summary>
	/// <param name="language">The account language.</param>
	/// <returns>The translation, or the English text when there is none.</returns>
	public string For(AppLanguage language)
	{
		var translated = language switch
		{
			AppLanguage.French => Fr,
			AppLanguage.Dutch => Nl,
			_ => En,
		};
		return string.IsNullOrWhiteSpace(translated) ? En : translated;
	}

	/// <summary>
	/// Joins every language into one lower case text to search in.
	/// </summary>
	/// <param name="extra">A further word, such as a brand.</param>
	/// <returns>The text.</returns>
	public string ToSearchText(string? extra = null) =>
		string.Join(' ', new[] { En, Fr, Nl, extra }.Where(text => !string.IsNullOrWhiteSpace(text))).ToUpperInvariant();

	/// <summary>
	/// Checks whether any language contains a term, ignoring case.
	/// </summary>
	/// <param name="term">The term.</param>
	/// <returns><see langword="true"/> when a text contains the term.</returns>
	public bool Contains(string term) =>
		new[] { En, Fr, Nl }.Any(text => text?.Contains(term, StringComparison.OrdinalIgnoreCase) == true);

	/// <summary>
	/// Checks whether the English text is present and every text is short enough.
	/// </summary>
	/// <param name="maximumLength">The longest allowed text.</param>
	/// <returns><see langword="true"/> when the text can be stored.</returns>
	public bool IsValid(int maximumLength) =>
		!string.IsNullOrWhiteSpace(En) && new[] { En, Fr, Nl }.All(text => text is null || text.Length <= maximumLength);
	#endregion
}
