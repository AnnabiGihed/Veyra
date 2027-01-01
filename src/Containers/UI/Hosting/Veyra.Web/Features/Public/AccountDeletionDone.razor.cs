namespace Veyra.Web.Features.Public;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says what happened after a confirmed deletion, without telling whether an account existed.
/// </summary>
public partial class AccountDeletionDone
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the texts in the language of the request.
	/// </summary>
	[Inject]
	private IStringLocalizer<AccountDeletion> Text { get; set; } = default!; // Set by the framework before use.
	#endregion
}
