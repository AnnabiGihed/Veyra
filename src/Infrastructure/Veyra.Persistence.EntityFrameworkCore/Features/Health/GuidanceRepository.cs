namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Implements <see cref="IGuidanceRepository"/> on the database.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class GuidanceRepository(VeyraDbContext dbContext) : IGuidanceRepository
{
	#region IGuidanceRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<ProfessionalGuidance>> ListAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<ProfessionalGuidance>()
			.Where(row => row.AccountId == accountId)
			.OrderBy(row => row.Id)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<ProfessionalGuidance?> FindAsync(AccountId accountId, ProfessionalGuidanceId id, CancellationToken cancellationToken) =>
		dbContext.Set<ProfessionalGuidance>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.Id == id, cancellationToken);

	/// <inheritdoc />
	public void Add(ProfessionalGuidance guidance) =>
		dbContext.Add(guidance);
	#endregion
}
