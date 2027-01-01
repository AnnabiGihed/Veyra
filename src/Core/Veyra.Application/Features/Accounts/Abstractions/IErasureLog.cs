namespace Veyra.Application.Features.Accounts.Abstractions;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the minimum record of accepted deletions, so that a restored backup can have them applied again.
/// </summary>
public interface IErasureLog
{
	#region Methods
	/// <summary>
	/// Stages the record of a deletion in the current unit of work.
	/// </summary>
	/// <param name="accountId">The deleted account; the record holds nothing else about the person.</param>
	/// <param name="now">The moment of the deletion.</param>
	void Record(AccountId accountId, DateTimeOffset now);
	#endregion
}
