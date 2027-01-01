namespace Veyra.Application.Features.Accounts.ChangePreferences;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes the language and home zone of the signed-in account.
/// </summary>
/// <param name="Language">The language of server texts.</param>
/// <param name="TimeZoneId">The IANA identifier of the home zone.</param>
public sealed record ChangePreferencesCommand(AppLanguage Language, string TimeZoneId) : ICommand<AccountProfile>;
