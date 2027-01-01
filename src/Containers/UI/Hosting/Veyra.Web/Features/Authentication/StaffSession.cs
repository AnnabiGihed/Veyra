namespace Veyra.Web.Features.Authentication;

using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the tokens of one signed-in staff member, encrypted while in memory, and the lock that makes their
///               renewal run once.
/// </summary>
public sealed class StaffSession : IDisposable
{
	#region Fields
	/// <summary>
	/// Encrypts the tokens.
	/// </summary>
	private readonly IDataProtector protector;

	/// <summary>
	/// The encrypted tokens.
	/// </summary>
	private volatile byte[] protectedTokens;

	/// <summary>
	/// The refresh token of the last attempt that got no new tokens. Read and written only under <see cref="RenewalLock"/>.
	/// </summary>
	private string? deferredToken;

	/// <summary>
	/// The instant until which that token is not sent again.
	/// </summary>
	private DateTimeOffset deferredUntilUtc;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether the owner asked to sign out.
	/// </summary>
	public bool IsSigningOut { get; private set; }

	/// <summary>
	/// Gets the lock that one renewal holds.
	/// </summary>
	public SemaphoreSlim RenewalLock { get; } = new(1, 1);

	/// <summary>
	/// Gets the instant after which the session is over, whatever the tokens say.
	/// </summary>
	public DateTimeOffset ExpiresAtUtc { get; }

	/// <summary>
	/// Gets the address that signed in, or nothing when it was not known.
	/// </summary>
	public IPAddress? ClientAddress { get; }

	/// <summary>
	/// Gets the current tokens.
	/// </summary>
	public SessionTokens Tokens => JsonSerializer.Deserialize<SessionTokens>(protector.Unprotect(protectedTokens))
		?? throw new InvalidOperationException("The stored session holds no tokens.");
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="StaffSession"/> class.
	/// </summary>
	/// <param name="protector">Encrypts the tokens.</param>
	/// <param name="tokens">The tokens of the sign-in.</param>
	/// <param name="clientAddress">The address that signed in, or nothing.</param>
	/// <param name="expiresAtUtc">The end of the session.</param>
	public StaffSession(IDataProtector protector, SessionTokens tokens, DateTimeOffset expiresAtUtc, IPAddress? clientAddress)
	{
		ArgumentNullException.ThrowIfNull(protector);
		this.protector = protector;
		ExpiresAtUtc = expiresAtUtc;
		ClientAddress = clientAddress;
		protectedTokens = Protect(tokens);
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Says that the owner is signing out, so that open pages do not start a new sign-in when the session goes.
	/// </summary>
	public void MarkSigningOut() => IsSigningOut = true;

	/// <summary>
	/// Replaces the tokens after a renewal.
	/// </summary>
	/// <param name="tokens">The new tokens.</param>
	public void Replace(SessionTokens tokens) => protectedTokens = Protect(tokens);

	/// <summary>
	/// Remembers that a refresh got no new tokens, for the calls that waited for it. Call under <see cref="RenewalLock"/>.
	/// </summary>
	/// <param name="refreshToken">The token that was sent.</param>
	/// <param name="untilUtc">Until when it is not sent again.</param>
	public void DeferRefresh(string refreshToken, DateTimeOffset untilUtc)
	{
		deferredToken = refreshToken;
		deferredUntilUtc = untilUtc;
	}

	/// <summary>
	/// Tells whether a token failed so recently that it is not sent again yet. Call under <see cref="RenewalLock"/>.
	/// </summary>
	/// <param name="refreshToken">The token to send.</param>
	/// <param name="nowUtc">The current instant.</param>
	/// <returns><see langword="true"/> while the failed attempt still answers for it.</returns>
	public bool IsRefreshDeferred(string refreshToken, DateTimeOffset nowUtc) =>
		nowUtc < deferredUntilUtc && string.Equals(deferredToken, refreshToken, StringComparison.Ordinal);
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => RenewalLock.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Encrypts tokens.
	/// </summary>
	/// <param name="tokens">The tokens.</param>
	/// <returns>The encrypted form.</returns>
	private byte[] Protect(SessionTokens tokens) => protector.Protect(JsonSerializer.SerializeToUtf8Bytes(tokens));
	#endregion
}
