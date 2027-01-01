namespace Veyra.ViewModels.Localization;

using System.Globalization;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Words the app in English, French or Dutch.
/// </summary>
public interface ILocalizer
{
	#region Properties
	/// <summary>
	/// Gets the language in use.
	/// </summary>
	AppLanguage Language { get; }

	/// <summary>
	/// Gets the culture that formats dates and numbers, with Belgian conventions.
	/// </summary>
	CultureInfo Culture { get; }

	/// <summary>
	/// Gets the text of a key, or the key itself when no text exists.
	/// </summary>
	/// <param name="key">The resource key.</param>
	string this[string key] { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Fills the placeholders of a text.
	/// </summary>
	/// <param name="key">The resource key.</param>
	/// <param name="values">What fills the numbered places of the text, in order.</param>
	/// <returns>The text.</returns>
	string Format(string key, params object?[] values);

	/// <summary>
	/// Words a value of an enumeration through the key made of its type and name.
	/// </summary>
	/// <typeparam name="T">The enumeration.</typeparam>
	/// <param name="value">The value.</param>
	/// <returns>The text.</returns>
	string Name<T>(T value)
		where T : struct, Enum;

	/// <summary>
	/// Changes the language.
	/// </summary>
	/// <param name="language">The language to show from now on.</param>
	void Use(AppLanguage language);
	#endregion

	#region Events
	/// <summary>
	/// Raised after the language changed.
	/// </summary>
	event EventHandler? Changed;
	#endregion
}
