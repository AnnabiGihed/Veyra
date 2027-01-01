namespace Veyra.Web.Features.Catalog;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Edits the origin and rights of catalog content.
/// </summary>
public partial class ContentSourceFields
{
	#region Parameters
	/// <summary>
	/// Gets or sets the edited source.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ContentSourceForm Value { get; set; } = new();
	#endregion
}
