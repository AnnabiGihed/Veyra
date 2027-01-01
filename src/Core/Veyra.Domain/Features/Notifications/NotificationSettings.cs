namespace Veyra.Domain.Features.Notifications;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the reminder choices of a person, one record per account.
/// </summary>
public sealed class NotificationSettings : LightweightAggregateRoot<AccountId>
{
	#region Properties
	/// <summary>
	/// Gets the choices.
	/// </summary>
	public NotificationSettingsDetails Details { get; private set; } = NotificationSettingsDetails.Default;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="NotificationSettings"/> class for persistence.
	/// </summary>
	private NotificationSettings()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="NotificationSettings"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private NotificationSettings(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Starts with the default choices.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <returns>The settings.</returns>
	public static NotificationSettings Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the choices.
	/// </summary>
	/// <param name="details">The choices.</param>
	/// <param name="expectedVersion">The version that was read; 0 before the first save.</param>
	/// <returns>Success, <c>Notifications.Settings.Invalid</c> or <c>Notifications.Settings.VersionMismatch</c> (conflict).</returns>
	public Result Update(NotificationSettingsDetails details, int expectedVersion)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(NotificationErrors.SettingsInvalid);
		}

		if (expectedVersion != Version)
		{
			return Result.Failure(NotificationErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		Details = details;
		Version++;
		return Result.Success();
	}
	#endregion
}
