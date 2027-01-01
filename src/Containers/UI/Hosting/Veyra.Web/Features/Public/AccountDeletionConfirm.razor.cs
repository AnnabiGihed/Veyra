namespace Veyra.Web.Features.Public;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Veyra.Web.Features.AccountDeletion;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows whose account is about to be deleted and asks for the confirmation. It never shows the ID token, and
///               showing it deletes nothing.
/// </summary>
public partial class AccountDeletionConfirm
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the texts in the language of the request.
	/// </summary>
	[Inject]
	private IStringLocalizer<AccountDeletion> Text { get; set; } = default!; // Set by the framework before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the request of the document; this page is never interactive, so it is always there.
	/// </summary>
	[CascadingParameter]
	public HttpContext Context { get; set; } = default!; // Set by the framework before use.
	#endregion

	#region Fields
	/// <summary>
	/// The e-mail address of the Google account, or nothing without a valid attempt.
	/// </summary>
	private string? email;

	/// <summary>
	/// The identifier of the attempt that the form sends back.
	/// </summary>
	private string? attempt;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnInitializedAsync()
	{
		Context.Response.Headers.CacheControl = "no-store";
		var held = (await Context.AuthenticateAsync(DeletionAttempt.Scheme)).Principal;
		email = held?.FindFirst(DeletionAttempt.EmailClaim)?.Value;
		attempt = held?.FindFirst(DeletionAttempt.AttemptClaim)?.Value;
	}
	#endregion
}
