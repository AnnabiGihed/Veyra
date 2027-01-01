namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a text in three languages while staff edit it.
/// </summary>
public sealed class LocalizedTextForm
{
	#region Properties
	/// <summary>
	/// Gets or sets the English text.
	/// </summary>
	public string En { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the French text.
	/// </summary>
	public string Fr { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the Dutch text.
	/// </summary>
	public string Nl { get; set; } = string.Empty;
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from a stored text.
	/// </summary>
	/// <param name="text">The stored text.</param>
	/// <returns>The form.</returns>
	public static LocalizedTextForm From(LocalizedText text)
	{
		ArgumentNullException.ThrowIfNull(text);
		return new LocalizedTextForm { En = text.En, Fr = text.Fr ?? string.Empty, Nl = text.Nl ?? string.Empty };
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the text to send.
	/// </summary>
	/// <returns>The text, with empty translations left out.</returns>
	public LocalizedText ToText() => new(En.Trim(), FormText.Optional(Fr), FormText.Optional(Nl));
	#endregion
}
