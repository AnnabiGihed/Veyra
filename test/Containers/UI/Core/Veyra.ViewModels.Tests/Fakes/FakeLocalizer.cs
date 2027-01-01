namespace Veyra.ViewModels.Tests.Fakes;

using System.Globalization;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A localizer that returns the keys.
/// </summary>
public sealed class FakeLocalizer : ILocalizer
{
	#region Events
	/// <inheritdoc />
	public event EventHandler? Changed;
	#endregion

	#region Properties
	/// <inheritdoc />
	public AppLanguage Language { get; private set; } = AppLanguage.English;

	/// <inheritdoc />
	public CultureInfo Culture => CultureInfo.InvariantCulture;

	/// <inheritdoc />
	public string this[string key] => key;
	#endregion

	#region ILocalizer Implementation
	/// <inheritdoc />
	public string Format(string key, params object?[] values) => key;

	/// <inheritdoc />
	public string Name<T>(T value)
		where T : struct, Enum => value.ToString();

	/// <inheritdoc />
	public void Use(AppLanguage language)
	{
		Language = language;
		Changed?.Invoke(this, EventArgs.Empty);
	}
	#endregion
}
