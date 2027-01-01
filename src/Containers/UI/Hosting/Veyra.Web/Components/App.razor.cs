namespace Veyra.Web.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Renders the document. Pages of staff run interactively; public pages are plain documents without a
///               connection to the server, so nobody opens one without signing in.
/// </summary>
public partial class App
{
	#region Properties
	/// <summary>
	/// Gets or sets the request of the document.
	/// </summary>
	[CascadingParameter]
	private HttpContext? Context { get; set; }

	/// <summary>
	/// Gets the render mode of the requested page.
	/// </summary>
	private IComponentRenderMode? PageMode => Context is null || Context.AcceptsInteractiveRouting() ? RenderMode.InteractiveServer : null;

	/// <summary>
	/// Gets the language of the document: the one chosen for this request, otherwise English.
	/// </summary>
	private string Language => Context?.Features.Get<IRequestCultureFeature>()?.RequestCulture.UICulture.TwoLetterISOLanguageName ?? "en";
	#endregion
}
