namespace Veyra.ApiService.Features.Sessions;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the refresh token of a device.
/// </summary>
/// <param name="RefreshToken">The token from the last sign-in or refresh.</param>
public sealed record RefreshSessionRequest([Required, StringLength(RefreshSessionRequest.MaximumTokenLength)] string RefreshToken)
{
	#region Constants
	/// <summary>
	/// The longest refresh token the API reads; its own have 43 characters.
	/// </summary>
	public const int MaximumTokenLength = 128;
	#endregion
}
