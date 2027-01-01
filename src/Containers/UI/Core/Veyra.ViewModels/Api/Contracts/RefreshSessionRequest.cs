namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the refresh token of a device.
/// </summary>
/// <param name="RefreshToken">The token from the last sign-in or refresh.</param>
public sealed record RefreshSessionRequest(
	string RefreshToken)
{
	#region Overrides
	/// <summary>
	/// Describes the value without any token, so that logs never carry one.
	/// </summary>
	/// <returns>The type name only.</returns>
	public override string ToString() => nameof(RefreshSessionRequest);
	#endregion
}
