namespace Veyra.Application.Features.Accounts.Abstractions;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Issues the short-lived access tokens of the API.
/// </summary>
public interface IAccessTokenIssuer
{
	#region Methods
	/// <summary>
	/// Issues an access token for a device session.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="session">The session the token belongs to.</param>
	/// <param name="now">The moment of issue.</param>
	/// <returns>The signed token with its expiry.</returns>
	AccessToken Issue(AccountId accountId, DeviceSession session, DateTimeOffset now);
	#endregion
}
