namespace Veyra.Application.Features.Notifications;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the reminder choices.
/// </summary>
public interface INotificationSettingsRepository
{
	#region Methods
	/// <summary>
	/// Finds the choices of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The choices, or null.</returns>
	Task<NotificationSettings?> FindAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages new choices.
	/// </summary>
	/// <param name="settings">The choices.</param>
	void Add(NotificationSettings settings);
	#endregion
}
