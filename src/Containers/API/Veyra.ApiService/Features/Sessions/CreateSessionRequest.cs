namespace Veyra.ApiService.Features.Sessions;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a Google ID token for a sign-in.
/// </summary>
/// <param name="IdToken">The ID token that Google issued for the challenge.</param>
public sealed record CreateSessionRequest([Required, StringLength(CreateSessionRequest.MaximumTokenLength)] string IdToken)
{
	#region Constants
	/// <summary>
	/// The longest ID token the API reads; real ones have about 1,200 characters.
	/// </summary>
	public const int MaximumTokenLength = 8192;
	#endregion
}
