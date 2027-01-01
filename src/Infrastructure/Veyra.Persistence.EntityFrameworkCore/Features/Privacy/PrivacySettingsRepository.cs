namespace Veyra.Persistence.EntityFrameworkCore.Features.Privacy;

using Microsoft.EntityFrameworkCore;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the privacy settings from PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class PrivacySettingsRepository(VeyraDbContext dbContext)
	: BaseAsyncCommandRepository<PrivacySettings, AccountId>(dbContext), IPrivacySettingsRepository
{
	#region Public Methods
	/// <inheritdoc />
	public override Task<PrivacySettings?> FindByIdAsync(AccountId id, CancellationToken ct = default) =>
		DbContext.Set<PrivacySettings>().FirstOrDefaultAsync(settings => settings.Id == id, ct);
	#endregion
}
