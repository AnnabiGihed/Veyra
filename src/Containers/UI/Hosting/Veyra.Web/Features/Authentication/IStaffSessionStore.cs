namespace Veyra.Web.Features.Authentication;

using System.Net;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the API sessions of signed-in staff on the server.
/// </summary>
public interface IStaffSessionStore
{
	#region Events
	/// <summary>
	/// Raised when a session is removed.
	/// </summary>
	event EventHandler<SessionEndedEventArgs>? Ended;
	#endregion

	#region Methods
	/// <summary>
	/// Stores a new session.
	/// </summary>
	/// <param name="tokens">The tokens of the API.</param>
	/// <param name="clientAddress">The address that signed in, or nothing.</param>
	/// <returns>The key that the sign-in cookie carries.</returns>
	string Add(SessionTokens tokens, IPAddress? clientAddress);

	/// <summary>
	/// Finds a session that has not expired.
	/// </summary>
	/// <param name="key">The key.</param>
	/// <returns>The session, or <see langword="null"/>.</returns>
	StaffSession? Find(string key);

	/// <summary>
	/// Ends a session.
	/// </summary>
	/// <param name="key">The key.</param>
	void Remove(string key);
	#endregion
}
