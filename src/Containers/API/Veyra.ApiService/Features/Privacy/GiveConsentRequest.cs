namespace Veyra.ApiService.Features.Privacy;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the consent of a person.
/// </summary>
/// <param name="TextVersion">The version of the consent text the person read.</param>
public sealed record GiveConsentRequest([Required, StringLength(GiveConsentRequest.MaximumVersionLength)] string TextVersion)
{
	#region Constants
	/// <summary>
	/// The longest version label of a consent text.
	/// </summary>
	public const int MaximumVersionLength = 32;
	#endregion
}
