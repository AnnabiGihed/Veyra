namespace Veyra.Application.Features.Accounts.Abstractions;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Contributes one module's records to the account export. Every module with private records registers one.
/// </summary>
public interface IAccountDataSource
{
	#region Properties
	/// <summary>
	/// Gets the stable name of the section in the export.
	/// </summary>
	string Section { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Reads the records of one account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>An object that serializes to the section; never <see langword="null"/>.</returns>
	Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken);
	#endregion
}
