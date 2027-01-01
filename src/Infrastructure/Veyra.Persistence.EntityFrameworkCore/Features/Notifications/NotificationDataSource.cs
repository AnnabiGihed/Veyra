namespace Veyra.Persistence.EntityFrameworkCore.Features.Notifications;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports the reminder choices, the registered devices and the attempts to reach them, without tokens or keys.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class NotificationDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public string Section => "notifications";

	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var settings = await dbContext.Set<NotificationSettings>().AsNoTracking()
			.FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken)
			.ConfigureAwait(false);
		var devices = dbContext.Set<PushDevice>().AsNoTracking().Where(row => row.AccountId == accountId);
		var registrations = await devices.OrderBy(row => row.RegisteredAtUtc)
			.Select(row => new { row.RegisteredAtUtc })
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var attempts = await dbContext.Set<PushAttempt>().AsNoTracking()
			.Where(attempt => devices.Any(device => device.Id == attempt.DeviceId))
			.OrderBy(attempt => attempt.AtUtc)
			.Select(attempt => new { attempt.AtUtc, attempt.Outcome })
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new { Settings = settings?.Details, Devices = registrations, Attempts = attempts };
	}
	#endregion
}
