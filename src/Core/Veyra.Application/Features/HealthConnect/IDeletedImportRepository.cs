namespace Veyra.Application.Features.HealthConnect;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the markers of deleted imports; every read is limited to one account.
/// </summary>
public interface IDeletedImportRepository
{
	#region Methods
	/// <summary>
	/// Checks whether a record was deleted.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="kind">The kind of record.</param>
	/// <param name="sourceHash">The hash of the source identifier.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when a marker exists.</returns>
	Task<bool> ContainsAsync(AccountId accountId, ImportedRecordKind kind, string sourceHash, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new marker.
	/// </summary>
	/// <param name="deletedImport">The marker.</param>
	void Add(DeletedImport deletedImport);
	#endregion
}
