namespace Veyra.Application.Features.Shared;

using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Answers in which time zone a person lives and which date it is there.
/// </summary>
/// <param name="accounts">The accounts.</param>
/// <param name="clock">The clock.</param>
public sealed class AccountCalendar(IAccountRepository accounts, TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Reads the home zone of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The zone; the default home zone when the account is unknown.</returns>
	public async Task<TimeZoneInfo> GetZoneAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(accountId, cancellationToken).ConfigureAwait(false);
		return TimeZoneInfo.FindSystemTimeZoneById(account?.TimeZoneId ?? Account.DefaultTimeZoneId);
	}

	/// <summary>
	/// Reads the local date and time of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The local moment.</returns>
	public async Task<DateTime> NowAsync(AccountId accountId, CancellationToken cancellationToken) =>
		TimeZoneInfo.ConvertTime(clock.GetUtcNow(), await GetZoneAsync(accountId, cancellationToken).ConfigureAwait(false)).DateTime;

	/// <summary>
	/// Reads the local date of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The date.</returns>
	public async Task<DateOnly> TodayAsync(AccountId accountId, CancellationToken cancellationToken) =>
		DateOnly.FromDateTime(await NowAsync(accountId, cancellationToken).ConfigureAwait(false));
	#endregion
}
