namespace Veyra.Application.Tests.Features.Operations;

using Veyra.Application.Features.Operations;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps receipts in memory and separates staged from saved ones, as the database does.
/// </summary>
public sealed class FakeReceipts : IOperationReceiptRepository
{
	#region Properties
	/// <summary>
	/// Gets the receipts that were saved.
	/// </summary>
	public ICollection<OperationReceipt> Saved { get; } = new List<OperationReceipt>();

	/// <summary>
	/// Gets the receipts that wait for a save.
	/// </summary>
	public ICollection<OperationReceipt> Staged { get; } = new List<OperationReceipt>();

	/// <summary>
	/// Gets how often staged changes were discarded.
	/// </summary>
	public int Discards { get; private set; }
	#endregion

	#region IOperationReceiptRepository Implementation
	/// <inheritdoc />
	public Task<OperationReceipt?> FindSavedAsync(AccountId accountId, Guid operationId, CancellationToken cancellationToken) =>
		Task.FromResult(Saved.FirstOrDefault(receipt => receipt.AccountId == accountId && receipt.OperationId == operationId));

	/// <inheritdoc />
	public void Add(OperationReceipt receipt) => Staged.Add(receipt);

	/// <inheritdoc />
	public void DiscardStagedChanges()
	{
		Staged.Clear();
		Discards++;
	}
	#endregion
}
