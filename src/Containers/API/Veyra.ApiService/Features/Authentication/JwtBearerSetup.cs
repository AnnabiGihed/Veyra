namespace Veyra.ApiService.Features.Authentication;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Validates access tokens against the API's own keys and then checks that the device session still exists, so
///               that sign-out and deletion take effect at once (ADR-0016).
/// </summary>
/// <param name="keys">The signing keys.</param>
/// <param name="options">The token settings.</param>
public sealed class JwtBearerSetup(SigningKeyRing keys, IOptions<TokenOptions> options) : IConfigureNamedOptions<JwtBearerOptions>
{
	#region Constants
	/// <summary>
	/// The request item with the external subject of the account, which the staff policy compares with the allow list.
	/// </summary>
	public const string SubjectItem = "Veyra.Subject";
	#endregion

	#region Static Instances
	/// <summary>
	/// The clock difference between servers that is tolerated.
	/// </summary>
	private static readonly TimeSpan ClockSkew = TimeSpan.FromSeconds(30);
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public void Configure(string? name, JwtBearerOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);
		options.MapInboundClaims = false;
		options.SaveToken = false;
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidIssuer = TokenIssuer,
			ValidAudience = TokenOptions.Audience,
			IssuerSigningKeys = keys.ValidationKeys,
			ValidAlgorithms = [SecurityAlgorithms.EcdsaSha256],
			ClockSkew = ClockSkew,
			NameClaimType = JwtRegisteredClaimNames.Sub,
			RoleClaimType = AccessTokenIssuer.RoleClaim,
		};
		options.Events = new JwtBearerEvents { OnTokenValidated = CheckDeviceSessionAsync };
	}

	/// <inheritdoc />
	public void Configure(JwtBearerOptions options) => Configure(Options.DefaultName, options);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gets the issuer that tokens must carry.
	/// </summary>
	private string TokenIssuer => options.Value.Issuer;

	/// <summary>
	/// Refuses a valid token whose device was signed out or whose account was deleted.
	/// </summary>
	/// <param name="context">The validated token.</param>
	/// <returns>A task that completes when the session was checked.</returns>
	private static async Task CheckDeviceSessionAsync(TokenValidatedContext context)
	{
		var principal = context.Principal;
		if (!Guid.TryParse(principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var accountId)
			|| accountId == Guid.Empty
			|| !Guid.TryParse(principal?.FindFirst(AccessTokenIssuer.SessionClaim)?.Value, out var familyId))
		{
			context.Fail("The token names no device session.");
			return;
		}

		var sessions = context.HttpContext.RequestServices.GetRequiredService<IDeviceSessionReader>();
		var subject = await sessions.FindActiveSubjectAsync(new AccountId(accountId), familyId, context.HttpContext.RequestAborted).ConfigureAwait(false);
		if (subject is null)
		{
			context.Fail("The device session has ended.");
			return;
		}

		context.HttpContext.Items[SubjectItem] = subject;
	}
	#endregion
}
