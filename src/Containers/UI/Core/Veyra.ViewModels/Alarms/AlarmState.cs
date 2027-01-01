namespace Veyra.ViewModels.Alarms;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the encrypted file from which alarms are restored without a connection.
/// </summary>
/// <param name="Snapshot">The newest schedule fetched.</param>
/// <param name="FetchedAtUtc">When it was fetched.</param>
/// <param name="IsEnabled">Whether the Sleep feature was on.</param>
/// <param name="Registry">What is registered.</param>
public sealed record AlarmState(AlarmSchedule? Snapshot, DateTimeOffset? FetchedAtUtc, bool IsEnabled, AlarmRegistry Registry)
{
	#region Static Instances
	/// <summary>
	/// A phone that never synchronized.
	/// </summary>
	public static readonly AlarmState Empty = new(null, null, true, AlarmRegistry.Empty);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account the file belongs to; another account never reads it.
	/// </summary>
	public Guid? AccountId { get; init; }

	/// <summary>
	/// Gets a value indicating whether the earlier file was damaged and no schedule was fetched since.
	/// </summary>
	public bool IsRestoreRequired { get; init; }

	/// <summary>
	/// Gets the recently missed alarms.
	/// </summary>
	public IReadOnlyList<MissedAlarm> Missed { get; init; } = [];
	#endregion
}
