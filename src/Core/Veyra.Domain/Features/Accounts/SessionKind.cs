namespace Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Separates staff sessions from personal ones, because only staff sessions may open the admin surface
///               (ADR-0016).
/// </summary>
public enum SessionKind
{
	/// <summary>
	/// A session of the phone app.
	/// </summary>
	Personal = 0,

	/// <summary>
	/// A session that started from the admin web client for a subject on the staff allow list.
	/// </summary>
	Staff = 1,
}
