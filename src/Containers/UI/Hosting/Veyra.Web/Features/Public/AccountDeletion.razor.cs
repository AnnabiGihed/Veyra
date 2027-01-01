namespace Veyra.Web.Features.Public;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Pivot.Framework.Authentication.Google.Browser;
using Veyra.Web.Features.AccountDeletion;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Explains the account deletion to anybody and starts it. It shows nothing about any account. The resource
///               files named after it hold the English, French and Dutch texts of the three deletion pages.
/// </summary>
public partial class AccountDeletion
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the texts in the language of the request.
	/// </summary>
	[Inject]
	private IStringLocalizer<AccountDeletion> Text { get; set; } = default!; // Set by the framework before use.

	/// <summary>
	/// Gets or sets the schemes, which tell whether Google sign-in is configured.
	/// </summary>
	[Inject]
	private IAuthenticationSchemeProvider Schemes { get; set; } = default!; // Set by the framework before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets why the last attempt stopped, as named in the address.
	/// </summary>
	[SupplyParameterFromQuery]
	public string? Problem { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// Whether the deletion can start on this page.
	/// </summary>
	private bool isAvailable;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the name of the text that explains the problem; only known reasons are shown.
	/// </summary>
	private string? ProblemKey =>
		Enum.TryParse<DeletionProblem>(Problem, out var problem) && Enum.IsDefined(problem) && problem != DeletionProblem.None
			? $"Problem{problem}"
			: null;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnInitializedAsync() =>
		isAvailable = await Schemes.GetSchemeAsync(GoogleBrowserAuthenticationDefaults.OidcScheme) is not null;
	#endregion
}
