namespace Veyra.Application.Features.Accounts.ExportAccount;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads everything the server stores about the signed-in account.
/// </summary>
public sealed record ExportAccountQuery : IQuery<AccountExport>;
