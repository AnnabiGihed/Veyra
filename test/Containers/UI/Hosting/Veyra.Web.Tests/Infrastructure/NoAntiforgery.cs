namespace Veyra.Web.Tests.Infrastructure;

using Microsoft.AspNetCore.Components.Forms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the layout no antiforgery token, which a component test has no request for.
/// </summary>
internal sealed class NoAntiforgery : AntiforgeryStateProvider
{
	#region Public Methods
	/// <inheritdoc />
	public override AntiforgeryRequestToken? GetAntiforgeryToken() => null;
	#endregion
}
