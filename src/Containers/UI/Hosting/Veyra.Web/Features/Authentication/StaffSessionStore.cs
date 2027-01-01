namespace Veyra.Web.Features.Authentication;

using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps staff sessions in the memory of this process, so that a restart signs everybody out and no token is
///               written to disk. One instance of the back office runs.
/// </summary>
/// <param name="protection">Encrypts the tokens.</param>
/// <param name="clock">The clock.</param>
public sealed class StaffSessionStore(IDataProtectionProvider protection, TimeProvider clock) : IStaffSessionStore
{
	#region Constants
	/// <summary>
	/// The bytes of randomness in a session key.
	/// </summary>
	private const int KeyBytes = 32;
	#endregion

	#region Static Instances
	/// <summary>
	/// The longest a sign-in lasts, the same as the cookie.
	/// </summary>
	public static readonly TimeSpan Lifetime = TimeSpan.FromHours(8);
	#endregion

	#region Fields
	/// <summary>
	/// The sessions by their key.
	/// </summary>
	private readonly ConcurrentDictionary<string, StaffSession> sessions = new(StringComparer.Ordinal);
	/// <summary>
	/// Encrypts the tokens of every session.
	/// </summary>
	private readonly IDataProtector protector = protection.CreateProtector("Veyra.Web.StaffSession");
	#endregion

	#region IStaffSessionStore Implementation
	/// <inheritdoc />
	public event EventHandler<SessionEndedEventArgs>? Ended;

	/// <inheritdoc />
	public string Add(SessionTokens tokens, IPAddress? clientAddress)
	{
		ArgumentNullException.ThrowIfNull(tokens);
		RemoveExpired();
		var key = Convert.ToHexString(RandomNumberGenerator.GetBytes(KeyBytes));
		sessions[key] = new StaffSession(protector, tokens, clock.GetUtcNow() + Lifetime, clientAddress);
		return key;
	}

	/// <inheritdoc />
	public StaffSession? Find(string key) =>
		sessions.TryGetValue(key, out var session) && session.ExpiresAtUtc > clock.GetUtcNow() ? session : null;

	/// <inheritdoc />
	public void Remove(string key)
	{
		if (sessions.TryRemove(key, out var session))
		{
			Ended?.Invoke(this, new SessionEndedEventArgs(key, session.IsSigningOut));
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Forgets the sessions that are over, so the memory does not grow. Their locks are left to the garbage collector,
	/// because a call may still be waiting on one.
	/// </summary>
	private void RemoveExpired()
	{
		var now = clock.GetUtcNow();
		foreach (var (key, session) in sessions)
		{
			if (session.ExpiresAtUtc <= now)
			{
				Remove(key);
			}
		}
	}
	#endregion
}
