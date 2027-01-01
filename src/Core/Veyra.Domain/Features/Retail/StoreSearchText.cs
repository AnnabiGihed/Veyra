namespace Veyra.Domain.Features.Retail;

using System.Globalization;
using System.Text;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Reduces a text to lower case words without accents and punctuation, so that a store is found however its
///               name is typed: <c>liege</c> finds Liège and <c>sint gillis</c> finds Sint-Gillis. The migration that
///               added the stored text repeats this rule in SQL.
/// </summary>
public static class StoreSearchText
{
	#region Public Methods
	/// <summary>
	/// Reduces a text.
	/// </summary>
	/// <param name="text">The text as written or typed.</param>
	/// <returns>The words, separated by single spaces; empty when the text holds no letter or digit.</returns>
	public static string From(string text) => string.Join(' ', Words(text));

	/// <summary>
	/// Splits a text into reduced words.
	/// </summary>
	/// <param name="text">The text as written or typed.</param>
	/// <returns>The words, which hold letters and digits only.</returns>
	public static IReadOnlyList<string> Words(string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		var reduced = new StringBuilder(text.Length);
		foreach (var character in text.Normalize(NormalizationForm.FormD))
		{
			if (char.IsLetterOrDigit(character))
			{
				reduced.Append(char.ToLowerInvariant(character));
			}
			else if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
			{
				reduced.Append(' ');
			}
		}

		return reduced.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
	}
	#endregion
}
