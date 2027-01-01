namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores professional guidance; every read is limited to one account.
/// </summary>
public interface IGuidanceRepository
{
	#region Methods
	/// <summary>
	/// Lists all guidance with its versions.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked records.</returns>
	Task<IReadOnlyList<ProfessionalGuidance>> ListAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Finds one record.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The record.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The record, or null when it is not one of this account.</returns>
	Task<ProfessionalGuidance?> FindAsync(AccountId accountId, ProfessionalGuidanceId id, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new record.
	/// </summary>
	/// <param name="guidance">The record.</param>
	void Add(ProfessionalGuidance guidance);
	#endregion
}
