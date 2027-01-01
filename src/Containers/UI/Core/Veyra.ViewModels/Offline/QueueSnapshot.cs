namespace Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is what the screens show of the queue.
/// </summary>
/// <param name="Actions">The actions in order.</param>
/// <param name="PendingCount">How many still wait for the server.</param>
/// <param name="AttentionCount">How many need a decision.</param>
/// <param name="ExpiringSoonCount">How many waiting actions expire within a day.</param>
/// <param name="IsNearCapacity">Whether the queue holds at least 180 unsent actions.</param>
/// <param name="WasDamaged">Whether an unreadable action file had to be removed.</param>
public sealed record QueueSnapshot(
	IReadOnlyList<OfflineAction> Actions,
	int PendingCount,
	int AttentionCount,
	int ExpiringSoonCount,
	bool IsNearCapacity,
	bool WasDamaged)
{
	#region Properties
	/// <summary>
	/// Gets how many actions would be lost by signing out.
	/// </summary>
	public int UnsentCount => PendingCount + AttentionCount;
	#endregion
}
