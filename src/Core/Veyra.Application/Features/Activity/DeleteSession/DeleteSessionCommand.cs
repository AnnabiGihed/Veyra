namespace Veyra.Application.Features.Activity.DeleteSession;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes a done activity.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record DeleteSessionCommand(
	Guid Id) : ICommand;
