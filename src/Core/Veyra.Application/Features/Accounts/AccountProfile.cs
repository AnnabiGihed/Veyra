namespace Veyra.Application.Features.Accounts;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the account settings a person sees.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="Language">The language of server texts.</param>
/// <param name="TimeZoneId">The IANA identifier of the home zone.</param>
/// <param name="CreatedAtUtc">The instant of the first sign-in.</param>
/// <param name="Version">The number of changes to the account, which lets a client notice a newer state.</param>
/// <param name="Name">The name the person wants to be called by, or <see langword="null"/>.</param>
public sealed record AccountProfile(Guid AccountId, AppLanguage Language, string TimeZoneId, DateTimeOffset CreatedAtUtc, int Version, string? Name)
{
	#region Factory Methods
	/// <summary>
	/// Maps an account.
	/// </summary>
	/// <param name="account">The account.</param>
	/// <returns>The settings.</returns>
	public static AccountProfile From(Account account)
	{
		ArgumentNullException.ThrowIfNull(account);
		return new AccountProfile(account.Id.Value, account.Language, account.TimeZoneId, account.CreatedAtUtc, account.Version, account.Name);
	}
	#endregion
}
