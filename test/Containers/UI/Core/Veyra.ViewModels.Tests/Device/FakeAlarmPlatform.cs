namespace Veyra.ViewModels.Tests.Device;

using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records what the alarm decisions ask of the phone.
/// </summary>
public sealed class FakeAlarmPlatform : IAlarmPlatform
{
	#region Properties
	/// <summary>
	/// Gets the armed alarms by request code.
	/// </summary>
	public IDictionary<int, (ArmedAlarm Alarm, DateTimeOffset At)> Armed { get; } = new Dictionary<int, (ArmedAlarm, DateTimeOffset)>();

	/// <summary>
	/// Gets the armed backups by request code.
	/// </summary>
	public IDictionary<int, DateTimeOffset> Backups { get; } = new Dictionary<int, DateTimeOffset>();

	/// <summary>
	/// Gets the alarms reported as missed.
	/// </summary>
	public IList<ArmedAlarm> Missed { get; } = [];

	/// <summary>
	/// Gets the occurrences whose notification is on the phone.
	/// </summary>
	public ISet<(int Code, Guid Id)> Notifications { get; } = new HashSet<(int, Guid)>();

	/// <summary>
	/// Gets the armed time limits by occurrence.
	/// </summary>
	public IDictionary<Guid, DateTimeOffset> Expiries { get; } = new Dictionary<Guid, DateTimeOffset>();

	/// <summary>
	/// Gets or sets a value indicating whether wake alarms are refused.
	/// </summary>
	public bool RefusesExact { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether cancelling an alarm fails.
	/// </summary>
	public bool RefusesDisarm { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether notifications are blocked.
	/// </summary>
	public bool BlocksNotifications { get; set; }

	/// <inheritdoc />
	public bool CanRing { get; set; } = true;
	#endregion

	#region IAlarmPlatform Implementation
	/// <inheritdoc />
	public bool Arm(ArmedAlarm alarm, DateTimeOffset atUtc)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		if (alarm.IsExact && RefusesExact)
		{
			return false;
		}

		Armed[alarm.RequestCode] = (alarm, atUtc);
		return true;
	}

	/// <inheritdoc />
	public bool ArmBackup(ArmedAlarm alarm, DateTimeOffset atUtc)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		Backups[alarm.RequestCode] = atUtc;
		return true;
	}

	/// <inheritdoc />
	public void Disarm(int requestCode)
	{
		if (RefusesDisarm)
		{
			throw new InvalidOperationException("Refused.");
		}

		Armed.Remove(requestCode);
		Backups.Remove(requestCode);
	}

	/// <inheritdoc />
	public void DisarmBackup(int requestCode) => Backups.Remove(requestCode);

	/// <inheritdoc />
	public bool NotifyFallback(ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		if (BlocksNotifications)
		{
			return false;
		}

		Notifications.Add((alarm.RequestCode, alarm.StableId));
		return true;
	}

	/// <inheritdoc />
	public bool ArmExpiry(ArmedAlarm alarm, DateTimeOffset atUtc)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		Expiries[alarm.StableId] = atUtc;
		return true;
	}

	/// <inheritdoc />
	public void ClearNotification(int requestCode, Guid stableId) => Notifications.Remove((requestCode, stableId));

	/// <inheritdoc />
	public void ClearNotifications(int first, int last)
	{
		foreach (var shown in Notifications.Where(item => item.Code >= first && item.Code <= last).ToList())
		{
			Notifications.Remove(shown);
		}
	}

	/// <inheritdoc />
	public bool HasNotification(int requestCode, Guid stableId) => Notifications.Contains((requestCode, stableId));

	/// <inheritdoc />
	public bool NotifyMissed(ArmedAlarm alarm)
	{
		Missed.Add(alarm);
		return !BlocksNotifications;
	}
	#endregion
}
