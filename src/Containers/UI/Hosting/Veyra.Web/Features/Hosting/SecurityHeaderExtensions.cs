namespace Veyra.Web.Features.Hosting;

using Pivot.Framework.Containers.API.Middleware;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the response headers that limit what a browser may do with a page of the back office.
/// </summary>
public static class SecurityHeaderExtensions
{
	#region Constants
	/// <summary>
	/// Only files of this site run: inline script blocks, inline event handlers and evaluated text are blocked. Styles may be
	/// inline, because Radzen writes style attributes and the reconnect box of Blazor adds a style element.
	/// </summary>
	public const string ContentSecurityPolicy =
		"default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; "
		+ "font-src 'self'; connect-src 'self'; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

	/// <summary>
	/// The browser features that no page of the back office uses.
	/// </summary>
	private const string PermissionsPolicy = "camera=(), microphone=(), geolocation=(), payment=()";
	#endregion

	#region Public Methods
	/// <summary>
	/// Adds Pivot's browser headers and the content security policy to every answer.
	/// </summary>
	/// <param name="app">The pipeline.</param>
	/// <returns>The same pipeline.</returns>
	public static IApplicationBuilder UseVeyraSecurityHeaders(this IApplicationBuilder app)
	{
		ArgumentNullException.ThrowIfNull(app);
		app.UsePivotBrowserSecurityHeaders(PermissionsPolicy);
		return app.Use((context, next) =>
		{
			context.Response.OnStarting(
				static state =>
				{
					// Radzen components set style attributes and the reconnect box of Blazor adds a style element; neither takes a nonce.
#pragma warning disable S7039 // S7039: inline styles only, scripts stay 'self'. Gihed Annabi, 2026-12-29.
					((HttpResponse)state).Headers.ContentSecurityPolicy = ContentSecurityPolicy;
#pragma warning restore S7039
					return Task.CompletedTask;
				},
				context.Response);
			return next(context);
		});
	}
	#endregion
}
