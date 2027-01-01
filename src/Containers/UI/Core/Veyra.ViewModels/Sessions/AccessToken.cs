namespace Veyra.ViewModels.Sessions;

using Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a usable access token or the reason there is none.
/// </summary>
/// <param name="Value">The token, or null.</param>
/// <param name="Error">Why there is no token, or null.</param>
public sealed record AccessToken(string? Value, ApiError? Error)
{
	#region Overrides
	/// <summary>
	/// Describes the value without any token, so that logs never carry one.
	/// </summary>
	/// <returns>The description.</returns>
	public override string ToString() => $"AccessToken {{ Error = {Error} }}";
	#endregion
}
