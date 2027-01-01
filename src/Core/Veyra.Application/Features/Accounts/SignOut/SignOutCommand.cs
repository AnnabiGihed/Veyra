namespace Veyra.Application.Features.Accounts.SignOut;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Signs out the device of the request.
/// </summary>
public sealed record SignOutCommand : ICommand;
