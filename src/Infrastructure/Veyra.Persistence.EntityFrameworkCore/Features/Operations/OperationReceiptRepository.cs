namespace Veyra.Persistence.EntityFrameworkCore.Features.Operations;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Operations;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Operations;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the receipts in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class OperationReceiptRepository(VeyraDbContext dbContext) : IOperationReceiptRepository
{
	#region IOperationReceiptRepository Implementation
	/// <inheritdoc />
	public Task<OperationReceipt?> FindSavedAsync(AccountId accountId, Guid operationId, CancellationToken cancellationToken) =>
		dbContext.Set<OperationReceipt>().AsNoTracking()
			.FirstOrDefaultAsync(receipt => receipt.AccountId == accountId && receipt.OperationId == operationId, cancellationToken);

	/// <inheritdoc />
	public void Add(OperationReceipt receipt) => dbContext.Add(receipt);

	/// <inheritdoc />
	public void DiscardStagedChanges() => dbContext.ChangeTracker.Clear();
	#endregion
}
