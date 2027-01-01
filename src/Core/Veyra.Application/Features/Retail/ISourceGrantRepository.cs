namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the decisions about price sources.
/// </summary>
public interface ISourceGrantRepository
{
	#region Methods
	/// <summary>
	/// Finds the grant of a source.
	/// </summary>
	/// <param name="sourceName">The source.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The grant, or nothing.</returns>
	Task<SourceGrant?> FindAsync(string sourceName, CancellationToken cancellationToken);

	/// <summary>
	/// Lists every grant.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The grants.</returns>
	Task<IReadOnlyList<SourceGrant>> ListAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Adds a grant.
	/// </summary>
	/// <param name="grant">The grant.</param>
	void Add(SourceGrant grant);
	#endregion
}
