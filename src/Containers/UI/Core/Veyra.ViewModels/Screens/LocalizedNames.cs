namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads and writes a text that the server keeps in three languages.
/// </summary>
public static class LocalizedNames
{
	#region Public Methods
	/// <summary>
	/// Gives the text in a language, or the English one when that language has none.
	/// </summary>
	/// <param name="text">The text in every language.</param>
	/// <param name="language">The language wanted.</param>
	/// <returns>The text.</returns>
	public static string Read(LocalizedText text, AppLanguage language)
	{
		ArgumentNullException.ThrowIfNull(text);
		var own = language switch
		{
			AppLanguage.French => text.Fr,
			AppLanguage.Dutch => text.Nl,
			_ => text.En,
		};
		return string.IsNullOrWhiteSpace(own) ? text.En : own;
	}

	/// <summary>
	/// Puts a text in one language and keeps the others.
	/// </summary>
	/// <param name="saved">The texts as they were, or null for a new one.</param>
	/// <param name="value">What the person wrote.</param>
	/// <param name="language">The language it was written in.</param>
	/// <returns>The texts; English, which the server requires, takes the value when it has none.</returns>
	public static LocalizedText Write(LocalizedText? saved, string value, AppLanguage language)
	{
		var text = saved ?? new LocalizedText(value, null, null);
		return language switch
		{
			AppLanguage.French => text with { Fr = value },
			AppLanguage.Dutch => text with { Nl = value },
			_ => text with { En = value },
		};
	}
	#endregion
}
