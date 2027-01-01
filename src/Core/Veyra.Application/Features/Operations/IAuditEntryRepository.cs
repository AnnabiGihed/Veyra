namespace Veyra.Application.Features.Operations;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores what staff changed.
/// </summary>
public interface IAuditEntryRepository
{
	#region Methods
	/// <summary>
	/// Stages an entry.
	/// </summary>
	/// <param name="entry">The entry.</param>
	void Add(AuditEntry entry);

	/// <summary>
	/// Lists entries, newest first.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>One page.</returns>
	Task<PageResult<AuditEntry>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);
	#endregion
}
