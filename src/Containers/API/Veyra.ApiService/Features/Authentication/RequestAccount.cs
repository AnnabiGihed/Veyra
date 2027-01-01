namespace Veyra.ApiService.Features.Authentication;

using Microsoft.IdentityModel.JsonWebTokens;
using Pivot.Framework.Application.Abstractions;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the signed-in account and device from the validated access token of the request.
/// </summary>
/// <param name="accessor">Gives the current request.</param>
public sealed class RequestAccount(IHttpContextAccessor accessor) : IAccountContext, ICurrentUserProvider
{
	#region Constants
	/// <summary>
	/// The actor in audit columns when nobody is signed in.
	/// </summary>
	private const string SystemActor = "System";
	#endregion

	#region Properties
	/// <inheritdoc />
	public AccountId AccountId => new(ReadIdentifier(JwtRegisteredClaimNames.Sub));

	/// <inheritdoc />
	public Guid SessionFamilyId => ReadIdentifier(AccessTokenIssuer.SessionClaim);
	#endregion

	#region ICurrentUserProvider Implementation
	/// <inheritdoc />
	public string GetCurrentUser() => ReadClaim(JwtRegisteredClaimNames.Sub) ?? SystemActor;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a claim of the signed-in user.
	/// </summary>
	/// <param name="type">The claim type.</param>
	/// <returns>The value, or <see langword="null"/> when nobody is signed in.</returns>
	private string? ReadClaim(string type) =>
		accessor.HttpContext?.User is { Identity.IsAuthenticated: true } user ? user.FindFirst(type)?.Value : null;

	/// <summary>
	/// Reads a claim that holds an identifier.
	/// </summary>
	/// <param name="type">The claim type.</param>
	/// <returns>The identifier the claim carries.</returns>
	/// <exception cref="InvalidOperationException">Nobody is signed in.</exception>
	private Guid ReadIdentifier(string type) =>
		Guid.TryParse(ReadClaim(type), out var value)
			? value
			: throw new InvalidOperationException($"The request has no signed-in account with the claim {type}.");
	#endregion
}
