namespace Veyra.Application.Features.Accounts.GetAccount;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the settings of the signed-in account.
/// </summary>
public sealed record GetAccountQuery : IQuery<AccountProfile>;
