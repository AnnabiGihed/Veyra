namespace Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how far a queued action got.
/// </summary>
public enum OfflineActionState
{
	/// <summary>
	/// Not yet accepted by the server.
	/// </summary>
	Pending = 0,

	/// <summary>
	/// Accepted by the server.
	/// </summary>
	Synced = 1,

	/// <summary>
	/// Will not be sent again without the person's decision.
	/// </summary>
	NeedsAttention = 2,
}
