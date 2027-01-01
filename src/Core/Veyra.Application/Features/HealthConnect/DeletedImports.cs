namespace Veyra.Application.Features.HealthConnect;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps imported records that a person deleted from coming back, for the delete handlers and the importers.
/// </summary>
/// <param name="markers">The stored markers.</param>
public sealed class DeletedImports(IDeletedImportRepository markers)
{
	#region Public Methods
	/// <summary>
	/// Stages the marker of a deleted record; a record without a source identifier needs none.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="kind">The kind of record.</param>
	/// <param name="sourceId">The identifier at the source.</param>
	public void Remember(AccountId accountId, ImportedRecordKind kind, string? sourceId)
	{
		if (!string.IsNullOrEmpty(sourceId))
		{
			markers.Add(DeletedImport.Create(accountId, kind, sourceId));
		}
	}

	/// <summary>
	/// Checks whether the person deleted a record of the source before.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="kind">The kind of record.</param>
	/// <param name="sourceId">The identifier at the source.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when the record must not be imported.</returns>
	public async Task<bool> ContainsAsync(AccountId accountId, ImportedRecordKind kind, string? sourceId, CancellationToken cancellationToken) =>
		!string.IsNullOrEmpty(sourceId)
		&& await markers.ContainsAsync(accountId, kind, DeletedImport.HashOf(sourceId), cancellationToken).ConfigureAwait(false);
	#endregion
}
