namespace Veyra.Application.Features.Health.ConfirmTarget;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Confirms a proposal.
/// </summary>
/// <param name="Id">The proposal.</param>
public sealed record ConfirmTargetCommand(
	Guid Id) : ICommand<TargetView>;
