namespace Veyra.Persistence.EntityFrameworkCore.Features.Supplements;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Supplements;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the supplements data of an account to its export, without internal keys.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class SupplementsDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region Properties
	/// <inheritdoc />
	public string Section => "supplements";
	#endregion

	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var items = await dbContext.Set<Supplement>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var doses = await dbContext.Set<SupplementDose>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new
		{
			Items = items.Select(row => new { Details = row.ToDetails(), row.IsArchived, Doses = doses.Where(dose => dose.SupplementId == row.Id).OrderBy(dose => dose.Date).Select(dose => new { dose.Date, dose.Slot, dose.Status, dose.RecordedAtUtc }) }),
		};
	}
	#endregion
}
