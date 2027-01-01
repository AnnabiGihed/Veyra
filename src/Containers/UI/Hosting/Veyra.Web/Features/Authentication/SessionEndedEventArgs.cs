namespace Veyra.Web.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the session that was removed and why, so that open pages of it can close and go to the right place.
/// </summary>
/// <param name="key">The session.</param>
/// <param name="isSignOut">Whether its owner signed out.</param>
public sealed class SessionEndedEventArgs(string key, bool isSignOut) : EventArgs
{
	#region Properties
	/// <summary>
	/// Gets the removed session.
	/// </summary>
	public string Key { get; } = key;

	/// <summary>
	/// Gets a value indicating whether the owner of the session signed out, as opposed to losing it.
	/// </summary>
	public bool IsSignOut { get; } = isSignOut;
	#endregion
}
