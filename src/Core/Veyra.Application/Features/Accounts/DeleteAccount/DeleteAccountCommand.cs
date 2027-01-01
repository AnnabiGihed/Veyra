namespace Veyra.Application.Features.Accounts.DeleteAccount;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes the signed-in account with everything it owns.
/// </summary>
public sealed record DeleteAccountCommand : ICommand;
