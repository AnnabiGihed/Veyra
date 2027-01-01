namespace Veyra.Web.Features.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the failure of a call inside the page, where a screen reader announces it.
/// </summary>
public partial class ErrorAlert
{
	#region Parameters
	/// <summary>
	/// Gets or sets the failure to show, or nothing.
	/// </summary>
	[Parameter]
	public ApiError? Error { get; set; }
	#endregion
}
