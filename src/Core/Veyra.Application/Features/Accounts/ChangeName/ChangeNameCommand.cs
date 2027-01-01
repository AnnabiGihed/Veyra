namespace Veyra.Application.Features.Accounts.ChangeName;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Changes what the signed-in person is called.
/// </summary>
/// <param name="Name">The name; an empty one removes it.</param>
public sealed record ChangeNameCommand(string Name) : ICommand<AccountProfile>;
