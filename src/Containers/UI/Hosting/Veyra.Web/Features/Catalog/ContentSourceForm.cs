namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the origin and rights of catalog content while staff edit it.
/// </summary>
public sealed class ContentSourceForm
{
	#region Properties
	/// <summary>
	/// Gets or sets the source.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the address of the source.
	/// </summary>
	public string Url { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the license.
	/// </summary>
	public string License { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the day the content was taken.
	/// </summary>
	public DateOnly? RetrievedOn { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from a stored source.
	/// </summary>
	/// <param name="source">The stored source, or nothing.</param>
	/// <returns>The form.</returns>
	public static ContentSourceForm From(ContentSource? source) => source is null
		? new ContentSourceForm()
		: new ContentSourceForm { Name = source.Name, Url = source.Url?.ToString() ?? string.Empty, License = source.License, RetrievedOn = source.RetrievedOn };
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the source to send.
	/// </summary>
	/// <returns>The source, or nothing when no source was named.</returns>
	public ContentSource? ToSource() => string.IsNullOrWhiteSpace(Name) || RetrievedOn is not { } day
		? null
		: new ContentSource(Name.Trim(), FormText.Address(Url), License.Trim(), day);
	#endregion
}
