namespace Veyra.ApiService.Features.Authentication;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Signs access tokens that name the account and the device session (ADR-0016). They carry no personal data.
/// </summary>
/// <param name="keys">The signing keys.</param>
/// <param name="options">The token settings.</param>
public sealed class AccessTokenIssuer(SigningKeyRing keys, IOptions<TokenOptions> options) : IAccessTokenIssuer
{
	#region Constants
	/// <summary>
	/// The claim with the family of the device session.
	/// </summary>
	public const string SessionClaim = "sid";

	/// <summary>
	/// The claim with the role.
	/// </summary>
	public const string RoleClaim = "role";

	/// <summary>
	/// The role of a staff session.
	/// </summary>
	public const string StaffRole = "staff";
	#endregion

	#region Static Instances
	/// <summary>
	/// The time a token is accepted.
	/// </summary>
	public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);
	#endregion

	#region IAccessTokenIssuer Implementation
	/// <inheritdoc />
	public AccessToken Issue(AccountId accountId, DeviceSession session, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(accountId);
		ArgumentNullException.ThrowIfNull(session);
		var claims = new Dictionary<string, object>(StringComparer.Ordinal)
		{
			[JwtRegisteredClaimNames.Sub] = accountId.Value.ToString(),
			[SessionClaim] = session.FamilyId.ToString(),
		};
		if (session.Kind == SessionKind.Staff)
		{
			claims[RoleClaim] = StaffRole;
		}

		// Token times have whole seconds; the returned expiry must match the one in the token.
		var issuedAt = DateTimeOffset.FromUnixTimeSeconds(now.ToUnixTimeSeconds());
		var expiresAt = issuedAt + Lifetime;
		var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
		{
			Issuer = options.Value.Issuer,
			Audience = TokenOptions.Audience,
			IssuedAt = issuedAt.UtcDateTime,
			NotBefore = issuedAt.UtcDateTime,
			Expires = expiresAt.UtcDateTime,
			Claims = claims,
			SigningCredentials = new SigningCredentials(keys.Current, SecurityAlgorithms.EcdsaSha256),
		});
		return new AccessToken(token, expiresAt);
	}
	#endregion
}
