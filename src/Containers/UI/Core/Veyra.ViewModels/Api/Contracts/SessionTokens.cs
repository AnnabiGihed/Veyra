namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the tokens of a device session.
/// </summary>
/// <param name="AccessToken">The signed token for API requests.</param>
/// <param name="AccessTokenExpiresAtUtc">The instant the access token expires.</param>
/// <param name="RefreshToken">The single-use token that renews the session.</param>
public sealed record SessionTokens(
	string AccessToken,
	DateTimeOffset AccessTokenExpiresAtUtc,
	string RefreshToken)
{
	#region Overrides
	/// <summary>
	/// Describes the value without any token, so that logs never carry one.
	/// </summary>
	/// <returns>The type name only.</returns>
	public override string ToString() => nameof(SessionTokens);
	#endregion
}
