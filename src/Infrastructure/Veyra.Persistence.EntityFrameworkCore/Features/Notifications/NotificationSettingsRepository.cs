namespace Veyra.Persistence.EntityFrameworkCore.Features.Notifications;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Notifications;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the reminder choices in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class NotificationSettingsRepository(VeyraDbContext dbContext) : INotificationSettingsRepository
{
	#region INotificationSettingsRepository Implementation
	/// <inheritdoc />
	public Task<NotificationSettings?> FindAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<NotificationSettings>().FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken);

	/// <inheritdoc />
	public void Add(NotificationSettings settings) => dbContext.Add(settings);
	#endregion
}
