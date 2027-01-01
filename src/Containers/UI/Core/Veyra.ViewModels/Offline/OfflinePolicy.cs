namespace Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the limits of the offline action file and decides about expiry and retry delays.
/// </summary>
public static class OfflinePolicy
{
	#region Constants
	/// <summary>
	/// From this many unsent actions on, the person is warned.
	/// </summary>
	public const int WarningCount = 180;

	/// <summary>
	/// No more unsent actions are accepted.
	/// </summary>
	public const int Capacity = 200;

	/// <summary>
	/// The code of an action the server would no longer accept because of its age; equals the server's code.
	/// </summary>
	public const string ExpiredCode = "Operation.Expired";

	/// <summary>
	/// The most doublings of the first delay.
	/// </summary>
	private const int MaximumDoublings = 9;
	#endregion

	#region Static Instances
	/// <summary>
	/// The age after which the server refuses an action.
	/// </summary>
	public static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

	/// <summary>
	/// How long before expiry the person is warned.
	/// </summary>
	public static readonly TimeSpan ExpiryWarning = TimeSpan.FromHours(24);

	/// <summary>
	/// The delay after the first failed send.
	/// </summary>
	private static readonly TimeSpan FirstDelay = TimeSpan.FromSeconds(2);

	/// <summary>
	/// The longest delay between automatic sends.
	/// </summary>
	private static readonly TimeSpan LongestDelay = TimeSpan.FromMinutes(15);
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether an action is too old to send.
	/// </summary>
	/// <param name="action">The queued change.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>Whether it is too old to be sent.</returns>
	public static bool IsExpired(OfflineAction action, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(action);
		return now - action.RecordedAtUtc >= Lifetime;
	}

	/// <summary>
	/// Tells whether a waiting action expires within a day.
	/// </summary>
	/// <param name="action">The queued change.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>Whether it is close to expiry.</returns>
	public static bool IsExpiringSoon(OfflineAction action, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(action);
		return action.State == OfflineActionState.Pending && !IsExpired(action, now) && now - action.RecordedAtUtc >= Lifetime - ExpiryWarning;
	}

	/// <summary>
	/// Doubles the delay with every failed send, up to a quarter of an hour.
	/// </summary>
	/// <param name="attempts">The failed sends so far, at least one.</param>
	/// <returns>The delay before the next automatic send.</returns>
	public static TimeSpan DelayAfter(int attempts)
	{
		var delay = FirstDelay * (1 << Math.Clamp(attempts - 1, 0, MaximumDoublings));
		return delay < LongestDelay ? delay : LongestDelay;
	}
	#endregion
}
