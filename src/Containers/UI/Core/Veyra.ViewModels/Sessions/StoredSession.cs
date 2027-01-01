namespace Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is what the phone keeps about a session.
/// </summary>
/// <param name="AccountId">The signed-in account.</param>
/// <param name="AccessToken">The bearer token, empty once the server ended the session.</param>
/// <param name="AccessTokenExpiresAtUtc">When the bearer token stops working.</param>
/// <param name="RefreshToken">The single-use renewal token, empty once the server ended the session.</param>
public sealed record StoredSession(Guid AccountId, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken)
{
	#region Overrides
	/// <summary>
	/// Describes the value without any token, so that logs never carry one.
	/// </summary>
	/// <returns>The description.</returns>
	public override string ToString() => $"StoredSession {{ AccountId = {AccountId} }}";
	#endregion
}
