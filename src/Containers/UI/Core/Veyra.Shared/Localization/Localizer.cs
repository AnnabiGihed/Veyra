namespace Veyra.Shared.Localization;

using System.Globalization;
using System.Resources;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Words the app from the resource files, starting in the phone's language when it is one of the three.
/// </summary>
public sealed class Localizer : ILocalizer
{
	#region Static Instances
	/// <summary>
	/// The texts, with English as the neutral language.
	/// </summary>
	private static readonly ResourceManager Resources = new("Veyra.Shared.Resources.Strings", typeof(Localizer).Assembly);
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Localizer"/> class in the phone's language..
	/// </summary>
	public Localizer()
	{
		var phone = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
		Language = phone switch
		{
			"fr" => AppLanguage.French,
			"nl" => AppLanguage.Dutch,
			_ => AppLanguage.English,
		};
		Culture = CultureFor(Language);
	}
	#endregion

	#region ILocalizer Implementation
	/// <inheritdoc />
	public event EventHandler? Changed;

	/// <inheritdoc />
	public AppLanguage Language { get; private set; }

	/// <inheritdoc />
	public CultureInfo Culture { get; private set; }

	/// <inheritdoc />
	public string this[string key] => Resources.GetString(key, Culture) ?? key;

	/// <inheritdoc />
	public string Format(string key, params object?[] values) => string.Format(Culture, this[key], values);

	/// <inheritdoc />
	public string Name<T>(T value)
		where T : struct, Enum =>

		// A value this version does not know was added by a newer server.
		this[Enum.IsDefined(value) ? $"Enum.{typeof(T).Name}.{value}" : "Common.Unknown"];

	/// <inheritdoc />
	public void Use(AppLanguage language)
	{
		if (language == Language)
		{
			return;
		}

		Language = language;
		Culture = CultureFor(language);
		Changed?.Invoke(this, EventArgs.Empty);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Dates, numbers and money follow Belgian conventions in every language.
	/// </summary>
	/// <param name="language">The language the person chose.</param>
	/// <returns>The Belgian culture of the language, so that dates and numbers follow Belgian use.</returns>
	private static CultureInfo CultureFor(AppLanguage language) => CultureInfo.GetCultureInfo(language switch
	{
		AppLanguage.French => "fr-BE",
		AppLanguage.Dutch => "nl-BE",
		_ => "en-BE",
	});
	#endregion
}
