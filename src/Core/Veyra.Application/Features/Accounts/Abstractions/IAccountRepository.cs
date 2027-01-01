namespace Veyra.Application.Features.Accounts.Abstractions;

using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Loads accounts together with their device sessions, because the account decides over them.
/// </summary>
public interface IAccountRepository : IAsyncCommandRepository<Account, AccountId>
{
	#region Methods
	/// <summary>
	/// Finds the account of an external identity.
	/// </summary>
	/// <param name="issuer">The verified issuer.</param>
	/// <param name="subject">The verified subject.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The account, or <see langword="null"/> when the person never signed in.</returns>
	Task<Account?> FindByIdentityAsync(string issuer, string subject, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the account that issued a refresh token.
	/// </summary>
	/// <param name="tokenHash">The hash of the token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The account, or <see langword="null"/> when no account knows the token.</returns>
	Task<Account?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
	#endregion
}
