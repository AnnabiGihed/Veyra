namespace Veyra.Application.Features.Health.RejectTarget;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a proposal.
/// </summary>
/// <param name="Id">The proposal.</param>
public sealed record RejectTargetCommand(
	Guid Id) : ICommand;
