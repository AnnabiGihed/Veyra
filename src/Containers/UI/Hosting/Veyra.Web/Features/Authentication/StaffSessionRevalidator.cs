namespace Veyra.Web.Features.Authentication;

using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the identity of an open circuit in step with its session: a removed session makes it anonymous at
///               once, and an expired one at the next check.
/// </summary>
public sealed class StaffSessionRevalidator : RevalidatingServerAuthenticationStateProvider
{
	#region Fields
	/// <summary>
	/// The sessions of the server.
	/// </summary>
	private readonly IStaffSessionStore sessions;

	/// <summary>
	/// The identity that the circuit has now, or nothing before it got one.
	/// </summary>
	private Task<AuthenticationState>? current;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="StaffSessionRevalidator"/> class.
	/// </summary>
	/// <param name="loggers">Writes the failures of the check.</param>
	/// <param name="sessions">The sessions of the server.</param>
	public StaffSessionRevalidator(ILoggerFactory loggers, IStaffSessionStore sessions)
		: base(loggers)
	{
		this.sessions = sessions;
		AuthenticationStateChanged += OnStateChanged;
		sessions.Ended += OnSessionEnded;
	}
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether the circuit lost its identity because its owner signed out.
	/// </summary>
	public bool IsSignedOut { get; private set; }

	/// <inheritdoc />
	protected override TimeSpan RevalidationInterval => TimeSpan.FromMinutes(1);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override Task<bool> ValidateAuthenticationStateAsync(AuthenticationState authenticationState, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(authenticationState);
		var key = authenticationState.User.FindFirst(StaffClaims.SessionKey)?.Value;
		return Task.FromResult(key is not null && sessions.Find(key) is not null);
	}

	/// <inheritdoc />
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			sessions.Ended -= OnSessionEnded;
			AuthenticationStateChanged -= OnStateChanged;
		}

		base.Dispose(disposing);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the identity, or nobody when it belongs to a removed session.
	/// </summary>
	/// <param name="state">The identity of the circuit.</param>
	/// <param name="ended">The removed session.</param>
	/// <returns>The identity to continue with.</returns>
	private async Task<AuthenticationState> WithoutAsync(Task<AuthenticationState> state, SessionEndedEventArgs ended)
	{
		var held = await state.ConfigureAwait(false);
		if (!string.Equals(held.User.FindFirst(StaffClaims.SessionKey)?.Value, ended.Key, StringComparison.Ordinal))
		{
			return held;
		}

		IsSignedOut = ended.IsSignOut;
		return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
	}

	/// <summary>
	/// Remembers the identity of the circuit.
	/// </summary>
	/// <param name="state">The identity.</param>
	private void OnStateChanged(Task<AuthenticationState> state) => current = state;

	/// <summary>
	/// Checks the circuit against a removed session.
	/// </summary>
	/// <param name="sender">The store.</param>
	/// <param name="args">The removed session.</param>
	private void OnSessionEnded(object? sender, SessionEndedEventArgs args)
	{
		if (current is { } held)
		{
			SetAuthenticationState(WithoutAsync(held, args));
		}
	}
	#endregion
}
